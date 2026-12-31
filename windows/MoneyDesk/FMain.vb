' MoneyDesk — Copyright (c) 2026 Brett Bensley and Mark Bensley.
' Dual-licensed under the MIT License and the Apache License, Version 2.0.
Option Strict On
Option Explicit On

Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.Globalization
Imports System.IO
Imports System.Text
Imports System.Windows.Forms

Namespace MoneyDesk

    ' Main window. Controls live in FMain.Designer.vb; this file is
    ' event wiring and presentation only - all money rules are in
    ' Db.vb / Logic.vb (shared with the headless tests).
    Public Class FMain

        Private _db As Db
        Private _accounts As New List(Of AccountRec)
        Private _categories As New List(Of CategoryRec)
        Private _registerRows As New List(Of TransactionRec)
        Private _schedRows As New List(Of ScheduledRec)
        Private _dueRows As New List(Of ScheduledRec)
        Private _importRows As New List(Of ImportRow)
        Private _reportRows As New List(Of ReportRow)
        Private _reportTitle As String = ""
        Private _selectedTxId As Long = 0
        Private _selectedSchedId As Long = 0
        Private _selectedAccountId As Long = 0
        Private _selectedCategoryId As Long = 0
        Private _printLines As String() = {}
        Private _printIndex As Integer = 0

        Private Class ComboItem
            Public Property Id As Long
            Public Property Text As String = ""
            Public Overrides Function ToString() As String
                Return Text
            End Function
        End Class

        Public Sub New(args As String())
            InitializeComponent()
            txtAboutTerms.Text = Logic.TermsText
            Dim path = Program.DefaultDbPath()
            If args IsNot Nothing AndAlso args.Length >= 1 AndAlso
               Not args(0).StartsWith("--") Then
                path = args(0)
            End If
            SetupStaticCombos()
            SetupGrids()
            OpenDatabase(path)
        End Sub

        ' ---- setup ---------------------------------------------------

        Private Sub SetupStaticCombos()
            cmbStatus.Items.AddRange(New Object() {"", "C", "R"})
            cmbStatus.SelectedIndex = 0
            For Each f In Frequencies : cmbSchedFreq.Items.Add(f) : Next
            cmbSchedFreq.SelectedItem = "monthly"
            For Each t In AccountTypes : cmbAcctType.Items.Add(t) : Next
            cmbAcctType.SelectedItem = "checking"
            cmbCatKind.Items.AddRange(New Object() {"expense", "income"})
            cmbCatKind.SelectedIndex = 0
            cmbReportType.Items.AddRange(New Object() {
                "Spending by category", "Income by category", "By payee",
                "Income vs expenses by month", "Net worth by month"})
            cmbReportType.SelectedIndex = 0
            txtFrom.Text = Iso(AddMonthsClamped(
                New DateTime(DateTime.Today.Year, DateTime.Today.Month, 1), -2))
            txtTo.Text = Iso(DateTime.Today)
            txtBudgetMonth.Text = IsoMonth(DateTime.Today)
            txtDate.Text = Iso(DateTime.Today)
            txtSchedNext.Text = Iso(DateTime.Today)
            txtRecDate.Text = Iso(DateTime.Today)
        End Sub

        Private Shared Sub AddCol(grid As DataGridView, name As String,
                                  header As String, width As Integer,
                Optional alignRight As Boolean = False)
            Dim col As New DataGridViewTextBoxColumn With {
                .Name = name, .HeaderText = header, .FillWeight = width}
            If alignRight Then
                col.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight
            End If
            grid.Columns.Add(col)
        End Sub

        Private Sub SetupGrids()
            AddCol(dgvHome, "name", "Account", 30)
            AddCol(dgvHome, "type", "Type", 16)
            AddCol(dgvHome, "institution", "Institution", 24)
            AddCol(dgvHome, "balance", "Balance", 18, True)
            AddCol(dgvDue, "name", "Due", 30)
            AddCol(dgvDue, "date", "Next date", 20)
            AddCol(dgvDue, "amount", "Amount", 18, True)
            AddCol(dgvDue, "flag", "", 16)

            AddCol(dgvRegister, "date", "Date", 12)
            AddCol(dgvRegister, "payee", "Payee", 26)
            AddCol(dgvRegister, "category", "Category", 22)
            AddCol(dgvRegister, "memo", "Memo", 22)
            AddCol(dgvRegister, "check", "Check", 8)
            AddCol(dgvRegister, "status", "St", 5)
            AddCol(dgvRegister, "amount", "Amount", 14, True)
            AddCol(dgvRegister, "running", "Balance", 14, True)

            ' Splits grid is editable: category is a combo column.
            Dim splitCat As New DataGridViewComboBoxColumn With {
                .Name = "category", .HeaderText = "Split category",
                .FillWeight = 40}
            dgvSplits.Columns.Add(splitCat)
            AddCol(dgvSplits, "memo", "Memo", 30)
            AddCol(dgvSplits, "amount", "Amount", 20, True)

            AddCol(dgvSched, "name", "Name", 22)
            AddCol(dgvSched, "account", "Account", 20)
            AddCol(dgvSched, "payee", "Payee", 22)
            AddCol(dgvSched, "category", "Category", 22)
            AddCol(dgvSched, "amount", "Amount", 14, True)
            AddCol(dgvSched, "freq", "Frequency", 14)
            AddCol(dgvSched, "next", "Next date", 14)
            AddCol(dgvSched, "active", "Active", 8)

            AddCol(dgvBudgets, "category", "Category", 34)
            AddCol(dgvBudgets, "kind", "Kind", 12)
            AddCol(dgvBudgets, "planned", "Planned", 16, True)
            AddCol(dgvBudgets, "actual", "Actual", 16, True)
            AddCol(dgvBudgets, "overunder", "Over / under", 16, True)
            AddCol(dgvBudgets, "override", "Month override", 14)

            Dim incCol As New DataGridViewCheckBoxColumn With {
                .Name = "include", .HeaderText = "Import", .FillWeight = 8}
            dgvImport.Columns.Add(incCol)
            AddCol(dgvImport, "date", "Date", 12)
            AddCol(dgvImport, "payee", "Payee", 30)
            AddCol(dgvImport, "amount", "Amount", 14, True)
            AddCol(dgvImport, "memo", "Memo", 26)
            AddCol(dgvImport, "check", "Check", 8)
            AddCol(dgvImport, "dup", "Duplicate?", 12)

            AddCol(dgvAccounts, "name", "Name", 30)
            AddCol(dgvAccounts, "type", "Type", 18)
            AddCol(dgvAccounts, "institution", "Institution", 24)
            AddCol(dgvAccounts, "balance", "Balance", 16, True)
            AddCol(dgvAccounts, "closed", "Closed", 10)

            AddCol(dgvCategories, "name", "Category", 40)
            AddCol(dgvCategories, "kind", "Kind", 16)
            AddCol(dgvCategories, "hidden", "Hidden", 12)
        End Sub

        Private Sub OpenDatabase(dbPath As String)
            Try
                _db = New Db(dbPath, AddressOf Provider.CreateConnection)
                Text = "MoneyDesk - " & Path.GetFileName(dbPath)
                SetStatus("Opened " & dbPath)
                RefreshAll()
                If _accounts.Count = 0 Then
                    SetStatus("New database: add your first account on " &
                              "the Accounts && Categories tab.")
                    tabMain.SelectedTab = tabManage
                End If
            Catch ex As Exception
                MessageBox.Show("Could not open database:" & vbCrLf &
                                ex.Message, "MoneyDesk",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub SetStatus(text As String)
            lblStatus.Text = text
        End Sub

        Private Sub Guard(work As Action)
            Try
                work()
            Catch ex As Exception
                MessageBox.Show(ex.Message, "MoneyDesk",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning)
            End Try
        End Sub

        ' ---- shared refresh ------------------------------------------

        Private Shared Function SelectedId(cmb As ComboBox) As Long?
            Dim item = TryCast(cmb.SelectedItem, ComboItem)
            If item Is Nothing OrElse item.Id = 0 Then Return Nothing
            Return item.Id
        End Function

        Private Shared Sub SelectId(cmb As ComboBox, id As Long?)
            For i = 0 To cmb.Items.Count - 1
                Dim item = TryCast(cmb.Items(i), ComboItem)
                If item IsNot Nothing AndAlso
                   ((id.HasValue AndAlso item.Id = id.Value) OrElse
                    (Not id.HasValue AndAlso item.Id = 0)) Then
                    cmb.SelectedIndex = i
                    Return
                End If
            Next
            If cmb.Items.Count > 0 Then cmb.SelectedIndex = 0
        End Sub

        Private Sub FillAccountCombo(cmb As ComboBox,
                                     Optional includeBlank As Boolean = False)
            Dim keep = SelectedId(cmb)
            cmb.Items.Clear()
            If includeBlank Then
                cmb.Items.Add(New ComboItem With {.Id = 0, .Text = "(none)"})
            End If
            For Each a In _accounts
                cmb.Items.Add(New ComboItem With {
                    .Id = a.Id,
                    .Text = a.Name & If(a.Closed, " (closed)", "")})
            Next
            SelectId(cmb, keep)
        End Sub

        Private Sub FillCategoryCombo(cmb As ComboBox,
                Optional includeBlank As Boolean = True,
                Optional topLevelOnly As Boolean = False)
            Dim keep = SelectedId(cmb)
            cmb.Items.Clear()
            If includeBlank Then
                cmb.Items.Add(New ComboItem With {.Id = 0, .Text = "(none)"})
            End If
            For Each c In _categories
                If c.Hidden Then Continue For
                If topLevelOnly AndAlso c.ParentId.HasValue Then Continue For
                cmb.Items.Add(New ComboItem With {
                    .Id = c.Id, .Text = c.DisplayName})
            Next
            SelectId(cmb, keep)
        End Sub

        Private Sub RefreshAll()
            _accounts = _db.ListAccounts()
            _categories = _db.ListCategories()
            FillAccountCombo(cmbRegAccount)
            FillAccountCombo(cmbTransferAccount)
            FillAccountCombo(cmbSchedAccount)
            FillAccountCombo(cmbImportAccount)
            FillAccountCombo(cmbRecAccount)
            FillCategoryCombo(cmbCategory)
            FillCategoryCombo(cmbSchedCategory)
            FillCategoryCombo(cmbBudgetCategory, False)
            FillCategoryCombo(cmbCatParent, True, True)
            ' Split category combo column + payee autocomplete.
            Dim splitCat = DirectCast(dgvSplits.Columns("category"),
                                      DataGridViewComboBoxColumn)
            splitCat.Items.Clear()
            splitCat.Items.Add("(none)")
            For Each c In _categories
                If Not c.Hidden Then splitCat.Items.Add(c.DisplayName)
            Next
            Dim payees As New AutoCompleteStringCollection()
            For Each p In _db.ListPayees() : payees.Add(p.Name) : Next
            txtPayee.AutoCompleteMode = AutoCompleteMode.SuggestAppend
            txtPayee.AutoCompleteSource = AutoCompleteSource.CustomSource
            txtPayee.AutoCompleteCustomSource = payees
            RefreshHome()
            RefreshRegister()
            RefreshScheduled()
            RefreshBudgets()
            RefreshManage()
        End Sub

        ' ---- Home ------------------------------------------------------

        Private Sub RefreshHome()
            dgvHome.Rows.Clear()
            For Each a In _accounts
                Dim i = dgvHome.Rows.Add(a.Name, a.Type, a.Institution,
                                         FormatCents(a.BalanceCents))
                If a.Closed Then
                    dgvHome.Rows(i).DefaultCellStyle.ForeColor = Color.Gray
                End If
            Next
            lblNetWorthValue.Text = FormatCents(_db.NetWorth())
            lblForecastValue.Text = FormatCents(_db.Forecast(Nothing, 30))
            _dueRows = _db.DueList()
            dgvDue.Rows.Clear()
            For Each s In _dueRows
                Dim i = dgvDue.Rows.Add(s.Name, s.NextDate,
                    FormatCents(s.AmountCents),
                    If(s.Overdue, "OVERDUE", ""))
                If s.Overdue Then
                    dgvDue.Rows(i).DefaultCellStyle.ForeColor = Color.Red
                    dgvDue.Rows(i).DefaultCellStyle.Font =
                        New Font(dgvDue.Font, FontStyle.Bold)
                End If
            Next
        End Sub

        Private Sub btnRefreshHome_Click(sender As Object, e As EventArgs) _
                Handles btnRefreshHome.Click
            Guard(Sub() RefreshAll())
        End Sub

        Private Function SelectedDue() As ScheduledRec
            If dgvDue.CurrentRow Is Nothing Then Return Nothing
            Dim i = dgvDue.CurrentRow.Index
            If i < 0 OrElse i >= _dueRows.Count Then Return Nothing
            Return _dueRows(i)
        End Function

        Private Sub btnEnterDue_Click(sender As Object, e As EventArgs) _
                Handles btnEnterDue.Click
            Guard(Sub()
                      Dim s = SelectedDue()
                      If s Is Nothing Then Return
                      _db.EnterScheduled(s.Id)
                      SetStatus("Entered " & s.Name & ".")
                      RefreshAll()
                  End Sub)
        End Sub

        Private Sub btnSkipDue_Click(sender As Object, e As EventArgs) _
                Handles btnSkipDue.Click
            Guard(Sub()
                      Dim s = SelectedDue()
                      If s Is Nothing Then Return
                      _db.SkipScheduled(s.Id)
                      SetStatus("Skipped " & s.Name & " this time.")
                      RefreshAll()
                  End Sub)
        End Sub

        ' ---- Register --------------------------------------------------

        Private Sub RefreshRegister()
            Dim acctId = SelectedId(cmbRegAccount)
            dgvRegister.Rows.Clear()
            _registerRows = New List(Of TransactionRec)
            If Not acctId.HasValue Then
                lblRegBalance.Text = "Balance: -"
                Return
            End If
            _registerRows = _db.Register(acctId.Value, txtSearch.Text)
            For Each t In _registerRows
                Dim cat = t.CategoryName
                If t.IsTransfer Then
                    cat = "Transfer: " & t.TransferAccountName
                ElseIf t.Splits.Count > 0 Then
                    cat = "(split " & t.Splits.Count & ")"
                End If
                dgvRegister.Rows.Add(t.Date, t.Payee, cat, t.Memo,
                    t.CheckNumber, t.Status, FormatCents(t.AmountCents),
                    FormatCents(t.RunningCents))
            Next
            lblRegBalance.Text = "Balance: " &
                FormatCents(_db.AccountBalance(acctId.Value))
            If dgvRegister.Rows.Count > 0 Then
                dgvRegister.CurrentCell =
                    dgvRegister.Rows(dgvRegister.Rows.Count - 1).Cells(0)
            End If
        End Sub

        Private Sub cmbRegAccount_SelectedIndexChanged(sender As Object,
                e As EventArgs) Handles cmbRegAccount.SelectedIndexChanged
            If _db IsNot Nothing Then Guard(Sub() RefreshRegister())
        End Sub

        Private Sub btnSearch_Click(sender As Object, e As EventArgs) _
                Handles btnSearch.Click
            Guard(Sub() RefreshRegister())
        End Sub

        Private Sub btnClearSearch_Click(sender As Object, e As EventArgs) _
                Handles btnClearSearch.Click
            txtSearch.Text = ""
            Guard(Sub() RefreshRegister())
        End Sub

        Private Function SelectedTx() As TransactionRec
            If dgvRegister.CurrentRow Is Nothing Then Return Nothing
            Dim i = dgvRegister.CurrentRow.Index
            If i < 0 OrElse i >= _registerRows.Count Then Return Nothing
            Return _registerRows(i)
        End Function

        Private Sub dgvRegister_SelectionChanged(sender As Object,
                e As EventArgs) Handles dgvRegister.SelectionChanged
            Dim t = SelectedTx()
            If t Is Nothing Then Return
            _selectedTxId = t.Id
            txtDate.Text = t.Date
            txtPayee.Text = t.Payee
            SelectId(cmbCategory, t.CategoryId)
            txtAmount.Text = FormatCents(t.AmountCents)
            txtCheck.Text = t.CheckNumber
            txtMemo.Text = t.Memo
            cmbStatus.SelectedItem = t.Status
            chkTransfer.Checked = False
            dgvSplits.Rows.Clear()
            For Each s In t.Splits
                dgvSplits.Rows.Add(If(s.CategoryName = "", "(none)",
                                      s.CategoryName),
                                   s.Memo, FormatCents(s.AmountCents))
            Next
            UpdateSplitSum()
        End Sub

        Private Sub txtPayee_Leave(sender As Object, e As EventArgs) _
                Handles txtPayee.Leave
            ' Offer the payee's remembered category.
            If _db Is Nothing OrElse _selectedTxId <> 0 Then Return
            Guard(Sub()
                      Dim suggested =
                          _db.SuggestedCategoryForPayee(txtPayee.Text)
                      If suggested.HasValue Then
                          SelectId(cmbCategory, suggested)
                      End If
                  End Sub)
        End Sub

        Private Sub UpdateSplitSum()
            Dim total As Long = 0
            For Each row As DataGridViewRow In dgvSplits.Rows
                Dim c As Long
                If TryParseCents(CStr(row.Cells("amount").Value), c) Then
                    total += c
                End If
            Next
            lblSplitSum.Text = "Split total: " & FormatCents(total)
        End Sub

        Private Sub dgvSplits_CellValueChanged(sender As Object,
                e As DataGridViewCellEventArgs) _
                Handles dgvSplits.CellValueChanged
            UpdateSplitSum()
        End Sub

        Private Sub btnAddSplitRow_Click(sender As Object, e As EventArgs) _
                Handles btnAddSplitRow.Click
            dgvSplits.Rows.Add("(none)", "", "")
        End Sub

        Private Function ReadSplits() As List(Of SplitRec)
            Dim splits As New List(Of SplitRec)
            For Each row As DataGridViewRow In dgvSplits.Rows
                Dim amtText = CStr(row.Cells("amount").Value)
                If String.IsNullOrWhiteSpace(amtText) Then Continue For
                Dim catName = CStr(row.Cells("category").Value)
                Dim catId As Long? = Nothing
                If catName <> "" AndAlso catName <> "(none)" Then
                    Dim cat = _db.FindCategoryByDisplay(catName)
                    If cat IsNot Nothing Then catId = cat.Id
                End If
                splits.Add(New SplitRec With {
                    .CategoryId = catId,
                    .Memo = CStr(row.Cells("memo").Value),
                    .AmountCents = ParseCents(amtText)})
            Next
            Return splits
        End Function

        Private Function EntryTransaction() As TransactionRec
            Dim acctId = SelectedId(cmbRegAccount)
            If Not acctId.HasValue Then
                Throw New InvalidOperationException("Pick an account first.")
            End If
            Dim d As DateTime
            If Not TryParseDate(txtDate.Text, d) Then
                Throw New FormatException("Date must be YYYY-MM-DD.")
            End If
            Return New TransactionRec With {
                .Id = _selectedTxId, .AccountId = acctId.Value,
                .[Date] = Iso(d), .Payee = txtPayee.Text.Trim(),
                .CategoryId = SelectedId(cmbCategory),
                .Memo = txtMemo.Text.Trim(),
                .AmountCents = ParseCents(txtAmount.Text),
                .CheckNumber = txtCheck.Text.Trim(),
                .Status = CStr(cmbStatus.SelectedItem),
                .Splits = ReadSplits()}
        End Function

        Private Sub btnAddTx_Click(sender As Object, e As EventArgs) _
                Handles btnAddTx.Click
            Guard(Sub()
                      If chkTransfer.Checked Then
                          Dim fromId = SelectedId(cmbRegAccount)
                          Dim toId = SelectedId(cmbTransferAccount)
                          If Not fromId.HasValue OrElse Not toId.HasValue Then
                              Throw New InvalidOperationException(
                                  "Pick both accounts for the transfer.")
                          End If
                          Dim d As DateTime
                          If Not TryParseDate(txtDate.Text, d) Then
                              Throw New FormatException(
                                  "Date must be YYYY-MM-DD.")
                          End If
                          Dim amt = Math.Abs(ParseCents(txtAmount.Text))
                          _db.AddTransfer(fromId.Value, toId.Value, Iso(d),
                                          amt, txtMemo.Text.Trim(),
                                          CStr(cmbStatus.SelectedItem))
                          SetStatus("Transfer recorded.")
                      Else
                          Dim t = EntryTransaction()
                          t.Id = 0
                          _db.AddTransaction(t)
                          SetStatus("Transaction added.")
                      End If
                      _selectedTxId = 0
                      RefreshAll()
                  End Sub)
        End Sub

        Private Sub btnUpdateTx_Click(sender As Object, e As EventArgs) _
                Handles btnUpdateTx.Click
            Guard(Sub()
                      If _selectedTxId = 0 Then
                          Throw New InvalidOperationException(
                              "Select a register row first.")
                      End If
                      _db.UpdateTransaction(EntryTransaction())
                      SetStatus("Saved. (Transfer edits mirror to the " &
                                "other account.)")
                      RefreshAll()
                  End Sub)
        End Sub

        Private Sub btnDeleteTx_Click(sender As Object, e As EventArgs) _
                Handles btnDeleteTx.Click
            Guard(Sub()
                      Dim t = SelectedTx()
                      If t Is Nothing Then Return
                      Dim msg = "Delete this transaction?"
                      If t.IsTransfer Then
                          msg = "Delete this transfer from BOTH accounts?"
                      End If
                      If MessageBox.Show(msg, "MoneyDesk",
                              MessageBoxButtons.YesNo,
                              MessageBoxIcon.Question) <> DialogResult.Yes Then
                          Return
                      End If
                      _db.DeleteTransaction(t.Id)
                      _selectedTxId = 0
                      RefreshAll()
                  End Sub)
        End Sub

        Private Sub btnClearEntry_Click(sender As Object, e As EventArgs) _
                Handles btnClearEntry.Click
            _selectedTxId = 0
            txtDate.Text = Iso(DateTime.Today)
            txtPayee.Text = "" : txtAmount.Text = "" : txtCheck.Text = ""
            txtMemo.Text = ""
            SelectId(cmbCategory, Nothing)
            cmbStatus.SelectedIndex = 0
            chkTransfer.Checked = False
            dgvSplits.Rows.Clear()
            UpdateSplitSum()
            txtPayee.Focus()
        End Sub

        Private Sub btnToggleCleared_Click(sender As Object, e As EventArgs) _
                Handles btnToggleCleared.Click
            Guard(Sub()
                      Dim t = SelectedTx()
                      If t Is Nothing Then Return
                      Dim nxt = If(t.Status = "", "C", "")
                      _db.SetTransactionStatus(t.Id, nxt)
                      RefreshAll()
                  End Sub)
        End Sub

        ' ---- Scheduled ---------------------------------------------------

        Private Sub RefreshScheduled()
            _schedRows = _db.ListScheduled()
            dgvSched.Rows.Clear()
            For Each s In _schedRows
                Dim i = dgvSched.Rows.Add(s.Name, s.AccountName, s.Payee,
                    s.CategoryName, FormatCents(s.AmountCents),
                    s.Frequency, s.NextDate, If(s.Active, "yes", "no"))
                If s.Overdue Then
                    dgvSched.Rows(i).DefaultCellStyle.ForeColor = Color.Red
                End If
            Next
        End Sub

        Private Function SelectedSched() As ScheduledRec
            If dgvSched.CurrentRow Is Nothing Then Return Nothing
            Dim i = dgvSched.CurrentRow.Index
            If i < 0 OrElse i >= _schedRows.Count Then Return Nothing
            Return _schedRows(i)
        End Function

        Private Sub dgvSched_SelectionChanged(sender As Object,
                e As EventArgs) Handles dgvSched.SelectionChanged
            Dim s = SelectedSched()
            If s Is Nothing Then Return
            _selectedSchedId = s.Id
            txtSchedName.Text = s.Name
            SelectId(cmbSchedAccount, s.AccountId)
            txtSchedPayee.Text = s.Payee
            SelectId(cmbSchedCategory, s.CategoryId)
            txtSchedAmount.Text = FormatCents(s.AmountCents)
            cmbSchedFreq.SelectedItem = s.Frequency
            txtSchedNext.Text = s.NextDate
            txtSchedEnd.Text = s.EndDate
            txtSchedMemo.Text = s.Memo
            chkSchedActive.Checked = s.Active
        End Sub

        Private Function EntryScheduled() As ScheduledRec
            Dim acctId = SelectedId(cmbSchedAccount)
            If Not acctId.HasValue Then
                Throw New InvalidOperationException("Pick an account first.")
            End If
            Dim d As DateTime
            If Not TryParseDate(txtSchedNext.Text, d) Then
                Throw New FormatException("Next date must be YYYY-MM-DD.")
            End If
            Dim endIso = ""
            If txtSchedEnd.Text.Trim() <> "" Then
                Dim ed As DateTime
                If Not TryParseDate(txtSchedEnd.Text, ed) Then
                    Throw New FormatException("End date must be YYYY-MM-DD.")
                End If
                endIso = Iso(ed)
            End If
            Return New ScheduledRec With {
                .Id = _selectedSchedId, .Name = txtSchedName.Text.Trim(),
                .AccountId = acctId.Value, .Payee = txtSchedPayee.Text.Trim(),
                .CategoryId = SelectedId(cmbSchedCategory),
                .AmountCents = ParseCents(txtSchedAmount.Text),
                .Memo = txtSchedMemo.Text.Trim(),
                .Frequency = CStr(cmbSchedFreq.SelectedItem),
                .NextDate = Iso(d), .EndDate = endIso,
                .Active = chkSchedActive.Checked}
        End Function

        Private Sub btnAddSched_Click(sender As Object, e As EventArgs) _
                Handles btnAddSched.Click
            Guard(Sub()
                      Dim s = EntryScheduled() : s.Id = 0
                      _db.AddScheduled(s)
                      SetStatus("Scheduled item added.")
                      RefreshAll()
                  End Sub)
        End Sub

        Private Sub btnUpdateSched_Click(sender As Object, e As EventArgs) _
                Handles btnUpdateSched.Click
            Guard(Sub()
                      If _selectedSchedId = 0 Then
                          Throw New InvalidOperationException(
                              "Select a scheduled row first.")
                      End If
                      _db.UpdateScheduled(EntryScheduled())
                      RefreshAll()
                  End Sub)
        End Sub

        Private Sub btnDeleteSched_Click(sender As Object, e As EventArgs) _
                Handles btnDeleteSched.Click
            Guard(Sub()
                      Dim s = SelectedSched()
                      If s Is Nothing Then Return
                      _db.DeleteScheduled(s.Id)
                      _selectedSchedId = 0
                      RefreshAll()
                  End Sub)
        End Sub

        Private Sub btnEnterSched_Click(sender As Object, e As EventArgs) _
                Handles btnEnterSched.Click
            Guard(Sub()
                      Dim s = SelectedSched()
                      If s Is Nothing Then Return
                      _db.EnterScheduled(s.Id)
                      SetStatus("Entered " & s.Name & ".")
                      RefreshAll()
                  End Sub)
        End Sub

        Private Sub btnSkipSched_Click(sender As Object, e As EventArgs) _
                Handles btnSkipSched.Click
            Guard(Sub()
                      Dim s = SelectedSched()
                      If s Is Nothing Then Return
                      _db.SkipScheduled(s.Id)
                      RefreshAll()
                  End Sub)
        End Sub

        ' ---- Budgets -----------------------------------------------------

        Private Sub RefreshBudgets()
            dgvBudgets.Rows.Clear()
            Dim month = txtBudgetMonth.Text.Trim()
            If month.Length <> 7 Then Return
            For Each b In _db.BudgetVsActual(month)
                Dim i = dgvBudgets.Rows.Add(b.CategoryName, b.Kind,
                    FormatCents(b.PlannedCents),
                    FormatCents(b.ActualCents),
                    FormatCents(b.OverUnderCents),
                    If(b.HasOverride, "yes", ""))
                If b.Kind = "expense" AndAlso b.OverUnderCents < 0 Then
                    dgvBudgets.Rows(i).DefaultCellStyle.ForeColor = Color.Red
                End If
            Next
        End Sub

        Private Sub btnRefreshBudgets_Click(sender As Object, e As EventArgs) _
                Handles btnRefreshBudgets.Click
            Guard(Sub() RefreshBudgets())
        End Sub

        Private Sub btnSetBudget_Click(sender As Object, e As EventArgs) _
                Handles btnSetBudget.Click
            Guard(Sub()
                      Dim catId = SelectedId(cmbBudgetCategory)
                      If Not catId.HasValue Then Return
                      Dim month = If(chkBudgetOverride.Checked,
                                     txtBudgetMonth.Text.Trim(), "")
                      _db.SetBudget(catId.Value, month,
                                    Math.Abs(ParseCents(txtBudgetAmount.Text)))
                      RefreshBudgets()
                  End Sub)
        End Sub

        Private Sub btnDeleteBudget_Click(sender As Object, e As EventArgs) _
                Handles btnDeleteBudget.Click
            Guard(Sub()
                      Dim catId = SelectedId(cmbBudgetCategory)
                      If Not catId.HasValue Then Return
                      Dim month = If(chkBudgetOverride.Checked,
                                     txtBudgetMonth.Text.Trim(), "")
                      _db.DeleteBudget(catId.Value, month)
                      RefreshBudgets()
                  End Sub)
        End Sub

        ' ---- Reports -------------------------------------------------------

        Private Function ReportTypeKey() As String
            Select Case cmbReportType.SelectedIndex
                Case 0 : Return "spending"
                Case 1 : Return "income"
                Case 2 : Return "payee"
                Case 3 : Return "income-vs-expenses"
                Case Else : Return "networth"
            End Select
        End Function

        Private Sub btnRunReport_Click(sender As Object, e As EventArgs) _
                Handles btnRunReport.Click
            Guard(Sub()
                      Dim f As DateTime, t As DateTime
                      If Not TryParseDate(txtFrom.Text, f) OrElse
                         Not TryParseDate(txtTo.Text, t) Then
                          Throw New FormatException(
                              "From/To must be YYYY-MM-DD.")
                      End If
                      _reportTitle = CStr(cmbReportType.SelectedItem) &
                          "  " & Iso(f) & " to " & Iso(t)
                      _reportRows = _db.BuildReport(ReportTypeKey(),
                          Iso(f), Iso(t), chkRollup.Checked)
                      Dim totalLabel = "Total"
                      If ReportTypeKey() = "networth" Then
                          totalLabel = "Latest (total of months shown is " &
                                       "not meaningful)"
                      End If
                      txtReport.Text = Db.ReportToText(_reportTitle,
                          _reportRows, totalLabel).Replace(vbLf, vbCrLf)
                      pnlChart.Invalidate()
                  End Sub)
        End Sub

        ' Simple horizontal bar chart of the current report rows.
        Private Sub pnlChart_Paint(sender As Object, e As PaintEventArgs) _
                Handles pnlChart.Paint
            Dim g = e.Graphics
            g.Clear(Color.White)
            If _reportRows.Count = 0 Then
                g.DrawString("Run a report to see its chart.",
                             Font, Brushes.Gray, 10, 10)
                Return
            End If
            Dim rows = _reportRows
            If rows.Count > 18 Then rows = rows.GetRange(0, 18)
            Dim maxAbs As Long = 1
            For Each r In rows
                maxAbs = Math.Max(maxAbs, Math.Abs(r.AmountCents))
            Next
            Dim labelW = 130
            Dim barMax = Math.Max(40, pnlChart.Width - labelW - 90)
            Dim rowH = Math.Max(14, (pnlChart.Height - 16) \ rows.Count)
            Using titleFont As New Font(Font, FontStyle.Bold)
                g.DrawString(_reportTitle, titleFont, Brushes.Black, 8, 4)
            End Using
            Dim y = 26
            For Each r In rows
                Dim label = r.Label
                If label.Length > 20 Then label = label.Substring(0, 20)
                g.DrawString(label, Font, Brushes.Black, 8, y)
                Dim w = CInt(barMax * Math.Abs(r.AmountCents) / maxAbs)
                Dim brush = If(r.AmountCents >= 0, Brushes.SteelBlue,
                               Brushes.Firebrick)
                g.FillRectangle(brush, labelW, y + 1, Math.Max(1, w),
                                rowH - 5)
                g.DrawString(FormatCents(r.AmountCents), Font,
                             Brushes.Black, labelW + w + 4, y)
                y += rowH
            Next
        End Sub

        Private Sub btnExportCsv_Click(sender As Object, e As EventArgs) _
                Handles btnExportCsv.Click
            Guard(Sub()
                      If _reportRows.Count = 0 Then
                          Throw New InvalidOperationException(
                              "Run a report first.")
                      End If
                      Using dlg As New SaveFileDialog With {
                              .Filter = "CSV files (*.csv)|*.csv",
                              .FileName = "moneydesk-" & ReportTypeKey() & ".csv"}
                          If dlg.ShowDialog() <> DialogResult.OK Then Return
                          File.WriteAllText(dlg.FileName,
                                            Db.ReportToCsv(_reportRows))
                          SetStatus("Wrote " & dlg.FileName)
                      End Using
                  End Sub)
        End Sub

        Private Sub btnPrintReport_Click(sender As Object, e As EventArgs) _
                Handles btnPrintReport.Click
            Guard(Sub()
                      If txtReport.Text.Trim() = "" Then
                          Throw New InvalidOperationException(
                              "Run a report first.")
                      End If
                      _printLines = txtReport.Text.Replace(vbCrLf, vbLf).
                          Split(vbLf(0))
                      _printIndex = 0
                      Using doc As New PrintDocument()
                          AddHandler doc.PrintPage, AddressOf PrintReportPage
                          Using dlg As New PrintDialog With {.Document = doc}
                              If dlg.ShowDialog() = DialogResult.OK Then
                                  doc.Print()
                              End If
                          End Using
                      End Using
                  End Sub)
        End Sub

        Private Sub PrintReportPage(sender As Object,
                                    e As PrintPageEventArgs)
            Using f As New Font("Consolas", 10.0!)
                Dim y As Single = e.MarginBounds.Top
                Dim lineH = f.GetHeight(e.Graphics)
                While _printIndex < _printLines.Length AndAlso
                      y + lineH <= e.MarginBounds.Bottom
                    e.Graphics.DrawString(_printLines(_printIndex), f,
                                          Brushes.Black,
                                          e.MarginBounds.Left, y)
                    y += lineH
                    _printIndex += 1
                End While
                e.HasMorePages = _printIndex < _printLines.Length
            End Using
        End Sub

        ' ---- Import ---------------------------------------------------------

        Private Function MapCombos() As ComboBox()
            Return {cmbMapDate, cmbMapPayee, cmbMapAmount, cmbMapDebit,
                    cmbMapCredit, cmbMapMemo, cmbMapCheck}
        End Function

        ' Import needs a destination account. With none in the
        ' database, guide the user to create one instead of failing;
        ' with accounts present but none picked, pick the first.
        Private Function EnsureImportAccount() As Boolean
            If _accounts.Count = 0 Then
                MessageBox.Show(
                    "Add an account first, then import into it." &
                    vbCrLf & vbCrLf &
                    "Use the Accounts & Categories tab to add the " &
                    "account this bank file belongs to, then come " &
                    "back to Import.",
                    "MoneyDesk", MessageBoxButtons.OK,
                    MessageBoxIcon.Information)
                tabMain.SelectedTab = tabManage
                txtAcctName.Focus()
                Return False
            End If
            If Not SelectedId(cmbImportAccount).HasValue Then
                SelectId(cmbImportAccount, _accounts(0).Id)
            End If
            Return SelectedId(cmbImportAccount).HasValue
        End Function

        Private Sub btnBrowseImport_Click(sender As Object, e As EventArgs) _
                Handles btnBrowseImport.Click
            Guard(Sub()
                      If Not EnsureImportAccount() Then Return
                      Using dlg As New OpenFileDialog With {
                              .Filter =
                                  "Bank files (*.csv;*.qif;*.ofx;*.qfx)|" &
                                  "*.csv;*.qif;*.ofx;*.qfx|" &
                                  "All files (*.*)|*.*"}
                          If dlg.ShowDialog() = DialogResult.OK Then
                              txtImportFile.Text = dlg.FileName
                              LoadImport()
                          End If
                      End Using
                  End Sub)
        End Sub

        Private Sub btnLoadImport_Click(sender As Object, e As EventArgs) _
                Handles btnLoadImport.Click
            Guard(Sub() LoadImport())
        End Sub

        ' Read a bank file even if it is still open in Excel or
        ' another program (shared read), honouring its encoding
        ' mark when it has one.
        Private Function ReadImportText(path As String) As String
            Using fs As New FileStream(path, FileMode.Open,
                                       FileAccess.Read,
                                       FileShare.ReadWrite)
                Using reader As New StreamReader(fs, Encoding.UTF8, True)
                    Return reader.ReadToEnd()
                End Using
            End Using
        End Function

        Private Sub LoadImport()
            If Not EnsureImportAccount() Then Return
            Dim path = txtImportFile.Text.Trim().Trim(""""c)
            If path = "" OrElse Not File.Exists(path) Then
                MessageBox.Show("Pick an import file first " &
                                "(Browse...).", "MoneyDesk",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information)
                Return
            End If
            Dim acctId = SelectedId(cmbImportAccount)
            Dim text As String
            Try
                text = ReadImportText(path)
            Catch ex As IOException
                MessageBox.Show(
                    "MoneyDesk could not read that file. If it is " &
                    "open in Excel or another program, close it " &
                    "there (or save a copy) and click Load again." &
                    vbCrLf & vbCrLf & ex.Message, "MoneyDesk",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            Catch ex As UnauthorizedAccessException
                MessageBox.Show(
                    "MoneyDesk is not allowed to read that file. " &
                    "Check the file's permissions, or copy it to " &
                    "your Documents folder and load the copy." &
                    vbCrLf & vbCrLf & ex.Message, "MoneyDesk",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End Try
            If text.Trim() = "" Then
                MessageBox.Show(
                    "That file is empty, so there is nothing to " &
                    "import. Download the file from your bank " &
                    "again and load the new copy.", "MoneyDesk",
                    MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Dim format = DetectImportFormat(path, text)
            Dim skipped = 0
            Dim headers As New List(Of String)
            If format = "csv" Then
                Dim layout = AnalyzeCsv(text)
                headers = layout.Headers
                If cmbMapDate.Items.Count = 0 OrElse
                   CStr(cmbMapDate.Tag) <> path Then
                    ' Fresh file: fill mapping combos + guess.
                    For Each cmb In MapCombos()
                        cmb.Items.Clear()
                        cmb.Items.Add("(none)")
                        For Each h In headers : cmb.Items.Add(h) : Next
                        cmb.Tag = path
                    Next
                    Dim guess = layout.Mapping
                    Dim picks = {guess.DateCol, guess.PayeeCol,
                                 guess.AmountCol, guess.DebitCol,
                                 guess.CreditCol, guess.MemoCol,
                                 guess.CheckCol}
                    Dim combos = MapCombos()
                    For i = 0 To combos.Length - 1
                        combos(i).SelectedIndex = picks(i) + 1
                    Next
                End If
                Dim map As New CsvMapping With {
                    .DateCol = cmbMapDate.SelectedIndex - 1,
                    .PayeeCol = cmbMapPayee.SelectedIndex - 1,
                    .AmountCol = cmbMapAmount.SelectedIndex - 1,
                    .DebitCol = cmbMapDebit.SelectedIndex - 1,
                    .CreditCol = cmbMapCredit.SelectedIndex - 1,
                    .MemoCol = cmbMapMemo.SelectedIndex - 1,
                    .CheckCol = cmbMapCheck.SelectedIndex - 1}
                If map.DateCol < 0 OrElse
                   (map.AmountCol < 0 AndAlso map.DebitCol < 0 AndAlso
                    map.CreditCol < 0) Then
                    lblImportStatus.Text =
                        "No rows loaded - check the column mapping."
                    MessageBox.Show(
                        "MoneyDesk could not tell which columns are " &
                        "the date and the amount in this file." &
                        vbCrLf & vbCrLf &
                        "Set the Date box and the Amount box (or " &
                        "the Debit and Credit boxes) under the file " &
                        "name to the right columns, then click " &
                        "Load again." & vbCrLf & vbCrLf &
                        "Columns found: " &
                        String.Join(", ", headers), "MoneyDesk",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information)
                    Return
                End If
                _importRows = ParseCsv(text, map, skipped)
            ElseIf format = "qif" Then
                _importRows = ParseQif(text, skipped)
            Else
                _importRows = ParseOfx(text, skipped)
            End If
            _db.FlagDuplicates(acctId.Value, _importRows)
            dgvImport.Rows.Clear()
            Dim dups = 0
            For Each r In _importRows
                If r.IsDuplicate Then dups += 1
                dgvImport.Rows.Add(r.Include, r.Date, r.Payee,
                    FormatCents(r.AmountCents), r.Memo, r.CheckNumber,
                    If(r.IsDuplicate, "DUPLICATE", ""))
            Next
            lblImportStatus.Text = _importRows.Count & " rows (" &
                format.ToUpperInvariant() & "), " & dups &
                " duplicates unchecked, " & skipped & " unparsable skipped."
            If _importRows.Count = 0 Then
                Dim hint = "MoneyDesk read the file but found no " &
                    "transactions it could understand (" & skipped &
                    " line(s) skipped)."
                If format = "csv" Then
                    hint &= vbCrLf & vbCrLf &
                        "Check the column mapping boxes under the " &
                        "file name - Date and Amount (or Debit and " &
                        "Credit) must point at the right columns - " &
                        "then click Load again." & vbCrLf & vbCrLf &
                        "Columns found: " &
                        String.Join(", ", headers)
                Else
                    hint &= vbCrLf & vbCrLf &
                        "Check that the file really is a " &
                        format.ToUpperInvariant() &
                        " bank file, or download it from your " &
                        "bank again."
                End If
                MessageBox.Show(hint, "MoneyDesk",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information)
            End If
        End Sub

        Private Sub btnCommitImport_Click(sender As Object, e As EventArgs) _
                Handles btnCommitImport.Click
            Guard(Sub()
                      If Not EnsureImportAccount() Then Return
                      Dim acctId = SelectedId(cmbImportAccount)
                      If Not acctId.HasValue OrElse _importRows.Count = 0 Then
                          MessageBox.Show(
                              "Load an import file first.",
                              "MoneyDesk", MessageBoxButtons.OK,
                              MessageBoxIcon.Information)
                          Return
                      End If
                      dgvImport.EndEdit()
                      For i = 0 To _importRows.Count - 1
                          _importRows(i).Include =
                              CBool(dgvImport.Rows(i).Cells("include").Value)
                      Next
                      Dim n = _db.CommitImport(acctId.Value, _importRows)
                      SetStatus("Imported " & n & " transactions.")
                      _importRows = New List(Of ImportRow)
                      dgvImport.Rows.Clear()
                      lblImportStatus.Text = "Imported " & n & " rows."
                      RefreshAll()
                  End Sub)
        End Sub

        ' ---- Manage: accounts / categories / reconcile ---------------------

        Private Sub RefreshManage()
            dgvAccounts.Rows.Clear()
            For Each a In _accounts
                dgvAccounts.Rows.Add(a.Name, a.Type, a.Institution,
                    FormatCents(a.BalanceCents), If(a.Closed, "yes", ""))
            Next
            dgvCategories.Rows.Clear()
            For Each c In _categories
                dgvCategories.Rows.Add(c.DisplayName, c.Kind,
                                       If(c.Hidden, "yes", ""))
            Next
        End Sub

        Private Sub dgvAccounts_SelectionChanged(sender As Object,
                e As EventArgs) Handles dgvAccounts.SelectionChanged
            If dgvAccounts.CurrentRow Is Nothing Then Return
            Dim i = dgvAccounts.CurrentRow.Index
            If i < 0 OrElse i >= _accounts.Count Then Return
            Dim a = _accounts(i)
            _selectedAccountId = a.Id
            txtAcctName.Text = a.Name
            cmbAcctType.SelectedItem = a.Type
            txtAcctInst.Text = a.Institution
            txtAcctOpening.Text = FormatCents(a.OpeningCents)
            txtAcctOpeningDate.Text = a.OpeningDate
            chkAcctClosed.Checked = a.Closed
            txtAcctNote.Text = a.Note
        End Sub

        Private Function EntryAccount() As AccountRec
            Dim opening As Long = 0
            If txtAcctOpening.Text.Trim() <> "" Then
                opening = ParseCents(txtAcctOpening.Text)
            End If
            Dim openDate = ""
            If txtAcctOpeningDate.Text.Trim() <> "" Then
                Dim d As DateTime
                If Not TryParseDate(txtAcctOpeningDate.Text, d) Then
                    Throw New FormatException(
                        "Opening date must be YYYY-MM-DD.")
                End If
                openDate = Iso(d)
            End If
            Return New AccountRec With {
                .Id = _selectedAccountId, .Name = txtAcctName.Text.Trim(),
                .Type = CStr(cmbAcctType.SelectedItem),
                .Institution = txtAcctInst.Text.Trim(),
                .OpeningCents = opening, .OpeningDate = openDate,
                .Closed = chkAcctClosed.Checked,
                .Note = txtAcctNote.Text.Trim()}
        End Function

        Private Sub btnAddAccount_Click(sender As Object, e As EventArgs) _
                Handles btnAddAccount.Click
            Guard(Sub()
                      Dim a = EntryAccount() : a.Id = 0
                      _db.AddAccount(a)
                      SetStatus("Account added.")
                      RefreshAll()
                  End Sub)
        End Sub

        Private Sub btnUpdateAccount_Click(sender As Object, e As EventArgs) _
                Handles btnUpdateAccount.Click
            Guard(Sub()
                      If _selectedAccountId = 0 Then
                          Throw New InvalidOperationException(
                              "Select an account first.")
                      End If
                      _db.UpdateAccount(EntryAccount())
                      RefreshAll()
                  End Sub)
        End Sub

        Private Sub btnDeleteAccount_Click(sender As Object, e As EventArgs) _
                Handles btnDeleteAccount.Click
            Guard(Sub()
                      If _selectedAccountId = 0 Then Return
                      If MessageBox.Show("Delete this account?",
                              "MoneyDesk", MessageBoxButtons.YesNo,
                              MessageBoxIcon.Question) <> DialogResult.Yes Then
                          Return
                      End If
                      _db.DeleteAccount(_selectedAccountId)
                      _selectedAccountId = 0
                      RefreshAll()
                  End Sub)
        End Sub

        Private Sub dgvCategories_SelectionChanged(sender As Object,
                e As EventArgs) Handles dgvCategories.SelectionChanged
            If dgvCategories.CurrentRow Is Nothing Then Return
            Dim i = dgvCategories.CurrentRow.Index
            If i < 0 OrElse i >= _categories.Count Then Return
            Dim c = _categories(i)
            _selectedCategoryId = c.Id
            txtCatName.Text = c.Name
            SelectId(cmbCatParent, c.ParentId)
            cmbCatKind.SelectedItem = c.Kind
            chkCatHidden.Checked = c.Hidden
        End Sub

        Private Sub btnAddCategory_Click(sender As Object, e As EventArgs) _
                Handles btnAddCategory.Click
            Guard(Sub()
                      _db.AddCategory(txtCatName.Text.Trim(),
                          SelectedId(cmbCatParent),
                          CStr(cmbCatKind.SelectedItem))
                      SetStatus("Category added.")
                      RefreshAll()
                  End Sub)
        End Sub

        Private Sub btnUpdateCategory_Click(sender As Object, e As EventArgs) _
                Handles btnUpdateCategory.Click
            Guard(Sub()
                      If _selectedCategoryId = 0 Then
                          Throw New InvalidOperationException(
                              "Select a category first.")
                      End If
                      _db.UpdateCategory(New CategoryRec With {
                          .Id = _selectedCategoryId,
                          .Name = txtCatName.Text.Trim(),
                          .ParentId = SelectedId(cmbCatParent),
                          .Kind = CStr(cmbCatKind.SelectedItem),
                          .Hidden = chkCatHidden.Checked})
                      RefreshAll()
                  End Sub)
        End Sub

        Private Sub btnDeleteCategory_Click(sender As Object, e As EventArgs) _
                Handles btnDeleteCategory.Click
            Guard(Sub()
                      If _selectedCategoryId = 0 Then Return
                      _db.DeleteCategory(_selectedCategoryId)
                      _selectedCategoryId = 0
                      RefreshAll()
                  End Sub)
        End Sub

        Private Function EntryReconcile() As ReconcileResult
            Dim acctId = SelectedId(cmbRecAccount)
            If Not acctId.HasValue Then
                Throw New InvalidOperationException("Pick an account.")
            End If
            Dim d As DateTime
            If Not TryParseDate(txtRecDate.Text, d) Then
                Throw New FormatException("Statement date must be YYYY-MM-DD.")
            End If
            Return _db.ReconcileCheck(acctId.Value, Iso(d),
                                      ParseCents(txtRecStatement.Text))
        End Function

        Private Sub btnRecCheck_Click(sender As Object, e As EventArgs) _
                Handles btnRecCheck.Click
            Guard(Sub()
                      Dim r = EntryReconcile()
                      lblRecResult.Text =
                          "Cleared balance: " & FormatCents(r.ClearedCents) &
                          "   Statement: " & FormatCents(r.StatementCents) &
                          "   Difference: " & FormatCents(r.DifferenceCents) &
                          If(r.IsReconciled, "   RECONCILED",
                             "   (toggle cleared on register rows until " &
                             "the difference is zero)")
                  End Sub)
        End Sub

        Private Sub btnRecMark_Click(sender As Object, e As EventArgs) _
                Handles btnRecMark.Click
            Guard(Sub()
                      Dim r = EntryReconcile()
                      If Not r.IsReconciled AndAlso
                         MessageBox.Show(
                            "Difference is " &
                            FormatCents(r.DifferenceCents) &
                            ", not zero. Mark reconciled anyway?",
                            "MoneyDesk", MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question) <> DialogResult.Yes Then
                          Return
                      End If
                      Dim acctId = SelectedId(cmbRecAccount).Value
                      Dim d As DateTime
                      TryParseDate(txtRecDate.Text, d)
                      Dim n = _db.MarkReconciled(acctId, Iso(d))
                      lblRecResult.Text = "Marked " & n &
                          " transactions reconciled."
                      RefreshAll()
                  End Sub)
        End Sub

        ' ---- menu -----------------------------------------------------------

        Private Sub mnuOpenDb_Click(sender As Object, e As EventArgs) _
                Handles mnuOpenDb.Click
            Using dlg As New OpenFileDialog With {
                    .Filter = "MoneyDesk databases (*.db)|*.db|All files (*.*)|*.*"}
                If dlg.ShowDialog() = DialogResult.OK Then
                    OpenDatabase(dlg.FileName)
                End If
            End Using
        End Sub

        Private Sub mnuNewDb_Click(sender As Object, e As EventArgs) _
                Handles mnuNewDb.Click
            Using dlg As New SaveFileDialog With {
                    .Filter = "MoneyDesk databases (*.db)|*.db",
                    .FileName = "moneydesk.db"}
                If dlg.ShowDialog() = DialogResult.OK Then
                    Guard(Sub()
                              If File.Exists(dlg.FileName) Then
                                  File.Delete(dlg.FileName)
                              End If
                              OpenDatabase(dlg.FileName)
                          End Sub)
                End If
            End Using
        End Sub

        Private Sub mnuBackup_Click(sender As Object, e As EventArgs) _
                Handles mnuBackup.Click
            Guard(Sub()
                      Dim dest = _db.Backup()
                      SetStatus("Backup written: " & dest)
                      MessageBox.Show("Backup written:" & vbCrLf & dest,
                                      "MoneyDesk", MessageBoxButtons.OK,
                                      MessageBoxIcon.Information)
                  End Sub)
        End Sub

        Private Sub mnuExit_Click(sender As Object, e As EventArgs) _
                Handles mnuExit.Click
            Close()
        End Sub

        Private Sub mnuReconcile_Click(sender As Object, e As EventArgs) _
                Handles mnuReconcile.Click
            tabMain.SelectedTab = tabManage
            txtRecStatement.Focus()
        End Sub

        Private Sub mnuManage_Click(sender As Object, e As EventArgs) _
                Handles mnuManage.Click
            tabMain.SelectedTab = tabManage
        End Sub

        Private Sub mnuAbout_Click(sender As Object, e As EventArgs) _
                Handles mnuAbout.Click
            tabMain.SelectedTab = tabAbout
        End Sub

    End Class

End Namespace
