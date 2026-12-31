Option Strict On
Option Explicit On

Namespace MoneyDesk

    ' FMain designer file - open FMain in the Visual Studio form
    ' designer and drag controls around as you like. Every control
    ' is declared and placed here; FMain.vb holds only event wiring
    ' and logic. Grid columns are set up in FMain.vb because they
    ' mirror the database shape.
    Partial Public Class FMain
        Inherits System.Windows.Forms.Form

        Private components As System.ComponentModel.IContainer

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub

        Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()

            Me.mnuMain = New System.Windows.Forms.MenuStrip()
            Me.mnuFile = New System.Windows.Forms.ToolStripMenuItem()
            Me.mnuOpenDb = New System.Windows.Forms.ToolStripMenuItem()
            Me.mnuNewDb = New System.Windows.Forms.ToolStripMenuItem()
            Me.mnuBackup = New System.Windows.Forms.ToolStripMenuItem()
            Me.mnuSep1 = New System.Windows.Forms.ToolStripSeparator()
            Me.mnuExit = New System.Windows.Forms.ToolStripMenuItem()
            Me.mnuTools = New System.Windows.Forms.ToolStripMenuItem()
            Me.mnuReconcile = New System.Windows.Forms.ToolStripMenuItem()
            Me.mnuManage = New System.Windows.Forms.ToolStripMenuItem()
            Me.mnuHelp = New System.Windows.Forms.ToolStripMenuItem()
            Me.mnuAbout = New System.Windows.Forms.ToolStripMenuItem()
            Me.staMain = New System.Windows.Forms.StatusStrip()
            Me.lblStatus = New System.Windows.Forms.ToolStripStatusLabel()
            Me.tabMain = New System.Windows.Forms.TabControl()
            Me.tabHome = New System.Windows.Forms.TabPage()
            Me.tabRegister = New System.Windows.Forms.TabPage()
            Me.tabScheduled = New System.Windows.Forms.TabPage()
            Me.tabBudgets = New System.Windows.Forms.TabPage()
            Me.tabReports = New System.Windows.Forms.TabPage()
            Me.tabImport = New System.Windows.Forms.TabPage()
            Me.tabManage = New System.Windows.Forms.TabPage()
            Me.tabAbout = New System.Windows.Forms.TabPage()
            Me.lblHomeTitle = New System.Windows.Forms.Label()
            Me.dgvHome = New System.Windows.Forms.DataGridView()
            Me.lblNetWorth = New System.Windows.Forms.Label()
            Me.lblNetWorthValue = New System.Windows.Forms.Label()
            Me.lblForecast = New System.Windows.Forms.Label()
            Me.lblForecastValue = New System.Windows.Forms.Label()
            Me.btnRefreshHome = New System.Windows.Forms.Button()
            Me.lblDueTitle = New System.Windows.Forms.Label()
            Me.dgvDue = New System.Windows.Forms.DataGridView()
            Me.btnEnterDue = New System.Windows.Forms.Button()
            Me.btnSkipDue = New System.Windows.Forms.Button()
            Me.lblHomeHint = New System.Windows.Forms.Label()
            Me.lblRegAccount = New System.Windows.Forms.Label()
            Me.cmbRegAccount = New System.Windows.Forms.ComboBox()
            Me.lblRegBalance = New System.Windows.Forms.Label()
            Me.lblSearch = New System.Windows.Forms.Label()
            Me.txtSearch = New System.Windows.Forms.TextBox()
            Me.btnSearch = New System.Windows.Forms.Button()
            Me.btnClearSearch = New System.Windows.Forms.Button()
            Me.dgvRegister = New System.Windows.Forms.DataGridView()
            Me.lblDate = New System.Windows.Forms.Label()
            Me.txtDate = New System.Windows.Forms.TextBox()
            Me.lblPayee = New System.Windows.Forms.Label()
            Me.txtPayee = New System.Windows.Forms.TextBox()
            Me.lblCategory = New System.Windows.Forms.Label()
            Me.cmbCategory = New System.Windows.Forms.ComboBox()
            Me.lblAmount = New System.Windows.Forms.Label()
            Me.txtAmount = New System.Windows.Forms.TextBox()
            Me.lblCheck = New System.Windows.Forms.Label()
            Me.txtCheck = New System.Windows.Forms.TextBox()
            Me.lblStatusEntry = New System.Windows.Forms.Label()
            Me.cmbStatus = New System.Windows.Forms.ComboBox()
            Me.lblMemo = New System.Windows.Forms.Label()
            Me.txtMemo = New System.Windows.Forms.TextBox()
            Me.chkTransfer = New System.Windows.Forms.CheckBox()
            Me.cmbTransferAccount = New System.Windows.Forms.ComboBox()
            Me.btnAddTx = New System.Windows.Forms.Button()
            Me.btnUpdateTx = New System.Windows.Forms.Button()
            Me.btnDeleteTx = New System.Windows.Forms.Button()
            Me.btnClearEntry = New System.Windows.Forms.Button()
            Me.btnToggleCleared = New System.Windows.Forms.Button()
            Me.lblSplits = New System.Windows.Forms.Label()
            Me.lblSplitSum = New System.Windows.Forms.Label()
            Me.btnAddSplitRow = New System.Windows.Forms.Button()
            Me.dgvSplits = New System.Windows.Forms.DataGridView()
            Me.dgvSched = New System.Windows.Forms.DataGridView()
            Me.lblSchedName = New System.Windows.Forms.Label()
            Me.txtSchedName = New System.Windows.Forms.TextBox()
            Me.lblSchedAccount = New System.Windows.Forms.Label()
            Me.cmbSchedAccount = New System.Windows.Forms.ComboBox()
            Me.lblSchedPayee = New System.Windows.Forms.Label()
            Me.txtSchedPayee = New System.Windows.Forms.TextBox()
            Me.lblSchedCategory = New System.Windows.Forms.Label()
            Me.cmbSchedCategory = New System.Windows.Forms.ComboBox()
            Me.lblSchedAmount = New System.Windows.Forms.Label()
            Me.txtSchedAmount = New System.Windows.Forms.TextBox()
            Me.lblSchedFreq = New System.Windows.Forms.Label()
            Me.cmbSchedFreq = New System.Windows.Forms.ComboBox()
            Me.lblSchedNext = New System.Windows.Forms.Label()
            Me.txtSchedNext = New System.Windows.Forms.TextBox()
            Me.lblSchedEnd = New System.Windows.Forms.Label()
            Me.txtSchedEnd = New System.Windows.Forms.TextBox()
            Me.lblSchedMemo = New System.Windows.Forms.Label()
            Me.txtSchedMemo = New System.Windows.Forms.TextBox()
            Me.chkSchedActive = New System.Windows.Forms.CheckBox()
            Me.btnAddSched = New System.Windows.Forms.Button()
            Me.btnUpdateSched = New System.Windows.Forms.Button()
            Me.btnDeleteSched = New System.Windows.Forms.Button()
            Me.btnEnterSched = New System.Windows.Forms.Button()
            Me.btnSkipSched = New System.Windows.Forms.Button()
            Me.lblSchedHint = New System.Windows.Forms.Label()
            Me.lblBudgetMonth = New System.Windows.Forms.Label()
            Me.txtBudgetMonth = New System.Windows.Forms.TextBox()
            Me.btnRefreshBudgets = New System.Windows.Forms.Button()
            Me.dgvBudgets = New System.Windows.Forms.DataGridView()
            Me.lblBudgetCategory = New System.Windows.Forms.Label()
            Me.cmbBudgetCategory = New System.Windows.Forms.ComboBox()
            Me.lblBudgetAmount = New System.Windows.Forms.Label()
            Me.txtBudgetAmount = New System.Windows.Forms.TextBox()
            Me.chkBudgetOverride = New System.Windows.Forms.CheckBox()
            Me.btnSetBudget = New System.Windows.Forms.Button()
            Me.btnDeleteBudget = New System.Windows.Forms.Button()
            Me.lblBudgetHint = New System.Windows.Forms.Label()
            Me.lblReportType = New System.Windows.Forms.Label()
            Me.cmbReportType = New System.Windows.Forms.ComboBox()
            Me.lblFrom = New System.Windows.Forms.Label()
            Me.txtFrom = New System.Windows.Forms.TextBox()
            Me.lblTo = New System.Windows.Forms.Label()
            Me.txtTo = New System.Windows.Forms.TextBox()
            Me.chkRollup = New System.Windows.Forms.CheckBox()
            Me.btnRunReport = New System.Windows.Forms.Button()
            Me.txtReport = New System.Windows.Forms.TextBox()
            Me.pnlChart = New System.Windows.Forms.Panel()
            Me.btnPrintReport = New System.Windows.Forms.Button()
            Me.btnExportCsv = New System.Windows.Forms.Button()
            Me.lblReportHint = New System.Windows.Forms.Label()
            Me.lblImportAccount = New System.Windows.Forms.Label()
            Me.cmbImportAccount = New System.Windows.Forms.ComboBox()
            Me.lblImportFile = New System.Windows.Forms.Label()
            Me.txtImportFile = New System.Windows.Forms.TextBox()
            Me.btnBrowseImport = New System.Windows.Forms.Button()
            Me.btnLoadImport = New System.Windows.Forms.Button()
            Me.lblMapDate = New System.Windows.Forms.Label()
            Me.cmbMapDate = New System.Windows.Forms.ComboBox()
            Me.lblMapPayee = New System.Windows.Forms.Label()
            Me.cmbMapPayee = New System.Windows.Forms.ComboBox()
            Me.lblMapAmount = New System.Windows.Forms.Label()
            Me.cmbMapAmount = New System.Windows.Forms.ComboBox()
            Me.lblMapDebit = New System.Windows.Forms.Label()
            Me.cmbMapDebit = New System.Windows.Forms.ComboBox()
            Me.lblMapCredit = New System.Windows.Forms.Label()
            Me.cmbMapCredit = New System.Windows.Forms.ComboBox()
            Me.lblMapMemo = New System.Windows.Forms.Label()
            Me.cmbMapMemo = New System.Windows.Forms.ComboBox()
            Me.lblMapCheck = New System.Windows.Forms.Label()
            Me.cmbMapCheck = New System.Windows.Forms.ComboBox()
            Me.lblImportHint = New System.Windows.Forms.Label()
            Me.dgvImport = New System.Windows.Forms.DataGridView()
            Me.btnCommitImport = New System.Windows.Forms.Button()
            Me.lblImportStatus = New System.Windows.Forms.Label()
            Me.lblAcctTitle = New System.Windows.Forms.Label()
            Me.dgvAccounts = New System.Windows.Forms.DataGridView()
            Me.lblAcctName = New System.Windows.Forms.Label()
            Me.txtAcctName = New System.Windows.Forms.TextBox()
            Me.lblAcctType = New System.Windows.Forms.Label()
            Me.cmbAcctType = New System.Windows.Forms.ComboBox()
            Me.lblAcctInst = New System.Windows.Forms.Label()
            Me.txtAcctInst = New System.Windows.Forms.TextBox()
            Me.lblAcctOpening = New System.Windows.Forms.Label()
            Me.txtAcctOpening = New System.Windows.Forms.TextBox()
            Me.lblAcctOpeningDate = New System.Windows.Forms.Label()
            Me.txtAcctOpeningDate = New System.Windows.Forms.TextBox()
            Me.chkAcctClosed = New System.Windows.Forms.CheckBox()
            Me.lblAcctNote = New System.Windows.Forms.Label()
            Me.txtAcctNote = New System.Windows.Forms.TextBox()
            Me.btnAddAccount = New System.Windows.Forms.Button()
            Me.btnUpdateAccount = New System.Windows.Forms.Button()
            Me.btnDeleteAccount = New System.Windows.Forms.Button()
            Me.lblCatTitle = New System.Windows.Forms.Label()
            Me.dgvCategories = New System.Windows.Forms.DataGridView()
            Me.lblCatName = New System.Windows.Forms.Label()
            Me.txtCatName = New System.Windows.Forms.TextBox()
            Me.lblCatParent = New System.Windows.Forms.Label()
            Me.cmbCatParent = New System.Windows.Forms.ComboBox()
            Me.lblCatKind = New System.Windows.Forms.Label()
            Me.cmbCatKind = New System.Windows.Forms.ComboBox()
            Me.chkCatHidden = New System.Windows.Forms.CheckBox()
            Me.btnAddCategory = New System.Windows.Forms.Button()
            Me.btnUpdateCategory = New System.Windows.Forms.Button()
            Me.btnDeleteCategory = New System.Windows.Forms.Button()
            Me.lblRecTitle = New System.Windows.Forms.Label()
            Me.lblRecAccount = New System.Windows.Forms.Label()
            Me.cmbRecAccount = New System.Windows.Forms.ComboBox()
            Me.lblRecDate = New System.Windows.Forms.Label()
            Me.txtRecDate = New System.Windows.Forms.TextBox()
            Me.lblRecStatement = New System.Windows.Forms.Label()
            Me.txtRecStatement = New System.Windows.Forms.TextBox()
            Me.btnRecCheck = New System.Windows.Forms.Button()
            Me.btnRecMark = New System.Windows.Forms.Button()
            Me.lblRecResult = New System.Windows.Forms.Label()
            Me.lblAboutTitle = New System.Windows.Forms.Label()
            Me.lblAboutTagline = New System.Windows.Forms.Label()
            Me.lblAboutBody = New System.Windows.Forms.Label()
            Me.lblAboutAuthors = New System.Windows.Forms.Label()
            Me.lblAboutSupport = New System.Windows.Forms.Label()
            Me.lblAboutFree = New System.Windows.Forms.Label()
            Me.txtAboutTerms = New System.Windows.Forms.TextBox()
            Me.mnuMain.SuspendLayout()
            Me.tabMain.SuspendLayout()
            Me.tabHome.SuspendLayout()
            Me.tabRegister.SuspendLayout()
            Me.tabScheduled.SuspendLayout()
            Me.tabBudgets.SuspendLayout()
            Me.tabReports.SuspendLayout()
            Me.tabImport.SuspendLayout()
            Me.tabManage.SuspendLayout()
            Me.tabAbout.SuspendLayout()
            Me.SuspendLayout()

            ' mnuMain
            Me.mnuMain.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuFile, Me.mnuTools, Me.mnuHelp})
            Me.mnuMain.Location = New System.Drawing.Point(0, 0)
            Me.mnuMain.Name = "mnuMain"
            Me.mnuMain.Size = New System.Drawing.Size(1100, 24)
            Me.mnuFile.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuOpenDb, Me.mnuNewDb, Me.mnuBackup, Me.mnuSep1, Me.mnuExit})
            Me.mnuFile.Text = "&File"
            Me.mnuOpenDb.Text = "&Open database..."
            Me.mnuNewDb.Text = "&New database..."
            Me.mnuBackup.Text = "&Back up now"
            Me.mnuExit.Text = "E&xit"
            Me.mnuTools.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuReconcile, Me.mnuManage})
            Me.mnuTools.Text = "&Tools"
            Me.mnuReconcile.Text = "&Reconcile..."
            Me.mnuManage.Text = "Accounts && &Categories"
            Me.mnuHelp.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuAbout})
            Me.mnuHelp.Text = "&Help"
            Me.mnuAbout.Text = "&About MoneyDesk"
            Me.staMain.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblStatus})
            Me.staMain.Location = New System.Drawing.Point(0, 696)
            Me.staMain.Name = "staMain"
            Me.staMain.Size = New System.Drawing.Size(1100, 22)
            Me.lblStatus.Text = "Ready"

            ' tabMain
            Me.tabMain.Location = New System.Drawing.Point(4, 28)
            Me.tabMain.Name = "tabMain"
            Me.tabMain.Size = New System.Drawing.Size(1092, 664)
            Me.tabMain.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
            ' tabHome
            Me.tabMain.Controls.Add(Me.tabHome)
            Me.tabHome.Location = New System.Drawing.Point(4, 22)
            Me.tabHome.Name = "tabHome"
            Me.tabHome.Size = New System.Drawing.Size(1084, 638)
            Me.tabHome.Text = "Home"
            ' tabRegister
            Me.tabMain.Controls.Add(Me.tabRegister)
            Me.tabRegister.Location = New System.Drawing.Point(4, 22)
            Me.tabRegister.Name = "tabRegister"
            Me.tabRegister.Size = New System.Drawing.Size(1084, 638)
            Me.tabRegister.Text = "Register"
            ' tabScheduled
            Me.tabMain.Controls.Add(Me.tabScheduled)
            Me.tabScheduled.Location = New System.Drawing.Point(4, 22)
            Me.tabScheduled.Name = "tabScheduled"
            Me.tabScheduled.Size = New System.Drawing.Size(1084, 638)
            Me.tabScheduled.Text = "Scheduled"
            ' tabBudgets
            Me.tabMain.Controls.Add(Me.tabBudgets)
            Me.tabBudgets.Location = New System.Drawing.Point(4, 22)
            Me.tabBudgets.Name = "tabBudgets"
            Me.tabBudgets.Size = New System.Drawing.Size(1084, 638)
            Me.tabBudgets.Text = "Budgets"
            ' tabReports
            Me.tabMain.Controls.Add(Me.tabReports)
            Me.tabReports.Location = New System.Drawing.Point(4, 22)
            Me.tabReports.Name = "tabReports"
            Me.tabReports.Size = New System.Drawing.Size(1084, 638)
            Me.tabReports.Text = "Reports"
            ' tabImport
            Me.tabMain.Controls.Add(Me.tabImport)
            Me.tabImport.Location = New System.Drawing.Point(4, 22)
            Me.tabImport.Name = "tabImport"
            Me.tabImport.Size = New System.Drawing.Size(1084, 638)
            Me.tabImport.Text = "Import"
            ' tabManage
            Me.tabMain.Controls.Add(Me.tabManage)
            Me.tabManage.Location = New System.Drawing.Point(4, 22)
            Me.tabManage.Name = "tabManage"
            Me.tabManage.Size = New System.Drawing.Size(1084, 638)
            Me.tabManage.Text = "Accounts && Categories"
            ' tabAbout
            Me.tabMain.Controls.Add(Me.tabAbout)
            Me.tabAbout.Location = New System.Drawing.Point(4, 22)
            Me.tabAbout.Name = "tabAbout"
            Me.tabAbout.Size = New System.Drawing.Size(1084, 638)
            Me.tabAbout.Text = "About"
            ' lblHomeTitle
            Me.tabHome.Controls.Add(Me.lblHomeTitle)
            Me.lblHomeTitle.Location = New System.Drawing.Point(12, 10)
            Me.lblHomeTitle.Name = "lblHomeTitle"
            Me.lblHomeTitle.Size = New System.Drawing.Size(240, 20)
            Me.lblHomeTitle.Text = "Accounts and balances"
            Me.lblHomeTitle.AutoSize = False
            ' dgvHome
            Me.tabHome.Controls.Add(Me.dgvHome)
            Me.dgvHome.Location = New System.Drawing.Point(12, 34)
            Me.dgvHome.Name = "dgvHome"
            Me.dgvHome.Size = New System.Drawing.Size(620, 250)
            Me.dgvHome.AllowUserToAddRows = False
            Me.dgvHome.AllowUserToDeleteRows = False
            Me.dgvHome.ReadOnly = True
            Me.dgvHome.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
            Me.dgvHome.MultiSelect = False
            Me.dgvHome.RowHeadersVisible = False
            Me.dgvHome.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
            ' lblNetWorth
            Me.tabHome.Controls.Add(Me.lblNetWorth)
            Me.lblNetWorth.Location = New System.Drawing.Point(12, 292)
            Me.lblNetWorth.Name = "lblNetWorth"
            Me.lblNetWorth.Size = New System.Drawing.Size(110, 20)
            Me.lblNetWorth.Text = "Net worth:"
            Me.lblNetWorth.AutoSize = False
            ' lblNetWorthValue
            Me.tabHome.Controls.Add(Me.lblNetWorthValue)
            Me.lblNetWorthValue.Location = New System.Drawing.Point(120, 292)
            Me.lblNetWorthValue.Name = "lblNetWorthValue"
            Me.lblNetWorthValue.Size = New System.Drawing.Size(220, 20)
            Me.lblNetWorthValue.Text = "0.00"
            Me.lblNetWorthValue.AutoSize = False
            ' lblForecast
            Me.tabHome.Controls.Add(Me.lblForecast)
            Me.lblForecast.Location = New System.Drawing.Point(12, 318)
            Me.lblForecast.Name = "lblForecast"
            Me.lblForecast.Size = New System.Drawing.Size(240, 20)
            Me.lblForecast.Text = "Forecast (30 days, all accounts):"
            Me.lblForecast.AutoSize = False
            ' lblForecastValue
            Me.tabHome.Controls.Add(Me.lblForecastValue)
            Me.lblForecastValue.Location = New System.Drawing.Point(256, 318)
            Me.lblForecastValue.Name = "lblForecastValue"
            Me.lblForecastValue.Size = New System.Drawing.Size(180, 20)
            Me.lblForecastValue.Text = "0.00"
            Me.lblForecastValue.AutoSize = False
            ' btnRefreshHome
            Me.tabHome.Controls.Add(Me.btnRefreshHome)
            Me.btnRefreshHome.Location = New System.Drawing.Point(12, 348)
            Me.btnRefreshHome.Name = "btnRefreshHome"
            Me.btnRefreshHome.Size = New System.Drawing.Size(110, 28)
            Me.btnRefreshHome.Text = "Refresh"
            ' lblDueTitle
            Me.tabHome.Controls.Add(Me.lblDueTitle)
            Me.lblDueTitle.Location = New System.Drawing.Point(660, 10)
            Me.lblDueTitle.Name = "lblDueTitle"
            Me.lblDueTitle.Size = New System.Drawing.Size(340, 20)
            Me.lblDueTitle.Text = "Due in next 7 days (overdue flagged)"
            Me.lblDueTitle.AutoSize = False
            ' dgvDue
            Me.tabHome.Controls.Add(Me.dgvDue)
            Me.dgvDue.Location = New System.Drawing.Point(660, 34)
            Me.dgvDue.Name = "dgvDue"
            Me.dgvDue.Size = New System.Drawing.Size(408, 250)
            Me.dgvDue.AllowUserToAddRows = False
            Me.dgvDue.AllowUserToDeleteRows = False
            Me.dgvDue.ReadOnly = True
            Me.dgvDue.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
            Me.dgvDue.MultiSelect = False
            Me.dgvDue.RowHeadersVisible = False
            Me.dgvDue.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
            ' btnEnterDue
            Me.tabHome.Controls.Add(Me.btnEnterDue)
            Me.btnEnterDue.Location = New System.Drawing.Point(660, 292)
            Me.btnEnterDue.Name = "btnEnterDue"
            Me.btnEnterDue.Size = New System.Drawing.Size(140, 28)
            Me.btnEnterDue.Text = "Enter selected"
            ' btnSkipDue
            Me.tabHome.Controls.Add(Me.btnSkipDue)
            Me.btnSkipDue.Location = New System.Drawing.Point(808, 292)
            Me.btnSkipDue.Name = "btnSkipDue"
            Me.btnSkipDue.Size = New System.Drawing.Size(140, 28)
            Me.btnSkipDue.Text = "Skip selected"
            ' lblHomeHint
            Me.tabHome.Controls.Add(Me.lblHomeHint)
            Me.lblHomeHint.Location = New System.Drawing.Point(12, 392)
            Me.lblHomeHint.Name = "lblHomeHint"
            Me.lblHomeHint.Size = New System.Drawing.Size(1050, 44)
            Me.lblHomeHint.Text = "Tip: File > Open database to open the demo (moneydesk-demo.db) or your own file. The same .db file opens in the Linux (Gambas) version."
            Me.lblHomeHint.AutoSize = False
            ' lblRegAccount
            Me.tabRegister.Controls.Add(Me.lblRegAccount)
            Me.lblRegAccount.Location = New System.Drawing.Point(12, 12)
            Me.lblRegAccount.Name = "lblRegAccount"
            Me.lblRegAccount.Size = New System.Drawing.Size(70, 20)
            Me.lblRegAccount.Text = "Account:"
            Me.lblRegAccount.AutoSize = False
            ' cmbRegAccount
            Me.tabRegister.Controls.Add(Me.cmbRegAccount)
            Me.cmbRegAccount.Location = New System.Drawing.Point(84, 10)
            Me.cmbRegAccount.Name = "cmbRegAccount"
            Me.cmbRegAccount.Size = New System.Drawing.Size(240, 23)
            Me.cmbRegAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            ' lblRegBalance
            Me.tabRegister.Controls.Add(Me.lblRegBalance)
            Me.lblRegBalance.Location = New System.Drawing.Point(336, 12)
            Me.lblRegBalance.Name = "lblRegBalance"
            Me.lblRegBalance.Size = New System.Drawing.Size(260, 20)
            Me.lblRegBalance.Text = "Balance: 0.00"
            Me.lblRegBalance.AutoSize = False
            ' lblSearch
            Me.tabRegister.Controls.Add(Me.lblSearch)
            Me.lblSearch.Location = New System.Drawing.Point(620, 12)
            Me.lblSearch.Name = "lblSearch"
            Me.lblSearch.Size = New System.Drawing.Size(56, 20)
            Me.lblSearch.Text = "Search:"
            Me.lblSearch.AutoSize = False
            ' txtSearch
            Me.tabRegister.Controls.Add(Me.txtSearch)
            Me.txtSearch.Location = New System.Drawing.Point(678, 10)
            Me.txtSearch.Name = "txtSearch"
            Me.txtSearch.Size = New System.Drawing.Size(240, 23)
            ' btnSearch
            Me.tabRegister.Controls.Add(Me.btnSearch)
            Me.btnSearch.Location = New System.Drawing.Point(926, 8)
            Me.btnSearch.Name = "btnSearch"
            Me.btnSearch.Size = New System.Drawing.Size(80, 28)
            Me.btnSearch.Text = "Filter"
            ' btnClearSearch
            Me.tabRegister.Controls.Add(Me.btnClearSearch)
            Me.btnClearSearch.Location = New System.Drawing.Point(1010, 8)
            Me.btnClearSearch.Name = "btnClearSearch"
            Me.btnClearSearch.Size = New System.Drawing.Size(70, 28)
            Me.btnClearSearch.Text = "Clear"
            ' dgvRegister
            Me.tabRegister.Controls.Add(Me.dgvRegister)
            Me.dgvRegister.Location = New System.Drawing.Point(12, 44)
            Me.dgvRegister.Name = "dgvRegister"
            Me.dgvRegister.Size = New System.Drawing.Size(1060, 300)
            Me.dgvRegister.AllowUserToAddRows = False
            Me.dgvRegister.AllowUserToDeleteRows = False
            Me.dgvRegister.ReadOnly = True
            Me.dgvRegister.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
            Me.dgvRegister.MultiSelect = False
            Me.dgvRegister.RowHeadersVisible = False
            Me.dgvRegister.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
            ' lblDate
            Me.tabRegister.Controls.Add(Me.lblDate)
            Me.lblDate.Location = New System.Drawing.Point(12, 356)
            Me.lblDate.Name = "lblDate"
            Me.lblDate.Size = New System.Drawing.Size(130, 20)
            Me.lblDate.Text = "Date (YYYY-MM-DD)"
            Me.lblDate.AutoSize = False
            ' txtDate
            Me.tabRegister.Controls.Add(Me.txtDate)
            Me.txtDate.Location = New System.Drawing.Point(12, 376)
            Me.txtDate.Name = "txtDate"
            Me.txtDate.Size = New System.Drawing.Size(120, 23)
            ' lblPayee
            Me.tabRegister.Controls.Add(Me.lblPayee)
            Me.lblPayee.Location = New System.Drawing.Point(142, 356)
            Me.lblPayee.Name = "lblPayee"
            Me.lblPayee.Size = New System.Drawing.Size(160, 20)
            Me.lblPayee.Text = "Payee"
            Me.lblPayee.AutoSize = False
            ' txtPayee
            Me.tabRegister.Controls.Add(Me.txtPayee)
            Me.txtPayee.Location = New System.Drawing.Point(142, 376)
            Me.txtPayee.Name = "txtPayee"
            Me.txtPayee.Size = New System.Drawing.Size(220, 23)
            ' lblCategory
            Me.tabRegister.Controls.Add(Me.lblCategory)
            Me.lblCategory.Location = New System.Drawing.Point(372, 356)
            Me.lblCategory.Name = "lblCategory"
            Me.lblCategory.Size = New System.Drawing.Size(200, 20)
            Me.lblCategory.Text = "Category"
            Me.lblCategory.AutoSize = False
            ' cmbCategory
            Me.tabRegister.Controls.Add(Me.cmbCategory)
            Me.cmbCategory.Location = New System.Drawing.Point(372, 376)
            Me.cmbCategory.Name = "cmbCategory"
            Me.cmbCategory.Size = New System.Drawing.Size(230, 23)
            Me.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            ' lblAmount
            Me.tabRegister.Controls.Add(Me.lblAmount)
            Me.lblAmount.Location = New System.Drawing.Point(612, 356)
            Me.lblAmount.Name = "lblAmount"
            Me.lblAmount.Size = New System.Drawing.Size(150, 20)
            Me.lblAmount.Text = "Amount (- out, + in)"
            Me.lblAmount.AutoSize = False
            ' txtAmount
            Me.tabRegister.Controls.Add(Me.txtAmount)
            Me.txtAmount.Location = New System.Drawing.Point(612, 376)
            Me.txtAmount.Name = "txtAmount"
            Me.txtAmount.Size = New System.Drawing.Size(120, 23)
            ' lblCheck
            Me.tabRegister.Controls.Add(Me.lblCheck)
            Me.lblCheck.Location = New System.Drawing.Point(742, 356)
            Me.lblCheck.Name = "lblCheck"
            Me.lblCheck.Size = New System.Drawing.Size(70, 20)
            Me.lblCheck.Text = "Check #"
            Me.lblCheck.AutoSize = False
            ' txtCheck
            Me.tabRegister.Controls.Add(Me.txtCheck)
            Me.txtCheck.Location = New System.Drawing.Point(742, 376)
            Me.txtCheck.Name = "txtCheck"
            Me.txtCheck.Size = New System.Drawing.Size(80, 23)
            ' lblStatusEntry
            Me.tabRegister.Controls.Add(Me.lblStatusEntry)
            Me.lblStatusEntry.Location = New System.Drawing.Point(832, 356)
            Me.lblStatusEntry.Name = "lblStatusEntry"
            Me.lblStatusEntry.Size = New System.Drawing.Size(90, 20)
            Me.lblStatusEntry.Text = "Status"
            Me.lblStatusEntry.AutoSize = False
            ' cmbStatus
            Me.tabRegister.Controls.Add(Me.cmbStatus)
            Me.cmbStatus.Location = New System.Drawing.Point(832, 376)
            Me.cmbStatus.Name = "cmbStatus"
            Me.cmbStatus.Size = New System.Drawing.Size(110, 23)
            Me.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            ' lblMemo
            Me.tabRegister.Controls.Add(Me.lblMemo)
            Me.lblMemo.Location = New System.Drawing.Point(952, 356)
            Me.lblMemo.Name = "lblMemo"
            Me.lblMemo.Size = New System.Drawing.Size(120, 20)
            Me.lblMemo.Text = "Memo"
            Me.lblMemo.AutoSize = False
            ' txtMemo
            Me.tabRegister.Controls.Add(Me.txtMemo)
            Me.txtMemo.Location = New System.Drawing.Point(952, 376)
            Me.txtMemo.Name = "txtMemo"
            Me.txtMemo.Size = New System.Drawing.Size(120, 23)
            ' chkTransfer
            Me.tabRegister.Controls.Add(Me.chkTransfer)
            Me.chkTransfer.Location = New System.Drawing.Point(12, 424)
            Me.chkTransfer.Name = "chkTransfer"
            Me.chkTransfer.Size = New System.Drawing.Size(190, 22)
            Me.chkTransfer.Text = "Transfer to account:"
            ' cmbTransferAccount
            Me.tabRegister.Controls.Add(Me.cmbTransferAccount)
            Me.cmbTransferAccount.Location = New System.Drawing.Point(206, 424)
            Me.cmbTransferAccount.Name = "cmbTransferAccount"
            Me.cmbTransferAccount.Size = New System.Drawing.Size(220, 23)
            Me.cmbTransferAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            ' btnAddTx
            Me.tabRegister.Controls.Add(Me.btnAddTx)
            Me.btnAddTx.Location = New System.Drawing.Point(446, 422)
            Me.btnAddTx.Name = "btnAddTx"
            Me.btnAddTx.Size = New System.Drawing.Size(90, 28)
            Me.btnAddTx.Text = "Add"
            ' btnUpdateTx
            Me.tabRegister.Controls.Add(Me.btnUpdateTx)
            Me.btnUpdateTx.Location = New System.Drawing.Point(544, 422)
            Me.btnUpdateTx.Name = "btnUpdateTx"
            Me.btnUpdateTx.Size = New System.Drawing.Size(120, 28)
            Me.btnUpdateTx.Text = "Save changes"
            ' btnDeleteTx
            Me.tabRegister.Controls.Add(Me.btnDeleteTx)
            Me.btnDeleteTx.Location = New System.Drawing.Point(672, 422)
            Me.btnDeleteTx.Name = "btnDeleteTx"
            Me.btnDeleteTx.Size = New System.Drawing.Size(90, 28)
            Me.btnDeleteTx.Text = "Delete"
            ' btnClearEntry
            Me.tabRegister.Controls.Add(Me.btnClearEntry)
            Me.btnClearEntry.Location = New System.Drawing.Point(770, 422)
            Me.btnClearEntry.Name = "btnClearEntry"
            Me.btnClearEntry.Size = New System.Drawing.Size(110, 28)
            Me.btnClearEntry.Text = "New / clear"
            ' btnToggleCleared
            Me.tabRegister.Controls.Add(Me.btnToggleCleared)
            Me.btnToggleCleared.Location = New System.Drawing.Point(888, 422)
            Me.btnToggleCleared.Name = "btnToggleCleared"
            Me.btnToggleCleared.Size = New System.Drawing.Size(140, 28)
            Me.btnToggleCleared.Text = "Toggle cleared"
            ' lblSplits
            Me.tabRegister.Controls.Add(Me.lblSplits)
            Me.lblSplits.Location = New System.Drawing.Point(12, 464)
            Me.lblSplits.Name = "lblSplits"
            Me.lblSplits.Size = New System.Drawing.Size(620, 20)
            Me.lblSplits.Text = "Splits (optional; must add up to the amount - category above is then ignored)"
            Me.lblSplits.AutoSize = False
            ' lblSplitSum
            Me.tabRegister.Controls.Add(Me.lblSplitSum)
            Me.lblSplitSum.Location = New System.Drawing.Point(700, 464)
            Me.lblSplitSum.Name = "lblSplitSum"
            Me.lblSplitSum.Size = New System.Drawing.Size(220, 20)
            Me.lblSplitSum.Text = "Split total: 0.00"
            Me.lblSplitSum.AutoSize = False
            ' btnAddSplitRow
            Me.tabRegister.Controls.Add(Me.btnAddSplitRow)
            Me.btnAddSplitRow.Location = New System.Drawing.Point(932, 460)
            Me.btnAddSplitRow.Name = "btnAddSplitRow"
            Me.btnAddSplitRow.Size = New System.Drawing.Size(130, 28)
            Me.btnAddSplitRow.Text = "Add split row"
            ' dgvSplits
            Me.tabRegister.Controls.Add(Me.dgvSplits)
            Me.dgvSplits.Location = New System.Drawing.Point(12, 488)
            Me.dgvSplits.Name = "dgvSplits"
            Me.dgvSplits.Size = New System.Drawing.Size(1060, 110)
            Me.dgvSplits.AllowUserToAddRows = False
            Me.dgvSplits.AllowUserToDeleteRows = False
            Me.dgvSplits.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
            Me.dgvSplits.MultiSelect = False
            Me.dgvSplits.RowHeadersVisible = False
            Me.dgvSplits.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
            ' dgvSched
            Me.tabScheduled.Controls.Add(Me.dgvSched)
            Me.dgvSched.Location = New System.Drawing.Point(12, 12)
            Me.dgvSched.Name = "dgvSched"
            Me.dgvSched.Size = New System.Drawing.Size(1060, 280)
            Me.dgvSched.AllowUserToAddRows = False
            Me.dgvSched.AllowUserToDeleteRows = False
            Me.dgvSched.ReadOnly = True
            Me.dgvSched.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
            Me.dgvSched.MultiSelect = False
            Me.dgvSched.RowHeadersVisible = False
            Me.dgvSched.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
            ' lblSchedName
            Me.tabScheduled.Controls.Add(Me.lblSchedName)
            Me.lblSchedName.Location = New System.Drawing.Point(12, 306)
            Me.lblSchedName.Name = "lblSchedName"
            Me.lblSchedName.Size = New System.Drawing.Size(160, 20)
            Me.lblSchedName.Text = "Name"
            Me.lblSchedName.AutoSize = False
            ' txtSchedName
            Me.tabScheduled.Controls.Add(Me.txtSchedName)
            Me.txtSchedName.Location = New System.Drawing.Point(12, 326)
            Me.txtSchedName.Name = "txtSchedName"
            Me.txtSchedName.Size = New System.Drawing.Size(180, 23)
            ' lblSchedAccount
            Me.tabScheduled.Controls.Add(Me.lblSchedAccount)
            Me.lblSchedAccount.Location = New System.Drawing.Point(202, 306)
            Me.lblSchedAccount.Name = "lblSchedAccount"
            Me.lblSchedAccount.Size = New System.Drawing.Size(180, 20)
            Me.lblSchedAccount.Text = "Account"
            Me.lblSchedAccount.AutoSize = False
            ' cmbSchedAccount
            Me.tabScheduled.Controls.Add(Me.cmbSchedAccount)
            Me.cmbSchedAccount.Location = New System.Drawing.Point(202, 326)
            Me.cmbSchedAccount.Name = "cmbSchedAccount"
            Me.cmbSchedAccount.Size = New System.Drawing.Size(200, 23)
            Me.cmbSchedAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            ' lblSchedPayee
            Me.tabScheduled.Controls.Add(Me.lblSchedPayee)
            Me.lblSchedPayee.Location = New System.Drawing.Point(412, 306)
            Me.lblSchedPayee.Name = "lblSchedPayee"
            Me.lblSchedPayee.Size = New System.Drawing.Size(180, 20)
            Me.lblSchedPayee.Text = "Payee"
            Me.lblSchedPayee.AutoSize = False
            ' txtSchedPayee
            Me.tabScheduled.Controls.Add(Me.txtSchedPayee)
            Me.txtSchedPayee.Location = New System.Drawing.Point(412, 326)
            Me.txtSchedPayee.Name = "txtSchedPayee"
            Me.txtSchedPayee.Size = New System.Drawing.Size(200, 23)
            ' lblSchedCategory
            Me.tabScheduled.Controls.Add(Me.lblSchedCategory)
            Me.lblSchedCategory.Location = New System.Drawing.Point(622, 306)
            Me.lblSchedCategory.Name = "lblSchedCategory"
            Me.lblSchedCategory.Size = New System.Drawing.Size(200, 20)
            Me.lblSchedCategory.Text = "Category"
            Me.lblSchedCategory.AutoSize = False
            ' cmbSchedCategory
            Me.tabScheduled.Controls.Add(Me.cmbSchedCategory)
            Me.cmbSchedCategory.Location = New System.Drawing.Point(622, 326)
            Me.cmbSchedCategory.Name = "cmbSchedCategory"
            Me.cmbSchedCategory.Size = New System.Drawing.Size(220, 23)
            Me.cmbSchedCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            ' lblSchedAmount
            Me.tabScheduled.Controls.Add(Me.lblSchedAmount)
            Me.lblSchedAmount.Location = New System.Drawing.Point(852, 306)
            Me.lblSchedAmount.Name = "lblSchedAmount"
            Me.lblSchedAmount.Size = New System.Drawing.Size(110, 20)
            Me.lblSchedAmount.Text = "Amount"
            Me.lblSchedAmount.AutoSize = False
            ' txtSchedAmount
            Me.tabScheduled.Controls.Add(Me.txtSchedAmount)
            Me.txtSchedAmount.Location = New System.Drawing.Point(852, 326)
            Me.txtSchedAmount.Name = "txtSchedAmount"
            Me.txtSchedAmount.Size = New System.Drawing.Size(110, 23)
            ' lblSchedFreq
            Me.tabScheduled.Controls.Add(Me.lblSchedFreq)
            Me.lblSchedFreq.Location = New System.Drawing.Point(12, 374)
            Me.lblSchedFreq.Name = "lblSchedFreq"
            Me.lblSchedFreq.Size = New System.Drawing.Size(130, 20)
            Me.lblSchedFreq.Text = "Frequency"
            Me.lblSchedFreq.AutoSize = False
            ' cmbSchedFreq
            Me.tabScheduled.Controls.Add(Me.cmbSchedFreq)
            Me.cmbSchedFreq.Location = New System.Drawing.Point(12, 394)
            Me.cmbSchedFreq.Name = "cmbSchedFreq"
            Me.cmbSchedFreq.Size = New System.Drawing.Size(140, 23)
            Me.cmbSchedFreq.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            ' lblSchedNext
            Me.tabScheduled.Controls.Add(Me.lblSchedNext)
            Me.lblSchedNext.Location = New System.Drawing.Point(162, 374)
            Me.lblSchedNext.Name = "lblSchedNext"
            Me.lblSchedNext.Size = New System.Drawing.Size(120, 20)
            Me.lblSchedNext.Text = "Next date"
            Me.lblSchedNext.AutoSize = False
            ' txtSchedNext
            Me.tabScheduled.Controls.Add(Me.txtSchedNext)
            Me.txtSchedNext.Location = New System.Drawing.Point(162, 394)
            Me.txtSchedNext.Name = "txtSchedNext"
            Me.txtSchedNext.Size = New System.Drawing.Size(120, 23)
            ' lblSchedEnd
            Me.tabScheduled.Controls.Add(Me.lblSchedEnd)
            Me.lblSchedEnd.Location = New System.Drawing.Point(292, 374)
            Me.lblSchedEnd.Name = "lblSchedEnd"
            Me.lblSchedEnd.Size = New System.Drawing.Size(150, 20)
            Me.lblSchedEnd.Text = "End date (optional)"
            Me.lblSchedEnd.AutoSize = False
            ' txtSchedEnd
            Me.tabScheduled.Controls.Add(Me.txtSchedEnd)
            Me.txtSchedEnd.Location = New System.Drawing.Point(292, 394)
            Me.txtSchedEnd.Name = "txtSchedEnd"
            Me.txtSchedEnd.Size = New System.Drawing.Size(120, 23)
            ' lblSchedMemo
            Me.tabScheduled.Controls.Add(Me.lblSchedMemo)
            Me.lblSchedMemo.Location = New System.Drawing.Point(422, 374)
            Me.lblSchedMemo.Name = "lblSchedMemo"
            Me.lblSchedMemo.Size = New System.Drawing.Size(200, 20)
            Me.lblSchedMemo.Text = "Memo"
            Me.lblSchedMemo.AutoSize = False
            ' txtSchedMemo
            Me.tabScheduled.Controls.Add(Me.txtSchedMemo)
            Me.txtSchedMemo.Location = New System.Drawing.Point(422, 394)
            Me.txtSchedMemo.Name = "txtSchedMemo"
            Me.txtSchedMemo.Size = New System.Drawing.Size(220, 23)
            ' chkSchedActive
            Me.tabScheduled.Controls.Add(Me.chkSchedActive)
            Me.chkSchedActive.Location = New System.Drawing.Point(652, 396)
            Me.chkSchedActive.Name = "chkSchedActive"
            Me.chkSchedActive.Size = New System.Drawing.Size(90, 22)
            Me.chkSchedActive.Text = "Active"
            ' btnAddSched
            Me.tabScheduled.Controls.Add(Me.btnAddSched)
            Me.btnAddSched.Location = New System.Drawing.Point(752, 390)
            Me.btnAddSched.Name = "btnAddSched"
            Me.btnAddSched.Size = New System.Drawing.Size(90, 28)
            Me.btnAddSched.Text = "Add"
            ' btnUpdateSched
            Me.tabScheduled.Controls.Add(Me.btnUpdateSched)
            Me.btnUpdateSched.Location = New System.Drawing.Point(850, 390)
            Me.btnUpdateSched.Name = "btnUpdateSched"
            Me.btnUpdateSched.Size = New System.Drawing.Size(120, 28)
            Me.btnUpdateSched.Text = "Save changes"
            ' btnDeleteSched
            Me.tabScheduled.Controls.Add(Me.btnDeleteSched)
            Me.btnDeleteSched.Location = New System.Drawing.Point(978, 390)
            Me.btnDeleteSched.Name = "btnDeleteSched"
            Me.btnDeleteSched.Size = New System.Drawing.Size(90, 28)
            Me.btnDeleteSched.Text = "Delete"
            ' btnEnterSched
            Me.tabScheduled.Controls.Add(Me.btnEnterSched)
            Me.btnEnterSched.Location = New System.Drawing.Point(12, 440)
            Me.btnEnterSched.Name = "btnEnterSched"
            Me.btnEnterSched.Size = New System.Drawing.Size(190, 28)
            Me.btnEnterSched.Text = "Enter (post + advance)"
            ' btnSkipSched
            Me.tabScheduled.Controls.Add(Me.btnSkipSched)
            Me.btnSkipSched.Location = New System.Drawing.Point(212, 440)
            Me.btnSkipSched.Name = "btnSkipSched"
            Me.btnSkipSched.Size = New System.Drawing.Size(190, 28)
            Me.btnSkipSched.Text = "Skip (advance only)"
            ' lblSchedHint
            Me.tabScheduled.Controls.Add(Me.lblSchedHint)
            Me.lblSchedHint.Location = New System.Drawing.Point(12, 480)
            Me.lblSchedHint.Name = "lblSchedHint"
            Me.lblSchedHint.Size = New System.Drawing.Size(1050, 40)
            Me.lblSchedHint.Text = "Enter posts a transaction dated the next date and moves to the following occurrence. Monthly bills clamp to month end (Jan 31 -> Feb 28)."
            Me.lblSchedHint.AutoSize = False
            ' lblBudgetMonth
            Me.tabBudgets.Controls.Add(Me.lblBudgetMonth)
            Me.lblBudgetMonth.Location = New System.Drawing.Point(12, 12)
            Me.lblBudgetMonth.Name = "lblBudgetMonth"
            Me.lblBudgetMonth.Size = New System.Drawing.Size(130, 20)
            Me.lblBudgetMonth.Text = "Month (YYYY-MM):"
            Me.lblBudgetMonth.AutoSize = False
            ' txtBudgetMonth
            Me.tabBudgets.Controls.Add(Me.txtBudgetMonth)
            Me.txtBudgetMonth.Location = New System.Drawing.Point(146, 10)
            Me.txtBudgetMonth.Name = "txtBudgetMonth"
            Me.txtBudgetMonth.Size = New System.Drawing.Size(100, 23)
            ' btnRefreshBudgets
            Me.tabBudgets.Controls.Add(Me.btnRefreshBudgets)
            Me.btnRefreshBudgets.Location = New System.Drawing.Point(256, 8)
            Me.btnRefreshBudgets.Name = "btnRefreshBudgets"
            Me.btnRefreshBudgets.Size = New System.Drawing.Size(90, 28)
            Me.btnRefreshBudgets.Text = "Show"
            ' dgvBudgets
            Me.tabBudgets.Controls.Add(Me.dgvBudgets)
            Me.dgvBudgets.Location = New System.Drawing.Point(12, 46)
            Me.dgvBudgets.Name = "dgvBudgets"
            Me.dgvBudgets.Size = New System.Drawing.Size(1060, 360)
            Me.dgvBudgets.AllowUserToAddRows = False
            Me.dgvBudgets.AllowUserToDeleteRows = False
            Me.dgvBudgets.ReadOnly = True
            Me.dgvBudgets.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
            Me.dgvBudgets.MultiSelect = False
            Me.dgvBudgets.RowHeadersVisible = False
            Me.dgvBudgets.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
            ' lblBudgetCategory
            Me.tabBudgets.Controls.Add(Me.lblBudgetCategory)
            Me.lblBudgetCategory.Location = New System.Drawing.Point(12, 420)
            Me.lblBudgetCategory.Name = "lblBudgetCategory"
            Me.lblBudgetCategory.Size = New System.Drawing.Size(220, 20)
            Me.lblBudgetCategory.Text = "Category"
            Me.lblBudgetCategory.AutoSize = False
            ' cmbBudgetCategory
            Me.tabBudgets.Controls.Add(Me.cmbBudgetCategory)
            Me.cmbBudgetCategory.Location = New System.Drawing.Point(12, 440)
            Me.cmbBudgetCategory.Name = "cmbBudgetCategory"
            Me.cmbBudgetCategory.Size = New System.Drawing.Size(260, 23)
            Me.cmbBudgetCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            ' lblBudgetAmount
            Me.tabBudgets.Controls.Add(Me.lblBudgetAmount)
            Me.lblBudgetAmount.Location = New System.Drawing.Point(282, 420)
            Me.lblBudgetAmount.Name = "lblBudgetAmount"
            Me.lblBudgetAmount.Size = New System.Drawing.Size(130, 20)
            Me.lblBudgetAmount.Text = "Planned amount"
            Me.lblBudgetAmount.AutoSize = False
            ' txtBudgetAmount
            Me.tabBudgets.Controls.Add(Me.txtBudgetAmount)
            Me.txtBudgetAmount.Location = New System.Drawing.Point(282, 440)
            Me.txtBudgetAmount.Name = "txtBudgetAmount"
            Me.txtBudgetAmount.Size = New System.Drawing.Size(120, 23)
            ' chkBudgetOverride
            Me.tabBudgets.Controls.Add(Me.chkBudgetOverride)
            Me.chkBudgetOverride.Location = New System.Drawing.Point(412, 442)
            Me.chkBudgetOverride.Name = "chkBudgetOverride"
            Me.chkBudgetOverride.Size = New System.Drawing.Size(300, 22)
            Me.chkBudgetOverride.Text = "Only for the month shown (override)"
            ' btnSetBudget
            Me.tabBudgets.Controls.Add(Me.btnSetBudget)
            Me.btnSetBudget.Location = New System.Drawing.Point(722, 436)
            Me.btnSetBudget.Name = "btnSetBudget"
            Me.btnSetBudget.Size = New System.Drawing.Size(120, 28)
            Me.btnSetBudget.Text = "Set budget"
            ' btnDeleteBudget
            Me.tabBudgets.Controls.Add(Me.btnDeleteBudget)
            Me.btnDeleteBudget.Location = New System.Drawing.Point(850, 436)
            Me.btnDeleteBudget.Name = "btnDeleteBudget"
            Me.btnDeleteBudget.Size = New System.Drawing.Size(100, 28)
            Me.btnDeleteBudget.Text = "Remove"
            ' lblBudgetHint
            Me.tabBudgets.Controls.Add(Me.lblBudgetHint)
            Me.lblBudgetHint.Location = New System.Drawing.Point(12, 480)
            Me.lblBudgetHint.Name = "lblBudgetHint"
            Me.lblBudgetHint.Size = New System.Drawing.Size(1050, 40)
            Me.lblBudgetHint.Text = "A budget with no month applies every month; a month budget overrides it for that month only. Actuals include splits and exclude transfers."
            Me.lblBudgetHint.AutoSize = False
            ' lblReportType
            Me.tabReports.Controls.Add(Me.lblReportType)
            Me.lblReportType.Location = New System.Drawing.Point(12, 12)
            Me.lblReportType.Name = "lblReportType"
            Me.lblReportType.Size = New System.Drawing.Size(60, 20)
            Me.lblReportType.Text = "Report:"
            Me.lblReportType.AutoSize = False
            ' cmbReportType
            Me.tabReports.Controls.Add(Me.cmbReportType)
            Me.cmbReportType.Location = New System.Drawing.Point(74, 10)
            Me.cmbReportType.Name = "cmbReportType"
            Me.cmbReportType.Size = New System.Drawing.Size(230, 23)
            Me.cmbReportType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            ' lblFrom
            Me.tabReports.Controls.Add(Me.lblFrom)
            Me.lblFrom.Location = New System.Drawing.Point(316, 12)
            Me.lblFrom.Name = "lblFrom"
            Me.lblFrom.Size = New System.Drawing.Size(46, 20)
            Me.lblFrom.Text = "From:"
            Me.lblFrom.AutoSize = False
            ' txtFrom
            Me.tabReports.Controls.Add(Me.txtFrom)
            Me.txtFrom.Location = New System.Drawing.Point(364, 10)
            Me.txtFrom.Name = "txtFrom"
            Me.txtFrom.Size = New System.Drawing.Size(110, 23)
            ' lblTo
            Me.tabReports.Controls.Add(Me.lblTo)
            Me.lblTo.Location = New System.Drawing.Point(486, 12)
            Me.lblTo.Name = "lblTo"
            Me.lblTo.Size = New System.Drawing.Size(30, 20)
            Me.lblTo.Text = "To:"
            Me.lblTo.AutoSize = False
            ' txtTo
            Me.tabReports.Controls.Add(Me.txtTo)
            Me.txtTo.Location = New System.Drawing.Point(518, 10)
            Me.txtTo.Name = "txtTo"
            Me.txtTo.Size = New System.Drawing.Size(110, 23)
            ' chkRollup
            Me.tabReports.Controls.Add(Me.chkRollup)
            Me.chkRollup.Location = New System.Drawing.Point(640, 12)
            Me.chkRollup.Name = "chkRollup"
            Me.chkRollup.Size = New System.Drawing.Size(220, 22)
            Me.chkRollup.Text = "Roll up to parent category"
            ' btnRunReport
            Me.tabReports.Controls.Add(Me.btnRunReport)
            Me.btnRunReport.Location = New System.Drawing.Point(872, 8)
            Me.btnRunReport.Name = "btnRunReport"
            Me.btnRunReport.Size = New System.Drawing.Size(90, 28)
            Me.btnRunReport.Text = "Run"
            ' txtReport
            Me.tabReports.Controls.Add(Me.txtReport)
            Me.txtReport.Location = New System.Drawing.Point(12, 46)
            Me.txtReport.Name = "txtReport"
            Me.txtReport.Size = New System.Drawing.Size(640, 420)
            Me.txtReport.Multiline = True
            Me.txtReport.ReadOnly = True
            Me.txtReport.ScrollBars = System.Windows.Forms.ScrollBars.Both
            Me.txtReport.Font = New System.Drawing.Font("Consolas", 9.0!)
            Me.txtReport.WordWrap = False
            ' pnlChart
            Me.tabReports.Controls.Add(Me.pnlChart)
            Me.pnlChart.Location = New System.Drawing.Point(664, 46)
            Me.pnlChart.Name = "pnlChart"
            Me.pnlChart.Size = New System.Drawing.Size(408, 420)
            Me.pnlChart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.pnlChart.BackColor = System.Drawing.Color.White
            ' btnPrintReport
            Me.tabReports.Controls.Add(Me.btnPrintReport)
            Me.btnPrintReport.Location = New System.Drawing.Point(12, 478)
            Me.btnPrintReport.Name = "btnPrintReport"
            Me.btnPrintReport.Size = New System.Drawing.Size(110, 28)
            Me.btnPrintReport.Text = "Print..."
            ' btnExportCsv
            Me.tabReports.Controls.Add(Me.btnExportCsv)
            Me.btnExportCsv.Location = New System.Drawing.Point(132, 478)
            Me.btnExportCsv.Name = "btnExportCsv"
            Me.btnExportCsv.Size = New System.Drawing.Size(140, 28)
            Me.btnExportCsv.Text = "Export CSV..."
            ' lblReportHint
            Me.tabReports.Controls.Add(Me.lblReportHint)
            Me.lblReportHint.Location = New System.Drawing.Point(290, 482)
            Me.lblReportHint.Name = "lblReportHint"
            Me.lblReportHint.Size = New System.Drawing.Size(780, 40)
            Me.lblReportHint.Text = "Transfers are excluded from category, payee and income/expense reports. Chart shows the same rows as bars."
            Me.lblReportHint.AutoSize = False
            ' lblImportAccount
            Me.tabImport.Controls.Add(Me.lblImportAccount)
            Me.lblImportAccount.Location = New System.Drawing.Point(12, 12)
            Me.lblImportAccount.Name = "lblImportAccount"
            Me.lblImportAccount.Size = New System.Drawing.Size(100, 20)
            Me.lblImportAccount.Text = "Into account:"
            Me.lblImportAccount.AutoSize = False
            ' cmbImportAccount
            Me.tabImport.Controls.Add(Me.cmbImportAccount)
            Me.cmbImportAccount.Location = New System.Drawing.Point(116, 10)
            Me.cmbImportAccount.Name = "cmbImportAccount"
            Me.cmbImportAccount.Size = New System.Drawing.Size(230, 23)
            Me.cmbImportAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            ' lblImportFile
            Me.tabImport.Controls.Add(Me.lblImportFile)
            Me.lblImportFile.Location = New System.Drawing.Point(356, 12)
            Me.lblImportFile.Name = "lblImportFile"
            Me.lblImportFile.Size = New System.Drawing.Size(180, 20)
            Me.lblImportFile.Text = "File (CSV, QIF, OFX/QFX):"
            Me.lblImportFile.AutoSize = False
            ' txtImportFile
            Me.tabImport.Controls.Add(Me.txtImportFile)
            Me.txtImportFile.Location = New System.Drawing.Point(356, 32)
            Me.txtImportFile.Name = "txtImportFile"
            Me.txtImportFile.Size = New System.Drawing.Size(470, 23)
            ' btnBrowseImport
            Me.tabImport.Controls.Add(Me.btnBrowseImport)
            Me.btnBrowseImport.Location = New System.Drawing.Point(836, 30)
            Me.btnBrowseImport.Name = "btnBrowseImport"
            Me.btnBrowseImport.Size = New System.Drawing.Size(110, 28)
            Me.btnBrowseImport.Text = "Browse..."
            ' btnLoadImport
            Me.tabImport.Controls.Add(Me.btnLoadImport)
            Me.btnLoadImport.Location = New System.Drawing.Point(956, 30)
            Me.btnLoadImport.Name = "btnLoadImport"
            Me.btnLoadImport.Size = New System.Drawing.Size(90, 28)
            Me.btnLoadImport.Text = "Load"
            ' lblMapDate
            Me.tabImport.Controls.Add(Me.lblMapDate)
            Me.lblMapDate.Location = New System.Drawing.Point(12, 70)
            Me.lblMapDate.Name = "lblMapDate"
            Me.lblMapDate.Size = New System.Drawing.Size(140, 20)
            Me.lblMapDate.Text = "Date column"
            Me.lblMapDate.AutoSize = False
            ' cmbMapDate
            Me.tabImport.Controls.Add(Me.cmbMapDate)
            Me.cmbMapDate.Location = New System.Drawing.Point(12, 90)
            Me.cmbMapDate.Name = "cmbMapDate"
            Me.cmbMapDate.Size = New System.Drawing.Size(140, 23)
            Me.cmbMapDate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            ' lblMapPayee
            Me.tabImport.Controls.Add(Me.lblMapPayee)
            Me.lblMapPayee.Location = New System.Drawing.Point(164, 70)
            Me.lblMapPayee.Name = "lblMapPayee"
            Me.lblMapPayee.Size = New System.Drawing.Size(140, 20)
            Me.lblMapPayee.Text = "Payee column"
            Me.lblMapPayee.AutoSize = False
            ' cmbMapPayee
            Me.tabImport.Controls.Add(Me.cmbMapPayee)
            Me.cmbMapPayee.Location = New System.Drawing.Point(164, 90)
            Me.cmbMapPayee.Name = "cmbMapPayee"
            Me.cmbMapPayee.Size = New System.Drawing.Size(140, 23)
            Me.cmbMapPayee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            ' lblMapAmount
            Me.tabImport.Controls.Add(Me.lblMapAmount)
            Me.lblMapAmount.Location = New System.Drawing.Point(316, 70)
            Me.lblMapAmount.Name = "lblMapAmount"
            Me.lblMapAmount.Size = New System.Drawing.Size(140, 20)
            Me.lblMapAmount.Text = "Amount column"
            Me.lblMapAmount.AutoSize = False
            ' cmbMapAmount
            Me.tabImport.Controls.Add(Me.cmbMapAmount)
            Me.cmbMapAmount.Location = New System.Drawing.Point(316, 90)
            Me.cmbMapAmount.Name = "cmbMapAmount"
            Me.cmbMapAmount.Size = New System.Drawing.Size(140, 23)
            Me.cmbMapAmount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            ' lblMapDebit
            Me.tabImport.Controls.Add(Me.lblMapDebit)
            Me.lblMapDebit.Location = New System.Drawing.Point(468, 70)
            Me.lblMapDebit.Name = "lblMapDebit"
            Me.lblMapDebit.Size = New System.Drawing.Size(140, 20)
            Me.lblMapDebit.Text = "Debit column"
            Me.lblMapDebit.AutoSize = False
            ' cmbMapDebit
            Me.tabImport.Controls.Add(Me.cmbMapDebit)
            Me.cmbMapDebit.Location = New System.Drawing.Point(468, 90)
            Me.cmbMapDebit.Name = "cmbMapDebit"
            Me.cmbMapDebit.Size = New System.Drawing.Size(140, 23)
            Me.cmbMapDebit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            ' lblMapCredit
            Me.tabImport.Controls.Add(Me.lblMapCredit)
            Me.lblMapCredit.Location = New System.Drawing.Point(620, 70)
            Me.lblMapCredit.Name = "lblMapCredit"
            Me.lblMapCredit.Size = New System.Drawing.Size(140, 20)
            Me.lblMapCredit.Text = "Credit column"
            Me.lblMapCredit.AutoSize = False
            ' cmbMapCredit
            Me.tabImport.Controls.Add(Me.cmbMapCredit)
            Me.cmbMapCredit.Location = New System.Drawing.Point(620, 90)
            Me.cmbMapCredit.Name = "cmbMapCredit"
            Me.cmbMapCredit.Size = New System.Drawing.Size(140, 23)
            Me.cmbMapCredit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            ' lblMapMemo
            Me.tabImport.Controls.Add(Me.lblMapMemo)
            Me.lblMapMemo.Location = New System.Drawing.Point(772, 70)
            Me.lblMapMemo.Name = "lblMapMemo"
            Me.lblMapMemo.Size = New System.Drawing.Size(140, 20)
            Me.lblMapMemo.Text = "Memo column"
            Me.lblMapMemo.AutoSize = False
            ' cmbMapMemo
            Me.tabImport.Controls.Add(Me.cmbMapMemo)
            Me.cmbMapMemo.Location = New System.Drawing.Point(772, 90)
            Me.cmbMapMemo.Name = "cmbMapMemo"
            Me.cmbMapMemo.Size = New System.Drawing.Size(140, 23)
            Me.cmbMapMemo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            ' lblMapCheck
            Me.tabImport.Controls.Add(Me.lblMapCheck)
            Me.lblMapCheck.Location = New System.Drawing.Point(924, 70)
            Me.lblMapCheck.Name = "lblMapCheck"
            Me.lblMapCheck.Size = New System.Drawing.Size(140, 20)
            Me.lblMapCheck.Text = "Check column"
            Me.lblMapCheck.AutoSize = False
            ' cmbMapCheck
            Me.tabImport.Controls.Add(Me.cmbMapCheck)
            Me.cmbMapCheck.Location = New System.Drawing.Point(924, 90)
            Me.cmbMapCheck.Name = "cmbMapCheck"
            Me.cmbMapCheck.Size = New System.Drawing.Size(140, 23)
            Me.cmbMapCheck.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            ' lblImportHint
            Me.tabImport.Controls.Add(Me.lblImportHint)
            Me.lblImportHint.Location = New System.Drawing.Point(12, 120)
            Me.lblImportHint.Name = "lblImportHint"
            Me.lblImportHint.Size = New System.Drawing.Size(1050, 20)
            Me.lblImportHint.Text = "CSV mapping is guessed from the header row - adjust, then Load again. QIF/OFX need no mapping. Duplicates are unchecked."
            Me.lblImportHint.AutoSize = False
            ' dgvImport
            Me.tabImport.Controls.Add(Me.dgvImport)
            Me.dgvImport.Location = New System.Drawing.Point(12, 146)
            Me.dgvImport.Name = "dgvImport"
            Me.dgvImport.Size = New System.Drawing.Size(1060, 330)
            Me.dgvImport.AllowUserToAddRows = False
            Me.dgvImport.AllowUserToDeleteRows = False
            Me.dgvImport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
            Me.dgvImport.MultiSelect = False
            Me.dgvImport.RowHeadersVisible = False
            Me.dgvImport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
            ' btnCommitImport
            Me.tabImport.Controls.Add(Me.btnCommitImport)
            Me.btnCommitImport.Location = New System.Drawing.Point(12, 488)
            Me.btnCommitImport.Name = "btnCommitImport"
            Me.btnCommitImport.Size = New System.Drawing.Size(190, 28)
            Me.btnCommitImport.Text = "Import checked rows"
            ' lblImportStatus
            Me.tabImport.Controls.Add(Me.lblImportStatus)
            Me.lblImportStatus.Location = New System.Drawing.Point(216, 492)
            Me.lblImportStatus.Name = "lblImportStatus"
            Me.lblImportStatus.Size = New System.Drawing.Size(820, 20)
            Me.lblImportStatus.AutoSize = False
            ' lblAcctTitle
            Me.tabManage.Controls.Add(Me.lblAcctTitle)
            Me.lblAcctTitle.Location = New System.Drawing.Point(12, 8)
            Me.lblAcctTitle.Name = "lblAcctTitle"
            Me.lblAcctTitle.Size = New System.Drawing.Size(200, 20)
            Me.lblAcctTitle.Text = "Accounts"
            Me.lblAcctTitle.AutoSize = False
            ' dgvAccounts
            Me.tabManage.Controls.Add(Me.dgvAccounts)
            Me.dgvAccounts.Location = New System.Drawing.Point(12, 30)
            Me.dgvAccounts.Name = "dgvAccounts"
            Me.dgvAccounts.Size = New System.Drawing.Size(520, 190)
            Me.dgvAccounts.AllowUserToAddRows = False
            Me.dgvAccounts.AllowUserToDeleteRows = False
            Me.dgvAccounts.ReadOnly = True
            Me.dgvAccounts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
            Me.dgvAccounts.MultiSelect = False
            Me.dgvAccounts.RowHeadersVisible = False
            Me.dgvAccounts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
            ' lblAcctName
            Me.tabManage.Controls.Add(Me.lblAcctName)
            Me.lblAcctName.Location = New System.Drawing.Point(12, 228)
            Me.lblAcctName.Name = "lblAcctName"
            Me.lblAcctName.Size = New System.Drawing.Size(170, 20)
            Me.lblAcctName.Text = "Name"
            Me.lblAcctName.AutoSize = False
            ' txtAcctName
            Me.tabManage.Controls.Add(Me.txtAcctName)
            Me.txtAcctName.Location = New System.Drawing.Point(12, 248)
            Me.txtAcctName.Name = "txtAcctName"
            Me.txtAcctName.Size = New System.Drawing.Size(190, 23)
            ' lblAcctType
            Me.tabManage.Controls.Add(Me.lblAcctType)
            Me.lblAcctType.Location = New System.Drawing.Point(212, 228)
            Me.lblAcctType.Name = "lblAcctType"
            Me.lblAcctType.Size = New System.Drawing.Size(140, 20)
            Me.lblAcctType.Text = "Type"
            Me.lblAcctType.AutoSize = False
            ' cmbAcctType
            Me.tabManage.Controls.Add(Me.cmbAcctType)
            Me.cmbAcctType.Location = New System.Drawing.Point(212, 248)
            Me.cmbAcctType.Name = "cmbAcctType"
            Me.cmbAcctType.Size = New System.Drawing.Size(150, 23)
            Me.cmbAcctType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            ' lblAcctInst
            Me.tabManage.Controls.Add(Me.lblAcctInst)
            Me.lblAcctInst.Location = New System.Drawing.Point(372, 228)
            Me.lblAcctInst.Name = "lblAcctInst"
            Me.lblAcctInst.Size = New System.Drawing.Size(160, 20)
            Me.lblAcctInst.Text = "Institution"
            Me.lblAcctInst.AutoSize = False
            ' txtAcctInst
            Me.tabManage.Controls.Add(Me.txtAcctInst)
            Me.txtAcctInst.Location = New System.Drawing.Point(372, 248)
            Me.txtAcctInst.Name = "txtAcctInst"
            Me.txtAcctInst.Size = New System.Drawing.Size(160, 23)
            ' lblAcctOpening
            Me.tabManage.Controls.Add(Me.lblAcctOpening)
            Me.lblAcctOpening.Location = New System.Drawing.Point(12, 296)
            Me.lblAcctOpening.Name = "lblAcctOpening"
            Me.lblAcctOpening.Size = New System.Drawing.Size(130, 20)
            Me.lblAcctOpening.Text = "Opening balance"
            Me.lblAcctOpening.AutoSize = False
            ' txtAcctOpening
            Me.tabManage.Controls.Add(Me.txtAcctOpening)
            Me.txtAcctOpening.Location = New System.Drawing.Point(12, 316)
            Me.txtAcctOpening.Name = "txtAcctOpening"
            Me.txtAcctOpening.Size = New System.Drawing.Size(120, 23)
            ' lblAcctOpeningDate
            Me.tabManage.Controls.Add(Me.lblAcctOpeningDate)
            Me.lblAcctOpeningDate.Location = New System.Drawing.Point(142, 296)
            Me.lblAcctOpeningDate.Name = "lblAcctOpeningDate"
            Me.lblAcctOpeningDate.Size = New System.Drawing.Size(120, 20)
            Me.lblAcctOpeningDate.Text = "Opening date"
            Me.lblAcctOpeningDate.AutoSize = False
            ' txtAcctOpeningDate
            Me.tabManage.Controls.Add(Me.txtAcctOpeningDate)
            Me.txtAcctOpeningDate.Location = New System.Drawing.Point(142, 316)
            Me.txtAcctOpeningDate.Name = "txtAcctOpeningDate"
            Me.txtAcctOpeningDate.Size = New System.Drawing.Size(120, 23)
            ' chkAcctClosed
            Me.tabManage.Controls.Add(Me.chkAcctClosed)
            Me.chkAcctClosed.Location = New System.Drawing.Point(272, 318)
            Me.chkAcctClosed.Name = "chkAcctClosed"
            Me.chkAcctClosed.Size = New System.Drawing.Size(90, 22)
            Me.chkAcctClosed.Text = "Closed"
            ' lblAcctNote
            Me.tabManage.Controls.Add(Me.lblAcctNote)
            Me.lblAcctNote.Location = New System.Drawing.Point(372, 296)
            Me.lblAcctNote.Name = "lblAcctNote"
            Me.lblAcctNote.Size = New System.Drawing.Size(160, 20)
            Me.lblAcctNote.Text = "Note"
            Me.lblAcctNote.AutoSize = False
            ' txtAcctNote
            Me.tabManage.Controls.Add(Me.txtAcctNote)
            Me.txtAcctNote.Location = New System.Drawing.Point(372, 316)
            Me.txtAcctNote.Name = "txtAcctNote"
            Me.txtAcctNote.Size = New System.Drawing.Size(160, 23)
            ' btnAddAccount
            Me.tabManage.Controls.Add(Me.btnAddAccount)
            Me.btnAddAccount.Location = New System.Drawing.Point(12, 364)
            Me.btnAddAccount.Name = "btnAddAccount"
            Me.btnAddAccount.Size = New System.Drawing.Size(120, 28)
            Me.btnAddAccount.Text = "Add account"
            ' btnUpdateAccount
            Me.tabManage.Controls.Add(Me.btnUpdateAccount)
            Me.btnUpdateAccount.Location = New System.Drawing.Point(142, 364)
            Me.btnUpdateAccount.Name = "btnUpdateAccount"
            Me.btnUpdateAccount.Size = New System.Drawing.Size(120, 28)
            Me.btnUpdateAccount.Text = "Save changes"
            ' btnDeleteAccount
            Me.tabManage.Controls.Add(Me.btnDeleteAccount)
            Me.btnDeleteAccount.Location = New System.Drawing.Point(272, 364)
            Me.btnDeleteAccount.Name = "btnDeleteAccount"
            Me.btnDeleteAccount.Size = New System.Drawing.Size(90, 28)
            Me.btnDeleteAccount.Text = "Delete"
            ' lblCatTitle
            Me.tabManage.Controls.Add(Me.lblCatTitle)
            Me.lblCatTitle.Location = New System.Drawing.Point(560, 8)
            Me.lblCatTitle.Name = "lblCatTitle"
            Me.lblCatTitle.Size = New System.Drawing.Size(200, 20)
            Me.lblCatTitle.Text = "Categories"
            Me.lblCatTitle.AutoSize = False
            ' dgvCategories
            Me.tabManage.Controls.Add(Me.dgvCategories)
            Me.dgvCategories.Location = New System.Drawing.Point(560, 30)
            Me.dgvCategories.Name = "dgvCategories"
            Me.dgvCategories.Size = New System.Drawing.Size(512, 190)
            Me.dgvCategories.AllowUserToAddRows = False
            Me.dgvCategories.AllowUserToDeleteRows = False
            Me.dgvCategories.ReadOnly = True
            Me.dgvCategories.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
            Me.dgvCategories.MultiSelect = False
            Me.dgvCategories.RowHeadersVisible = False
            Me.dgvCategories.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
            ' lblCatName
            Me.tabManage.Controls.Add(Me.lblCatName)
            Me.lblCatName.Location = New System.Drawing.Point(560, 228)
            Me.lblCatName.Name = "lblCatName"
            Me.lblCatName.Size = New System.Drawing.Size(170, 20)
            Me.lblCatName.Text = "Name"
            Me.lblCatName.AutoSize = False
            ' txtCatName
            Me.tabManage.Controls.Add(Me.txtCatName)
            Me.txtCatName.Location = New System.Drawing.Point(560, 248)
            Me.txtCatName.Name = "txtCatName"
            Me.txtCatName.Size = New System.Drawing.Size(190, 23)
            ' lblCatParent
            Me.tabManage.Controls.Add(Me.lblCatParent)
            Me.lblCatParent.Location = New System.Drawing.Point(760, 228)
            Me.lblCatParent.Name = "lblCatParent"
            Me.lblCatParent.Size = New System.Drawing.Size(180, 20)
            Me.lblCatParent.Text = "Parent (optional)"
            Me.lblCatParent.AutoSize = False
            ' cmbCatParent
            Me.tabManage.Controls.Add(Me.cmbCatParent)
            Me.cmbCatParent.Location = New System.Drawing.Point(760, 248)
            Me.cmbCatParent.Name = "cmbCatParent"
            Me.cmbCatParent.Size = New System.Drawing.Size(200, 23)
            Me.cmbCatParent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            ' lblCatKind
            Me.tabManage.Controls.Add(Me.lblCatKind)
            Me.lblCatKind.Location = New System.Drawing.Point(970, 228)
            Me.lblCatKind.Name = "lblCatKind"
            Me.lblCatKind.Size = New System.Drawing.Size(100, 20)
            Me.lblCatKind.Text = "Kind"
            Me.lblCatKind.AutoSize = False
            ' cmbCatKind
            Me.tabManage.Controls.Add(Me.cmbCatKind)
            Me.cmbCatKind.Location = New System.Drawing.Point(970, 248)
            Me.cmbCatKind.Name = "cmbCatKind"
            Me.cmbCatKind.Size = New System.Drawing.Size(102, 23)
            Me.cmbCatKind.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            ' chkCatHidden
            Me.tabManage.Controls.Add(Me.chkCatHidden)
            Me.chkCatHidden.Location = New System.Drawing.Point(560, 318)
            Me.chkCatHidden.Name = "chkCatHidden"
            Me.chkCatHidden.Size = New System.Drawing.Size(110, 22)
            Me.chkCatHidden.Text = "Hidden"
            ' btnAddCategory
            Me.tabManage.Controls.Add(Me.btnAddCategory)
            Me.btnAddCategory.Location = New System.Drawing.Point(680, 312)
            Me.btnAddCategory.Name = "btnAddCategory"
            Me.btnAddCategory.Size = New System.Drawing.Size(130, 28)
            Me.btnAddCategory.Text = "Add category"
            ' btnUpdateCategory
            Me.tabManage.Controls.Add(Me.btnUpdateCategory)
            Me.btnUpdateCategory.Location = New System.Drawing.Point(820, 312)
            Me.btnUpdateCategory.Name = "btnUpdateCategory"
            Me.btnUpdateCategory.Size = New System.Drawing.Size(130, 28)
            Me.btnUpdateCategory.Text = "Save changes"
            ' btnDeleteCategory
            Me.tabManage.Controls.Add(Me.btnDeleteCategory)
            Me.btnDeleteCategory.Location = New System.Drawing.Point(960, 312)
            Me.btnDeleteCategory.Name = "btnDeleteCategory"
            Me.btnDeleteCategory.Size = New System.Drawing.Size(90, 28)
            Me.btnDeleteCategory.Text = "Delete"
            ' lblRecTitle
            Me.tabManage.Controls.Add(Me.lblRecTitle)
            Me.lblRecTitle.Location = New System.Drawing.Point(12, 420)
            Me.lblRecTitle.Name = "lblRecTitle"
            Me.lblRecTitle.Size = New System.Drawing.Size(300, 20)
            Me.lblRecTitle.Text = "Reconcile an account"
            Me.lblRecTitle.AutoSize = False
            ' lblRecAccount
            Me.tabManage.Controls.Add(Me.lblRecAccount)
            Me.lblRecAccount.Location = New System.Drawing.Point(12, 448)
            Me.lblRecAccount.Name = "lblRecAccount"
            Me.lblRecAccount.Size = New System.Drawing.Size(200, 20)
            Me.lblRecAccount.Text = "Account"
            Me.lblRecAccount.AutoSize = False
            ' cmbRecAccount
            Me.tabManage.Controls.Add(Me.cmbRecAccount)
            Me.cmbRecAccount.Location = New System.Drawing.Point(12, 468)
            Me.cmbRecAccount.Name = "cmbRecAccount"
            Me.cmbRecAccount.Size = New System.Drawing.Size(220, 23)
            Me.cmbRecAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            ' lblRecDate
            Me.tabManage.Controls.Add(Me.lblRecDate)
            Me.lblRecDate.Location = New System.Drawing.Point(242, 448)
            Me.lblRecDate.Name = "lblRecDate"
            Me.lblRecDate.Size = New System.Drawing.Size(130, 20)
            Me.lblRecDate.Text = "Statement date"
            Me.lblRecDate.AutoSize = False
            ' txtRecDate
            Me.tabManage.Controls.Add(Me.txtRecDate)
            Me.txtRecDate.Location = New System.Drawing.Point(242, 468)
            Me.txtRecDate.Name = "txtRecDate"
            Me.txtRecDate.Size = New System.Drawing.Size(120, 23)
            ' lblRecStatement
            Me.tabManage.Controls.Add(Me.lblRecStatement)
            Me.lblRecStatement.Location = New System.Drawing.Point(372, 448)
            Me.lblRecStatement.Name = "lblRecStatement"
            Me.lblRecStatement.Size = New System.Drawing.Size(150, 20)
            Me.lblRecStatement.Text = "Statement balance"
            Me.lblRecStatement.AutoSize = False
            ' txtRecStatement
            Me.tabManage.Controls.Add(Me.txtRecStatement)
            Me.txtRecStatement.Location = New System.Drawing.Point(372, 468)
            Me.txtRecStatement.Name = "txtRecStatement"
            Me.txtRecStatement.Size = New System.Drawing.Size(140, 23)
            ' btnRecCheck
            Me.tabManage.Controls.Add(Me.btnRecCheck)
            Me.btnRecCheck.Location = New System.Drawing.Point(522, 464)
            Me.btnRecCheck.Name = "btnRecCheck"
            Me.btnRecCheck.Size = New System.Drawing.Size(150, 28)
            Me.btnRecCheck.Text = "Check difference"
            ' btnRecMark
            Me.tabManage.Controls.Add(Me.btnRecMark)
            Me.btnRecMark.Location = New System.Drawing.Point(682, 464)
            Me.btnRecMark.Name = "btnRecMark"
            Me.btnRecMark.Size = New System.Drawing.Size(150, 28)
            Me.btnRecMark.Text = "Mark reconciled"
            ' lblRecResult
            Me.tabManage.Controls.Add(Me.lblRecResult)
            Me.lblRecResult.Location = New System.Drawing.Point(12, 504)
            Me.lblRecResult.Name = "lblRecResult"
            Me.lblRecResult.Size = New System.Drawing.Size(1050, 40)
            Me.lblRecResult.AutoSize = False
            ' lblAboutTitle
            Me.tabAbout.Controls.Add(Me.lblAboutTitle)
            Me.lblAboutTitle.Location = New System.Drawing.Point(12, 16)
            Me.lblAboutTitle.Name = "lblAboutTitle"
            Me.lblAboutTitle.Size = New System.Drawing.Size(700, 30)
            Me.lblAboutTitle.Text = "MoneyDesk 1.0.1"
            Me.lblAboutTitle.AutoSize = False
            ' lblAboutTagline
            Me.tabAbout.Controls.Add(Me.lblAboutTagline)
            Me.lblAboutTagline.Location = New System.Drawing.Point(12, 54)
            Me.lblAboutTagline.Name = "lblAboutTagline"
            Me.lblAboutTagline.Size = New System.Drawing.Size(900, 24)
            Me.lblAboutTagline.Text = "Your money on your desktop, not in the cloud."
            Me.lblAboutTagline.AutoSize = False
            ' lblAboutBody
            Me.tabAbout.Controls.Add(Me.lblAboutBody)
            Me.lblAboutBody.Location = New System.Drawing.Point(12, 92)
            Me.lblAboutBody.Name = "lblAboutBody"
            Me.lblAboutBody.Size = New System.Drawing.Size(980, 150)
            Me.lblAboutBody.Text = "Offline personal finance: accounts, a register with splits and transfers, scheduled bills, budgets, reports, reconcile, and CSV / QIF / OFX import. No cloud, no subscription - your data lives in one SQLite file on your machine, and the same file opens in the Linux (Gambas) version."
            Me.lblAboutBody.AutoSize = False
            ' lblAboutAuthors
            Me.tabAbout.Controls.Add(Me.lblAboutAuthors)
            Me.lblAboutAuthors.Location = New System.Drawing.Point(12, 256)
            Me.lblAboutAuthors.Name = "lblAboutAuthors"
            Me.lblAboutAuthors.Size = New System.Drawing.Size(900, 24)
            Me.lblAboutAuthors.Text = "By Brett Bensley and Mark Bensley."
            Me.lblAboutAuthors.AutoSize = False
            ' lblAboutSupport
            Me.tabAbout.Controls.Add(Me.lblAboutSupport)
            Me.lblAboutSupport.Location = New System.Drawing.Point(12, 290)
            Me.lblAboutSupport.Name = "lblAboutSupport"
            Me.lblAboutSupport.Size = New System.Drawing.Size(1000, 48)
            Me.lblAboutSupport.Text = "Support the efforts by contributions to Venmo @Brett-Bensley-2, or PayPal https://www.paypal.me/BrettBensley or bdbensley@gmail.com."
            Me.lblAboutSupport.AutoSize = False
            ' lblAboutFree
            Me.tabAbout.Controls.Add(Me.lblAboutFree)
            Me.tabAbout.Controls.Add(Me.txtAboutTerms)
            Me.lblAboutFree.Location = New System.Drawing.Point(12, 348)
            Me.lblAboutFree.Name = "lblAboutFree"
            Me.lblAboutFree.Size = New System.Drawing.Size(900, 24)
            Me.lblAboutFree.Text = "Shared free of charge; you may copy and share it freely. Dual-licensed under MIT and Apache-2.0."
            Me.lblAboutFree.AutoSize = False
            '
            ' txtAboutTerms
            '
            Me.txtAboutTerms.Location = New System.Drawing.Point(12, 385)
            Me.txtAboutTerms.Multiline = True
            Me.txtAboutTerms.Name = "txtAboutTerms"
            Me.txtAboutTerms.ReadOnly = True
            Me.txtAboutTerms.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
            Me.txtAboutTerms.Size = New System.Drawing.Size(1000, 235)
            Me.txtAboutTerms.TabIndex = 6

            ' FMain
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.ClientSize = New System.Drawing.Size(1100, 720)
            Me.Controls.Add(Me.tabMain)
            Me.Controls.Add(Me.staMain)
            Me.Controls.Add(Me.mnuMain)
            Me.MainMenuStrip = Me.mnuMain
            Me.MinimumSize = New System.Drawing.Size(900, 600)
            Me.Name = "FMain"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "MoneyDesk"

            Me.tabHome.ResumeLayout(False)
            Me.tabRegister.ResumeLayout(False)
            Me.tabScheduled.ResumeLayout(False)
            Me.tabBudgets.ResumeLayout(False)
            Me.tabReports.ResumeLayout(False)
            Me.tabImport.ResumeLayout(False)
            Me.tabManage.ResumeLayout(False)
            Me.tabAbout.ResumeLayout(False)
            Me.tabMain.ResumeLayout(False)
            Me.mnuMain.ResumeLayout(False)
            Me.mnuMain.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()
        End Sub

        Friend WithEvents mnuMain As System.Windows.Forms.MenuStrip
        Friend WithEvents mnuFile As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents mnuOpenDb As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents mnuNewDb As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents mnuBackup As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents mnuSep1 As System.Windows.Forms.ToolStripSeparator
        Friend WithEvents mnuExit As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents mnuTools As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents mnuReconcile As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents mnuManage As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents mnuHelp As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents mnuAbout As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents staMain As System.Windows.Forms.StatusStrip
        Friend WithEvents lblStatus As System.Windows.Forms.ToolStripStatusLabel
        Friend WithEvents tabMain As System.Windows.Forms.TabControl
        Friend WithEvents tabHome As System.Windows.Forms.TabPage
        Friend WithEvents tabRegister As System.Windows.Forms.TabPage
        Friend WithEvents tabScheduled As System.Windows.Forms.TabPage
        Friend WithEvents tabBudgets As System.Windows.Forms.TabPage
        Friend WithEvents tabReports As System.Windows.Forms.TabPage
        Friend WithEvents tabImport As System.Windows.Forms.TabPage
        Friend WithEvents tabManage As System.Windows.Forms.TabPage
        Friend WithEvents tabAbout As System.Windows.Forms.TabPage
        Friend WithEvents lblHomeTitle As System.Windows.Forms.Label
        Friend WithEvents dgvHome As System.Windows.Forms.DataGridView
        Friend WithEvents lblNetWorth As System.Windows.Forms.Label
        Friend WithEvents lblNetWorthValue As System.Windows.Forms.Label
        Friend WithEvents lblForecast As System.Windows.Forms.Label
        Friend WithEvents lblForecastValue As System.Windows.Forms.Label
        Friend WithEvents btnRefreshHome As System.Windows.Forms.Button
        Friend WithEvents lblDueTitle As System.Windows.Forms.Label
        Friend WithEvents dgvDue As System.Windows.Forms.DataGridView
        Friend WithEvents btnEnterDue As System.Windows.Forms.Button
        Friend WithEvents btnSkipDue As System.Windows.Forms.Button
        Friend WithEvents lblHomeHint As System.Windows.Forms.Label
        Friend WithEvents lblRegAccount As System.Windows.Forms.Label
        Friend WithEvents cmbRegAccount As System.Windows.Forms.ComboBox
        Friend WithEvents lblRegBalance As System.Windows.Forms.Label
        Friend WithEvents lblSearch As System.Windows.Forms.Label
        Friend WithEvents txtSearch As System.Windows.Forms.TextBox
        Friend WithEvents btnSearch As System.Windows.Forms.Button
        Friend WithEvents btnClearSearch As System.Windows.Forms.Button
        Friend WithEvents dgvRegister As System.Windows.Forms.DataGridView
        Friend WithEvents lblDate As System.Windows.Forms.Label
        Friend WithEvents txtDate As System.Windows.Forms.TextBox
        Friend WithEvents lblPayee As System.Windows.Forms.Label
        Friend WithEvents txtPayee As System.Windows.Forms.TextBox
        Friend WithEvents lblCategory As System.Windows.Forms.Label
        Friend WithEvents cmbCategory As System.Windows.Forms.ComboBox
        Friend WithEvents lblAmount As System.Windows.Forms.Label
        Friend WithEvents txtAmount As System.Windows.Forms.TextBox
        Friend WithEvents lblCheck As System.Windows.Forms.Label
        Friend WithEvents txtCheck As System.Windows.Forms.TextBox
        Friend WithEvents lblStatusEntry As System.Windows.Forms.Label
        Friend WithEvents cmbStatus As System.Windows.Forms.ComboBox
        Friend WithEvents lblMemo As System.Windows.Forms.Label
        Friend WithEvents txtMemo As System.Windows.Forms.TextBox
        Friend WithEvents chkTransfer As System.Windows.Forms.CheckBox
        Friend WithEvents cmbTransferAccount As System.Windows.Forms.ComboBox
        Friend WithEvents btnAddTx As System.Windows.Forms.Button
        Friend WithEvents btnUpdateTx As System.Windows.Forms.Button
        Friend WithEvents btnDeleteTx As System.Windows.Forms.Button
        Friend WithEvents btnClearEntry As System.Windows.Forms.Button
        Friend WithEvents btnToggleCleared As System.Windows.Forms.Button
        Friend WithEvents lblSplits As System.Windows.Forms.Label
        Friend WithEvents lblSplitSum As System.Windows.Forms.Label
        Friend WithEvents btnAddSplitRow As System.Windows.Forms.Button
        Friend WithEvents dgvSplits As System.Windows.Forms.DataGridView
        Friend WithEvents dgvSched As System.Windows.Forms.DataGridView
        Friend WithEvents lblSchedName As System.Windows.Forms.Label
        Friend WithEvents txtSchedName As System.Windows.Forms.TextBox
        Friend WithEvents lblSchedAccount As System.Windows.Forms.Label
        Friend WithEvents cmbSchedAccount As System.Windows.Forms.ComboBox
        Friend WithEvents lblSchedPayee As System.Windows.Forms.Label
        Friend WithEvents txtSchedPayee As System.Windows.Forms.TextBox
        Friend WithEvents lblSchedCategory As System.Windows.Forms.Label
        Friend WithEvents cmbSchedCategory As System.Windows.Forms.ComboBox
        Friend WithEvents lblSchedAmount As System.Windows.Forms.Label
        Friend WithEvents txtSchedAmount As System.Windows.Forms.TextBox
        Friend WithEvents lblSchedFreq As System.Windows.Forms.Label
        Friend WithEvents cmbSchedFreq As System.Windows.Forms.ComboBox
        Friend WithEvents lblSchedNext As System.Windows.Forms.Label
        Friend WithEvents txtSchedNext As System.Windows.Forms.TextBox
        Friend WithEvents lblSchedEnd As System.Windows.Forms.Label
        Friend WithEvents txtSchedEnd As System.Windows.Forms.TextBox
        Friend WithEvents lblSchedMemo As System.Windows.Forms.Label
        Friend WithEvents txtSchedMemo As System.Windows.Forms.TextBox
        Friend WithEvents chkSchedActive As System.Windows.Forms.CheckBox
        Friend WithEvents btnAddSched As System.Windows.Forms.Button
        Friend WithEvents btnUpdateSched As System.Windows.Forms.Button
        Friend WithEvents btnDeleteSched As System.Windows.Forms.Button
        Friend WithEvents btnEnterSched As System.Windows.Forms.Button
        Friend WithEvents btnSkipSched As System.Windows.Forms.Button
        Friend WithEvents lblSchedHint As System.Windows.Forms.Label
        Friend WithEvents lblBudgetMonth As System.Windows.Forms.Label
        Friend WithEvents txtBudgetMonth As System.Windows.Forms.TextBox
        Friend WithEvents btnRefreshBudgets As System.Windows.Forms.Button
        Friend WithEvents dgvBudgets As System.Windows.Forms.DataGridView
        Friend WithEvents lblBudgetCategory As System.Windows.Forms.Label
        Friend WithEvents cmbBudgetCategory As System.Windows.Forms.ComboBox
        Friend WithEvents lblBudgetAmount As System.Windows.Forms.Label
        Friend WithEvents txtBudgetAmount As System.Windows.Forms.TextBox
        Friend WithEvents chkBudgetOverride As System.Windows.Forms.CheckBox
        Friend WithEvents btnSetBudget As System.Windows.Forms.Button
        Friend WithEvents btnDeleteBudget As System.Windows.Forms.Button
        Friend WithEvents lblBudgetHint As System.Windows.Forms.Label
        Friend WithEvents lblReportType As System.Windows.Forms.Label
        Friend WithEvents cmbReportType As System.Windows.Forms.ComboBox
        Friend WithEvents lblFrom As System.Windows.Forms.Label
        Friend WithEvents txtFrom As System.Windows.Forms.TextBox
        Friend WithEvents lblTo As System.Windows.Forms.Label
        Friend WithEvents txtTo As System.Windows.Forms.TextBox
        Friend WithEvents chkRollup As System.Windows.Forms.CheckBox
        Friend WithEvents btnRunReport As System.Windows.Forms.Button
        Friend WithEvents txtReport As System.Windows.Forms.TextBox
        Friend WithEvents pnlChart As System.Windows.Forms.Panel
        Friend WithEvents btnPrintReport As System.Windows.Forms.Button
        Friend WithEvents btnExportCsv As System.Windows.Forms.Button
        Friend WithEvents lblReportHint As System.Windows.Forms.Label
        Friend WithEvents lblImportAccount As System.Windows.Forms.Label
        Friend WithEvents cmbImportAccount As System.Windows.Forms.ComboBox
        Friend WithEvents lblImportFile As System.Windows.Forms.Label
        Friend WithEvents txtImportFile As System.Windows.Forms.TextBox
        Friend WithEvents btnBrowseImport As System.Windows.Forms.Button
        Friend WithEvents btnLoadImport As System.Windows.Forms.Button
        Friend WithEvents lblMapDate As System.Windows.Forms.Label
        Friend WithEvents cmbMapDate As System.Windows.Forms.ComboBox
        Friend WithEvents lblMapPayee As System.Windows.Forms.Label
        Friend WithEvents cmbMapPayee As System.Windows.Forms.ComboBox
        Friend WithEvents lblMapAmount As System.Windows.Forms.Label
        Friend WithEvents cmbMapAmount As System.Windows.Forms.ComboBox
        Friend WithEvents lblMapDebit As System.Windows.Forms.Label
        Friend WithEvents cmbMapDebit As System.Windows.Forms.ComboBox
        Friend WithEvents lblMapCredit As System.Windows.Forms.Label
        Friend WithEvents cmbMapCredit As System.Windows.Forms.ComboBox
        Friend WithEvents lblMapMemo As System.Windows.Forms.Label
        Friend WithEvents cmbMapMemo As System.Windows.Forms.ComboBox
        Friend WithEvents lblMapCheck As System.Windows.Forms.Label
        Friend WithEvents cmbMapCheck As System.Windows.Forms.ComboBox
        Friend WithEvents lblImportHint As System.Windows.Forms.Label
        Friend WithEvents dgvImport As System.Windows.Forms.DataGridView
        Friend WithEvents btnCommitImport As System.Windows.Forms.Button
        Friend WithEvents lblImportStatus As System.Windows.Forms.Label
        Friend WithEvents lblAcctTitle As System.Windows.Forms.Label
        Friend WithEvents dgvAccounts As System.Windows.Forms.DataGridView
        Friend WithEvents lblAcctName As System.Windows.Forms.Label
        Friend WithEvents txtAcctName As System.Windows.Forms.TextBox
        Friend WithEvents lblAcctType As System.Windows.Forms.Label
        Friend WithEvents cmbAcctType As System.Windows.Forms.ComboBox
        Friend WithEvents lblAcctInst As System.Windows.Forms.Label
        Friend WithEvents txtAcctInst As System.Windows.Forms.TextBox
        Friend WithEvents lblAcctOpening As System.Windows.Forms.Label
        Friend WithEvents txtAcctOpening As System.Windows.Forms.TextBox
        Friend WithEvents lblAcctOpeningDate As System.Windows.Forms.Label
        Friend WithEvents txtAcctOpeningDate As System.Windows.Forms.TextBox
        Friend WithEvents chkAcctClosed As System.Windows.Forms.CheckBox
        Friend WithEvents lblAcctNote As System.Windows.Forms.Label
        Friend WithEvents txtAcctNote As System.Windows.Forms.TextBox
        Friend WithEvents btnAddAccount As System.Windows.Forms.Button
        Friend WithEvents btnUpdateAccount As System.Windows.Forms.Button
        Friend WithEvents btnDeleteAccount As System.Windows.Forms.Button
        Friend WithEvents lblCatTitle As System.Windows.Forms.Label
        Friend WithEvents dgvCategories As System.Windows.Forms.DataGridView
        Friend WithEvents lblCatName As System.Windows.Forms.Label
        Friend WithEvents txtCatName As System.Windows.Forms.TextBox
        Friend WithEvents lblCatParent As System.Windows.Forms.Label
        Friend WithEvents cmbCatParent As System.Windows.Forms.ComboBox
        Friend WithEvents lblCatKind As System.Windows.Forms.Label
        Friend WithEvents cmbCatKind As System.Windows.Forms.ComboBox
        Friend WithEvents chkCatHidden As System.Windows.Forms.CheckBox
        Friend WithEvents btnAddCategory As System.Windows.Forms.Button
        Friend WithEvents btnUpdateCategory As System.Windows.Forms.Button
        Friend WithEvents btnDeleteCategory As System.Windows.Forms.Button
        Friend WithEvents lblRecTitle As System.Windows.Forms.Label
        Friend WithEvents lblRecAccount As System.Windows.Forms.Label
        Friend WithEvents cmbRecAccount As System.Windows.Forms.ComboBox
        Friend WithEvents lblRecDate As System.Windows.Forms.Label
        Friend WithEvents txtRecDate As System.Windows.Forms.TextBox
        Friend WithEvents lblRecStatement As System.Windows.Forms.Label
        Friend WithEvents txtRecStatement As System.Windows.Forms.TextBox
        Friend WithEvents btnRecCheck As System.Windows.Forms.Button
        Friend WithEvents btnRecMark As System.Windows.Forms.Button
        Friend WithEvents lblRecResult As System.Windows.Forms.Label
        Friend WithEvents lblAboutTitle As System.Windows.Forms.Label
        Friend WithEvents lblAboutTagline As System.Windows.Forms.Label
        Friend WithEvents lblAboutBody As System.Windows.Forms.Label
        Friend WithEvents lblAboutAuthors As System.Windows.Forms.Label
        Friend WithEvents lblAboutSupport As System.Windows.Forms.Label
        Friend WithEvents lblAboutFree As System.Windows.Forms.Label
        Friend WithEvents txtAboutTerms As System.Windows.Forms.TextBox
    End Class

End Namespace
