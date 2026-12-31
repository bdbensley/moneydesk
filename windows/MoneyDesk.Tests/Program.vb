' MoneyDesk — Copyright (c) 2026 Brett Bensley and Mark Bensley.
' Dual-licensed under the MIT License and the Apache License, Version 2.0.
Option Strict On
Option Explicit On

Imports System
Imports System.Collections.Generic
Imports System.Data.Common
Imports System.Globalization
Imports System.IO
Imports Microsoft.Data.Sqlite

Namespace MoneyDesk.Tests

    ' Headless tests for Logic.vb + Db.vb (the exact sources shipped
    ' in the app), run against Microsoft.Data.Sqlite on .NET 8.
    ' Expected values are hand-computed in cents, not copied from
    ' program output. Also generates the demo database:
    '   --seed-demo <path>
    Public Module Program

        Private _pass As Integer = 0
        Private _fail As Integer = 0

        Private Function Factory(path As String) As DbConnection
            Return New SqliteConnection("Data Source=" & path)
        End Function

        Private Sub Check(name As String, cond As Boolean)
            If cond Then
                _pass += 1
                Console.WriteLine("PASS " & name)
            Else
                _fail += 1
                Console.WriteLine("FAIL " & name)
            End If
        End Sub

        Private Sub Eq(name As String, actual As Long, expected As Long)
            Check(name & " (got " & actual & ", want " & expected & ")",
                  actual = expected)
        End Sub

        Private Sub EqStr(name As String, actual As String, expected As String)
            Check(name & " (got '" & actual & "', want '" & expected & "')",
                  actual = expected)
        End Sub

        Private Sub Throws(name As String, work As Action)
            Try
                work()
                Check(name & " (no exception)", False)
            Catch
                Check(name, True)
            End Try
        End Sub

        Private Function CatId(db As Db, display As String) As Long?
            Dim c = db.FindCategoryByDisplay(display)
            If c Is Nothing Then Return Nothing
            Return c.Id
        End Function

        Public Sub Main(args As String())
            If args.Length >= 2 AndAlso args(0) = "--seed-demo" Then
                If File.Exists(args(1)) Then File.Delete(args(1))
                Dim demo As New Db(args(1), AddressOf Factory)
                demo.SeedDemo()
                Console.WriteLine("Demo database written: " & args(1))
                For Each a In demo.ListAccounts()
                    Console.WriteLine("  " & a.Name & " (" & a.Type & ") " &
                                      FormatCents(a.BalanceCents))
                Next
                Console.WriteLine("  Net worth " &
                                  FormatCents(demo.NetWorth()))
                For Each s In demo.DueList()
                    Console.WriteLine("  Due: " & s.Name & " " & s.NextDate &
                        " " & FormatCents(s.AmountCents) &
                        If(s.Overdue, " OVERDUE", ""))
                Next
                Return
            End If

            Dim tmp = Path.Combine(Path.GetTempPath(),
                "moneydesk-tests-" & Guid.NewGuid().ToString("N"))
            Directory.CreateDirectory(tmp)
            Try
                RunTests(tmp)
            Finally
                Try
                    Directory.Delete(tmp, True)
                Catch
                End Try
            End Try
            Console.WriteLine("----")
            Console.WriteLine(_pass & " passed, " & _fail & " failed")
            If _fail > 0 Then Environment.ExitCode = 1
        End Sub

        Private Sub RunTests(tmp As String)
            ' ---------- Logic: money / dates / schedule ----------
            Eq("parse 1,234.56", ParseCents("1,234.56"), 123456)
            Eq("parse $-12.3", ParseCents("$-12.3"), -1230)
            Eq("parse (45.00)", ParseCents("(45.00)"), -4500)
            Eq("parse -7", ParseCents("-7"), -700)
            Eq("parse rounds half away", ParseCents("0.005"), 1)
            Dim bad As Long
            Check("parse junk fails", Not TryParseCents("abc", bad))
            EqStr("format -123456", FormatCents(-123456), "-1,234.56")
            EqStr("format 5", FormatCents(5), "0.05")
            Dim d As DateTime
            Check("date M/D/YYYY", TryParseDate("3/5/2026", d) AndAlso
                  Iso(d) = "2026-03-05")
            Check("date OFX stamp", TryParseDate("20260115120000[-5:EST]", d) AndAlso
                  Iso(d) = "2026-01-15")
            EqStr("monthly clamp Jan31->Feb28",
                  Iso(AdvanceDate(New DateTime(2026, 1, 31), "monthly")),
                  "2026-02-28")
            EqStr("yearly clamp Feb29->Feb28",
                  Iso(AdvanceDate(New DateTime(2024, 2, 29), "yearly")),
                  "2025-02-28")
            EqStr("quarterly clamp Nov30->Feb28",
                  Iso(AdvanceDate(New DateTime(2026, 11, 30), "quarterly")),
                  "2027-02-28")
            EqStr("biweekly +14",
                  Iso(AdvanceDate(New DateTime(2026, 2, 1), "biweekly")),
                  "2026-02-15")
            EqStr("normalize payee", NormalizePayee("  Fresh-Mart #12 "),
                  "FRESH MART 12")

            ' ---------- fresh DB: seed, schema ----------
            Dim db As New Db(Path.Combine(tmp, "test.db"),
                             AddressOf Factory)
            Eq("seeded categories", db.ListCategories().Count, 23)
            Check("seed display Food:Groceries",
                  CatId(db, "Food:Groceries").HasValue)
            Eq("no accounts on fresh db", db.ListAccounts().Count, 0)
            EqStr("meta app", CStr(db.Scalar(
                "SELECT value FROM _meta WHERE key='app'")), "MoneyDesk")
            Eq("user_version", Convert.ToInt64(
                db.Scalar("PRAGMA user_version")), 1)

            Dim checking = db.AddAccount(New AccountRec With {
                .Name = "Checking", .Type = "checking",
                .OpeningCents = 100000, .OpeningDate = "2026-01-01"})
            Dim savings = db.AddAccount(New AccountRec With {
                .Name = "Savings", .Type = "savings",
                .OpeningCents = 50000, .OpeningDate = "2026-01-01"})
            Dim card = db.AddAccount(New AccountRec With {
                .Name = "Visa", .Type = "creditcard",
                .OpeningCents = -20000, .OpeningDate = "2026-01-01"})
            Check("liability types", IsLiability("creditcard") AndAlso
                  IsLiability("loan") AndAlso Not IsLiability("checking"))

            ' ---------- transactions, splits, register ----------
            Dim rentId = db.AddTransaction(New TransactionRec With {
                .AccountId = checking, .[Date] = "2026-01-05",
                .Payee = "Landlord",
                .CategoryId = CatId(db, "Housing:Rent/Mortgage"),
                .AmountCents = -80000, .CheckNumber = "101",
                .Status = "C"})
            Dim splitId = db.AddTransaction(New TransactionRec With {
                .AccountId = checking, .[Date] = "2026-01-10",
                .Payee = "FreshMart", .AmountCents = -15000,
                .Status = "C",
                .Splits = New List(Of SplitRec) From {
                    New SplitRec With {
                        .CategoryId = CatId(db, "Food:Groceries"),
                        .AmountCents = -11000},
                    New SplitRec With {
                        .CategoryId = CatId(db, "Shopping"),
                        .AmountCents = -4000}}})
            Dim salaryId = db.AddTransaction(New TransactionRec With {
                .AccountId = checking, .[Date] = "2026-01-15",
                .Payee = "Acme Payroll", .CategoryId = CatId(db, "Salary"),
                .AmountCents = 200000, .Status = "C"})
            db.AddTransaction(New TransactionRec With {
                .AccountId = checking, .[Date] = "2026-01-20",
                .Payee = "Gas-N-Go",
                .CategoryId = CatId(db, "Transportation:Fuel"),
                .AmountCents = -5000})
            ' 100000 -80000 -15000 +200000 -5000 = 200000
            Eq("checking balance", db.AccountBalance(checking), 200000)
            Dim reg = db.Register(checking)
            Eq("register count", reg.Count, 4)
            Eq("running after rent", reg(0).RunningCents, 20000)
            Eq("running after split", reg(1).RunningCents, 5000)
            Eq("running after salary", reg(2).RunningCents, 205000)
            Eq("running final", reg(3).RunningCents, 200000)
            Eq("splits attached", reg(1).Splits.Count, 2)
            Check("split tx category null", Not reg(1).CategoryId.HasValue)
            Eq("balance as of Jan 10",
               db.AccountBalanceAsOf(checking, "2026-01-10"), 5000)
            Eq("balance before opening date",
               db.AccountBalanceAsOf(checking, "2025-12-31"), 0)
            Eq("register filter", db.Register(checking, "fresh").Count, 1)
            Throws("split sum mismatch rejected", Sub()
                db.AddTransaction(New TransactionRec With {
                    .AccountId = checking, .[Date] = "2026-01-21",
                    .Payee = "Bad", .AmountCents = -1000,
                    .Splits = New List(Of SplitRec) From {
                        New SplitRec With {.AmountCents = -900}}})
            End Sub)

            ' payee memory: plain FreshMart groceries in February
            db.AddTransaction(New TransactionRec With {
                .AccountId = checking, .[Date] = "2026-02-02",
                .Payee = "freshmart",
                .CategoryId = CatId(db, "Food:Groceries"),
                .AmountCents = -3000})
            Check("payee remembers category",
                  db.SuggestedCategoryForPayee("FreshMart").HasValue AndAlso
                  db.SuggestedCategoryForPayee("FreshMart").Value =
                      CatId(db, "Food:Groceries").Value)
            Eq("checking after Feb groceries",
               db.AccountBalance(checking), 197000)

            ' category uniqueness (parent+name, case-insensitive)
            Throws("duplicate category rejected", Sub()
                db.AddCategory("groceries", CatId(db, "Food"), "expense")
            End Sub)
            Dim extraCat = db.AddCategory("Groceries",
                                          CatId(db, "Shopping"), "expense")
            db.DeleteCategory(extraCat)
            Throws("used category delete rejected", Sub()
                db.DeleteCategory(CatId(db, "Food:Groceries").Value)
            End Sub)
            Throws("account with tx delete rejected", Sub()
                db.DeleteAccount(checking)
            End Sub)

            ' ---------- reports (January) ----------
            Dim spend = db.SpendingByCategory("2026-01-01", "2026-01-31")
            Eq("spending rows", spend.Count, 4)
            EqStr("top spending label", spend(0).Label,
                  "Housing:Rent/Mortgage")
            Eq("top spending amount", spend(0).AmountCents, 80000)
            Dim spendTotal As Long = 0
            For Each r In spend : spendTotal += r.AmountCents : Next
            Eq("spending total incl splits", spendTotal, 100000)
            Dim rolled = db.SpendingByCategory("2026-01-01", "2026-01-31",
                                               True)
            Dim foodRolled As Long = -1
            For Each r In rolled
                If r.Label = "Food" Then foodRolled = r.AmountCents
            Next
            Eq("rollup Food", foodRolled, 11000)
            Dim income = db.IncomeByCategory("2026-01-01", "2026-01-31")
            Eq("income rows", income.Count, 1)
            Eq("income salary", income(0).AmountCents, 200000)
            Dim payees = db.ByPayee("2026-01-01", "2026-01-31")
            EqStr("top payee", payees(0).Label, "Acme Payroll")
            Eq("top payee amount", payees(0).AmountCents, 200000)
            Dim ive = db.IncomeVsExpensesByMonth("2026-01-01", "2026-02-28")
            Eq("ive months", ive.Count, 2)
            Eq("ive Jan income", ive(0).IncomeCents, 200000)
            Eq("ive Jan expenses", ive(0).ExpenseCents, 100000)
            Eq("ive Jan net", ive(0).NetCents, 100000)
            Eq("ive Feb expenses", ive(1).ExpenseCents, 3000)
            ' Jan end net worth: 200000 + 50000 - 20000
            Eq("net worth Jan 31", db.NetWorth("2026-01-31"), 230000)
            Dim nw = db.NetWorthByMonth("2026-01", "2026-02")
            Eq("nw series count", nw.Count, 2)
            Eq("nw Jan", nw(0).AmountCents, 230000)
            Eq("nw Feb", nw(1).AmountCents, 227000)
            Check("report csv", Db.ReportToCsv(spend).
                  Contains("Housing:Rent/Mortgage,800.00"))
            Check("report text", Db.ReportToText("T", spend, "Total").
                  Contains("1,000.00"))

            ' ---------- budgets ----------
            db.SetBudget(CatId(db, "Food:Groceries").Value, "", 20000)
            db.SetBudget(CatId(db, "Salary").Value, "", 200000)
            db.SetBudget(CatId(db, "Housing").Value, "", 90000)
            Dim jan = db.BudgetVsActual("2026-01")
            Dim groc As BudgetRow = Nothing, housing As BudgetRow = Nothing
            For Each b In jan
                If b.CategoryName = "Food:Groceries" Then groc = b
                If b.CategoryName = "Housing" Then housing = b
            Next
            Eq("budget groceries planned", groc.PlannedCents, 20000)
            Eq("budget groceries actual (split)", groc.ActualCents, 11000)
            Eq("budget groceries over/under", groc.OverUnderCents, 9000)
            Eq("budget housing actual rolls up children",
               housing.ActualCents, 80000)
            db.SetBudget(CatId(db, "Food:Groceries").Value, "2026-01",
                         10000)
            For Each b In db.BudgetVsActual("2026-01")
                If b.CategoryName = "Food:Groceries" Then groc = b
            Next
            Eq("budget override planned", groc.PlannedCents, 10000)
            Eq("budget override over/under", groc.OverUnderCents, -1000)
            Check("budget override flagged", groc.HasOverride)
            For Each b In db.BudgetVsActual("2026-02")
                If b.CategoryName = "Food:Groceries" Then groc = b
            Next
            Eq("budget Feb back to default", groc.PlannedCents, 20000)
            Eq("budget Feb actual", groc.ActualCents, 3000)

            ' ---------- reconcile ----------
            ' Cleared: opening 100000 -80000 rent -15000 split +200000
            Dim rec = db.ReconcileCheck(checking, "2026-01-31", 205000)
            Eq("reconcile cleared", rec.ClearedCents, 205000)
            Eq("reconcile difference zero", rec.DifferenceCents, 0)
            Check("reconcile is reconciled", rec.IsReconciled)
            Eq("reconcile wrong statement diff",
               db.ReconcileCheck(checking, "2026-01-31", 204000).
                   DifferenceCents, -1000)
            Eq("mark reconciled count",
               db.MarkReconciled(checking, "2026-01-31"), 3)
            EqStr("rent now R", db.GetTransaction(rentId).Status, "R")
            EqStr("salary now R", db.GetTransaction(salaryId).Status, "R")

            ' ---------- transfers ----------
            Dim tid = db.AddTransfer(checking, savings, "2026-01-25",
                                     25000, "Save")
            Eq("checking after transfer out",
               db.AccountBalance(checking), 172000)
            Eq("savings after transfer in", db.AccountBalance(savings),
               75000)
            Dim spendAfter = db.SpendingByCategory("2026-01-01",
                                                   "2026-01-31")
            Dim totalAfter As Long = 0
            For Each r In spendAfter : totalAfter += r.AmountCents : Next
            Eq("transfers excluded from spending", totalAfter, 100000)
            ' Edit one side: amount/date mirror to the other.
            Dim transferRow As TransactionRec = Nothing
            For Each t In db.Register(checking)
                If t.TransferId = tid Then transferRow = t
            Next
            Check("transfer row found", transferRow IsNot Nothing)
            transferRow.AmountCents = -30000
            transferRow.Date = "2026-01-26"
            db.UpdateTransaction(transferRow)
            Eq("checking after transfer edit",
               db.AccountBalance(checking), 167000)
            Eq("savings mirrored edit", db.AccountBalance(savings), 80000)
            Dim savingsSide As TransactionRec = Nothing
            For Each t In db.Register(savings)
                If t.TransferId = tid Then savingsSide = t
            Next
            EqStr("savings side date mirrored", savingsSide.Date,
                  "2026-01-26")
            db.DeleteTransaction(savingsSide.Id)
            Eq("checking after transfer delete",
               db.AccountBalance(checking), 197000)
            Eq("savings after transfer delete",
               db.AccountBalance(savings), 50000)
            Throws("same-account transfer rejected", Sub()
                db.AddTransfer(checking, checking, "2026-01-27", 100, "")
            End Sub)

            ' ---------- scheduled ----------
            Dim rentSched = db.AddScheduled(New ScheduledRec With {
                .Name = "Rent", .AccountId = checking, .Payee = "Landlord",
                .CategoryId = CatId(db, "Housing:Rent/Mortgage"),
                .AmountCents = -80000, .Frequency = "monthly",
                .NextDate = "2026-01-31", .Active = True})
            db.SkipScheduled(rentSched)
            Dim sched = db.ListScheduled()
            EqStr("skip advances with clamp", sched(0).NextDate,
                  "2026-02-28")
            Dim dueSoon = db.DueList("2026-02-24")
            Eq("due within 7 days", dueSoon.Count, 1)
            Check("not overdue yet", Not dueSoon(0).Overdue)
            Dim dueLate = db.DueList("2026-03-01")
            Check("overdue flagged", dueLate.Count = 1 AndAlso
                  dueLate(0).Overdue)
            Dim paySched = db.AddScheduled(New ScheduledRec With {
                .Name = "Paycheck", .AccountId = checking,
                .Payee = "Acme Payroll", .CategoryId = CatId(db, "Salary"),
                .AmountCents = 200000, .Frequency = "biweekly",
                .NextDate = "2026-02-01", .EndDate = "2026-02-20",
                .Active = True})
            Dim enteredId = db.EnterScheduled(paySched)
            EqStr("enter posts on next_date",
                  db.GetTransaction(enteredId).Date, "2026-02-01")
            Eq("checking after enter", db.AccountBalance(checking),
               397000)
            db.EnterScheduled(paySched)
            Eq("checking after second enter",
               db.AccountBalance(checking), 597000)
            Dim payRec As ScheduledRec = Nothing
            For Each s In db.ListScheduled()
                If s.Id = paySched Then payRec = s
            Next
            Check("deactivated past end_date", Not payRec.Active)
            ' Forecast from 2026-02-10, 30 days: rent Feb 28 -80000 once.
            Eq("forecast 30d", db.Forecast(checking, 30, "2026-02-10"),
               517000)
            ' Forecast all accounts = net worth + same rent.
            Eq("forecast all", db.Forecast(Nothing, 30, "2026-02-10"),
               db.NetWorth() - 80000)

            RunImportTests(db, checking, savings)
            RunBackupAndDemoTests(db, tmp, checking)
        End Sub

        Private Sub RunImportTests(db As Db, checking As Long,
                                   savings As Long)
            ' CSV signed amount, guessed mapping, duplicate flagged.
            Dim csv = "Date,Description,Amount,Memo,Check Number" & vbLf &
                "2026-03-01,FreshMart,-25.50,food," & vbLf &
                "03/02/2026,""Payroll, Acme"",2000.00,," & vbLf &
                "2026-01-20,Gas-N-Go,-50.00,," & vbLf &
                "not-a-date,Junk,1.00,," & vbLf
            Dim headers = CsvHeaders(csv)
            Dim map = GuessCsvMapping(headers)
            Eq("guess date col", map.DateCol, 0)
            Eq("guess payee col", map.PayeeCol, 1)
            Eq("guess amount col", map.AmountCol, 2)
            Eq("guess memo col", map.MemoCol, 3)
            Eq("guess check col", map.CheckCol, 4)
            Dim skipped = 0
            Dim rows = ParseCsv(csv, map, skipped)
            Eq("csv rows", rows.Count, 3)
            Eq("csv skipped", skipped, 1)
            Eq("csv amount cents", rows(0).AmountCents, -2550)
            EqStr("csv quoted payee", rows(1).Payee, "Payroll, Acme")
            EqStr("csv M/D/YYYY date", rows(1).Date, "2026-03-02")
            db.FlagDuplicates(checking, rows)
            Check("csv duplicate flagged", rows(2).IsDuplicate AndAlso
                  Not rows(2).Include)
            Check("csv fresh rows included", rows(0).Include AndAlso
                  rows(1).Include)
            Dim before = db.AccountBalance(checking)
            Eq("csv commit count", db.CommitImport(checking, rows), 2)
            Eq("csv commit balance", db.AccountBalance(checking),
               before - 2550 + 200000)
            ' Imported FreshMart picked up the remembered category.
            Dim imported As TransactionRec = Nothing
            For Each t In db.Register(checking)
                If t.Date = "2026-03-01" Then imported = t
            Next
            EqStr("import remembered category", imported.CategoryName,
                  "Food:Groceries")

            ' CSV debit/credit pair.
            Dim dc = "Date,Payee,Debit,Credit" & vbLf &
                "2026-03-05,Store,10.00," & vbLf &
                "2026-03-06,Refund,,5.25" & vbLf
            Dim dcMap = GuessCsvMapping(CsvHeaders(dc))
            Eq("guess debit col", dcMap.DebitCol, 2)
            Eq("guess credit col", dcMap.CreditCol, 3)
            Dim dcRows = ParseCsv(dc, dcMap, skipped)
            Eq("debit is money out", dcRows(0).AmountCents, -1000)
            Eq("credit is money in", dcRows(1).AmountCents, 525)

            ' Bank CSV variants (Brett, 2026-12-30: chosen CSV did
            ' not load). Each variant goes through the same
            ' headers -> guess -> parse path as the Load button.
            Dim variants As New List(Of Tuple(Of String, String, Integer, Long)) From {
                Tuple.Create("withdrawal/deposit amount headers",
                    "Posted Date,Merchant,Withdrawal Amount,Deposit Amount,Balance" & vbLf &
                    "12/01/2026,Coffee Shop,4.50,,100.00" & vbLf &
                    "12/02/2026,Employer,,2000.00,2100.00" & vbLf, 2, -450L),
                Tuple.Create("money out/in headers",
                    "Transaction Date,Details,Money Out,Money In" & vbLf &
                    "2026-12-01,Utility,80.00," & vbLf &
                    "2026-12-02,Refund,,15.25" & vbLf, 2, -8000L),
                Tuple.Create("no header row",
                    "12/01/2026,Coffee Shop,-4.50" & vbLf &
                    "12/02/2026,Employer,2000.00" & vbLf, 2, -450L),
                Tuple.Create("preamble before header",
                    "Account: Everyday Checking" & vbLf &
                    "Downloaded: 12/30/2026" & vbLf & vbLf &
                    "Date,Description,Amount" & vbLf &
                    "12/01/2026,Coffee Shop,-4.50" & vbLf, 1, -450L),
                Tuple.Create("semicolon delimited",
                    "Date;Description;Amount" & vbLf &
                    "12/01/2026;Coffee Shop;-4.50" & vbLf, 1, -450L),
                Tuple.Create("tab delimited",
                    "Date" & vbTab & "Description" & vbTab & "Amount" & vbLf &
                    "12/01/2026" & vbTab & "Coffee Shop" & vbTab & "-4.50" & vbLf, 1, -450L),
                Tuple.Create("value and narration headers, DR suffix",
                    "Value Date,Narration,Value" & vbLf &
                    "01-Dec-2026,Coffee Shop,4.50 DR" & vbLf &
                    "02-Dec-2026,Employer,2000.00 CR" & vbLf, 2, -450L),
                Tuple.Create("datetime and trailing minus",
                    "Date,Description,Amount" & vbLf &
                    "12/01/2026 12:00:00 AM,Coffee Shop,4.50-" & vbLf, 1, -450L),
                Tuple.Create("BOM and quoted multiline memo",
                    ChrW(&HFEFF) & "Date,Description,Amount,Memo" & vbLf &
                    "12/01/2026,Coffee Shop,-4.50,""line one" & vbLf &
                    "line two""" & vbLf, 1, -450L)}
            For Each v In variants
                Dim vMap = GuessCsvMapping(CsvHeaders(v.Item2))
                Dim vRows = ParseCsv(v.Item2, vMap, skipped)
                Eq("csv variant rows: " & v.Item1, vRows.Count, v.Item3)
                If vRows.Count > 0 Then
                    Eq("csv variant first amount: " & v.Item1,
                       vRows(0).AmountCents, v.Item4)
                End If
            Next

            ' QIF.
            Dim qif = "!Type:Bank" & vbLf &
                "D03/10/2026" & vbLf & "T-42.50" & vbLf &
                "PGas-N-Go" & vbLf & "LFuel" & vbLf & "^" & vbLf &
                "D03/11/2026" & vbLf & "T1500.00" & vbLf &
                "PAcme Payroll" & vbLf & "MSalary" & vbLf & "^" & vbLf
            Dim qRows = ParseQif(qif, skipped)
            Eq("qif rows", qRows.Count, 2)
            Eq("qif amount", qRows(0).AmountCents, -4250)
            EqStr("qif payee", qRows(0).Payee, "Gas-N-Go")
            EqStr("qif date", qRows(1).Date, "2026-03-11")

            ' OFX with FITID duplicate detection.
            Dim ofx = "OFXHEADER:100" & vbLf & "<OFX><BANKMSGSRSV1>" &
                "<STMTTRN><TRNTYPE>DEBIT<DTPOSTED>20260315120000" &
                "<TRNAMT>-19.99<FITID>ABC123<NAME>Book Nook" &
                "<MEMO>Novel</STMTTRN>" &
                "<STMTTRN><TRNTYPE>CREDIT<DTPOSTED>20260316" &
                "<TRNAMT>25.00<FITID>ABC124<NAME>Refund Co" &
                "<CHECKNUM>77</STMTTRN></BANKMSGSRSV1></OFX>"
            Dim oRows = ParseOfx(ofx, skipped)
            Eq("ofx rows", oRows.Count, 2)
            Eq("ofx amount", oRows(0).AmountCents, -1999)
            EqStr("ofx fitid", oRows(0).ImportKey, "ABC123")
            EqStr("ofx checknum", oRows(1).CheckNumber, "77")
            Eq("ofx commit", db.CommitImport(savings, oRows), 2)
            Dim oRows2 = ParseOfx(ofx, skipped)
            db.FlagDuplicates(savings, oRows2)
            Check("ofx reimport duplicates by FITID",
                  oRows2(0).IsDuplicate AndAlso oRows2(1).IsDuplicate)
            ' Regression 1.0.1: importing with no account picked
            ' must be a clean validation error, never a crash, and
            ' duplicate-flagging against no account is harmless.
            Dim orphanRows = ParseCsv(csv, map, skipped)
            db.FlagDuplicates(0, orphanRows)
            Check("flag duplicates no account ok",
                  orphanRows.Count = 3)
            Throws("commit import no account rejected",
                   Sub() db.CommitImport(0, orphanRows))
            Throws("commit import unknown account rejected",
                   Sub() db.CommitImport(999999, orphanRows))
            EqStr("detect qif", DetectImportFormat("x.qif", ""), "qif")
            EqStr("detect ofx by content",
                  DetectImportFormat("x.dat", ofx), "ofx")
        End Sub

        Private Sub RunBackupAndDemoTests(db As Db, tmp As String,
                                          checking As Long)
            Dim backupDir = Path.Combine(tmp, "backups")
            Dim dest = db.Backup(backupDir, New DateTime(2026, 3, 20,
                                                         14, 30, 5))
            EqStr("backup name", Path.GetFileName(dest),
                  "moneydesk-backup-20260320-143005.db")
            Check("backup exists", File.Exists(dest))
            Dim copy As New Db(dest, AddressOf Factory)
            Eq("backup balance matches", copy.AccountBalance(checking),
               db.AccountBalance(checking))

            ' Demo database contents.
            Dim demo As New Db(Path.Combine(tmp, "demo.db"),
                               AddressOf Factory)
            demo.SeedDemo()
            Eq("demo accounts", demo.ListAccounts().Count, 3)
            Check("demo net worth positive", demo.NetWorth() > 0)
            Dim anyOverdue = False
            For Each s In demo.DueList()
                If s.Overdue Then anyOverdue = True
            Next
            Check("demo has overdue bill flagged", anyOverdue)
            Eq("demo splits", Convert.ToInt64(
                demo.Scalar("SELECT COUNT(*) FROM splits")), 2)
            Eq("demo transfer rows", Convert.ToInt64(demo.Scalar(
                "SELECT COUNT(*) FROM transactions " &
                "WHERE transfer_id IS NOT NULL")), 4)
            Eq("demo budgets", Convert.ToInt64(
                demo.Scalar("SELECT COUNT(*) FROM budgets")), 6)
            Check("demo has reconciled rows", Convert.ToInt64(
                demo.Scalar("SELECT COUNT(*) FROM transactions " &
                            "WHERE status='R'")) > 0)
            Throws("demo reseed rejected", Sub() demo.SeedDemo())
        End Sub

    End Module

End Namespace
