' MoneyDesk — Copyright (c) 2026 Brett Bensley and Mark Bensley.
' Dual-licensed under the MIT License and the Apache License, Version 2.0.
Option Strict On
Option Explicit On

Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Data.Common
Imports System.Globalization
Imports System.IO
Imports System.Text

Namespace MoneyDesk

    ' SQLite data layer, GUI-free, written against System.Data.Common
    ' so the exact same source runs in the shipped app
    ' (System.Data.SQLite on .NET Framework 4.8) and in the headless
    ' tests (Microsoft.Data.Sqlite on .NET 8). The caller injects a
    ' connection factory; all SQL is identical either way.
    '
    ' Schema (canonical MoneyDesk schema, identical in the Gambas3
    ' Linux version - one .db file works in both programs):
    '   _meta(key, value)            app='MoneyDesk', schema='1'
    '   accounts, categories, payees, transactions, splits,
    '   scheduled, budgets, settings   (see moneydesk-SPEC.md)
    ' Amounts are integer cents, signed. Dates ISO YYYY-MM-DD.
    ' PRAGMA foreign_keys=ON, PRAGMA user_version=1.

    Public Class AccountRec
        Public Property Id As Long
        Public Property Name As String = ""
        Public Property Type As String = "checking"
        Public Property Institution As String = ""
        Public Property OpeningCents As Long
        Public Property OpeningDate As String = ""
        Public Property Closed As Boolean
        Public Property Note As String = ""
        Public Property Seq As Long
        Public Property BalanceCents As Long
    End Class

    Public Class CategoryRec
        Public Property Id As Long
        Public Property Name As String = ""
        Public Property ParentId As Long? ' Nothing = top level
        Public Property Kind As String = "expense"
        Public Property Hidden As Boolean
        Public Property Seq As Long
        Public Property DisplayName As String = "" ' "Food:Groceries"
    End Class

    Public Class PayeeRec
        Public Property Id As Long
        Public Property Name As String = ""
        Public Property LastCategoryId As Long?
    End Class

    Public Class SplitRec
        Public Property Id As Long
        Public Property TransactionId As Long
        Public Property CategoryId As Long?
        Public Property CategoryName As String = ""
        Public Property Memo As String = ""
        Public Property AmountCents As Long
    End Class

    Public Class TransactionRec
        Public Property Id As Long
        Public Property AccountId As Long
        Public Property [Date] As String = ""
        Public Property PayeeId As Long?
        Public Property Payee As String = ""
        Public Property CategoryId As Long?
        Public Property CategoryName As String = ""
        Public Property Memo As String = ""
        Public Property AmountCents As Long
        Public Property CheckNumber As String = ""
        Public Property Status As String = "" ' "", "C", "R"
        Public Property TransferId As String = ""
        Public Property TransferAccountId As Long?
        Public Property TransferAccountName As String = ""
        Public Property ImportKey As String = ""
        Public Property RunningCents As Long
        Public Property Splits As New List(Of SplitRec)
        Public ReadOnly Property IsTransfer As Boolean
            Get
                Return TransferId <> ""
            End Get
        End Property
    End Class

    Public Class ScheduledRec
        Public Property Id As Long
        Public Property Name As String = ""
        Public Property AccountId As Long
        Public Property AccountName As String = ""
        Public Property Payee As String = ""
        Public Property CategoryId As Long?
        Public Property CategoryName As String = ""
        Public Property AmountCents As Long
        Public Property Memo As String = ""
        Public Property Frequency As String = "monthly"
        Public Property NextDate As String = ""
        Public Property EndDate As String = ""
        Public Property Active As Boolean = True
        Public Property Overdue As Boolean
    End Class

    Public Class BudgetRow
        Public Property CategoryId As Long
        Public Property CategoryName As String = ""
        Public Property Kind As String = "expense"
        Public Property PlannedCents As Long
        Public Property ActualCents As Long
        Public Property HasOverride As Boolean
        Public ReadOnly Property OverUnderCents As Long
            Get
                Return PlannedCents - ActualCents
            End Get
        End Property
    End Class

    Public Class ReportRow
        Public Property Label As String = ""
        Public Property AmountCents As Long
        Public Property Count As Long
    End Class

    Public Class MonthRow
        Public Property Month As String = ""
        Public Property IncomeCents As Long
        Public Property ExpenseCents As Long ' positive number spent
        Public Property NetCents As Long
    End Class

    Public Class ReconcileResult
        Public Property ClearedCents As Long
        Public Property StatementCents As Long
        Public Property DifferenceCents As Long
        Public ReadOnly Property IsReconciled As Boolean
            Get
                Return DifferenceCents = 0
            End Get
        End Property
    End Class

    Public Class Db

        Private ReadOnly _factory As Func(Of String, DbConnection)
        Public Property DbPath As String

        Public Sub New(path As String,
                       factory As Func(Of String, DbConnection))
            DbPath = path
            _factory = factory
            OpenDb()
        End Sub

        ' ---- connection / low-level helpers ------------------------

        Public Function OpenConn() As DbConnection
            Dim dir = Path.GetDirectoryName(Path.GetFullPath(DbPath))
            If dir <> "" AndAlso Not Directory.Exists(dir) Then
                Directory.CreateDirectory(dir)
            End If
            Dim conn = _factory(DbPath)
            conn.Open()
            Using cmd = conn.CreateCommand()
                cmd.CommandText = "PRAGMA foreign_keys=ON;"
                cmd.ExecuteNonQuery()
            End Using
            Return conn
        End Function

        Private Shared Sub AddParams(cmd As DbCommand,
                params As IDictionary(Of String, Object))
            If params Is Nothing Then Return
            For Each kv In params
                Dim p = cmd.CreateParameter()
                p.ParameterName = "@" & kv.Key
                p.Value = If(kv.Value, DBNull.Value)
                cmd.Parameters.Add(p)
            Next
        End Sub

        Private Shared Function P(ParamArray pairs As Object()) _
                As Dictionary(Of String, Object)
            Dim d As New Dictionary(Of String, Object)
            Dim i = 0
            While i + 1 < pairs.Length
                d(CStr(pairs(i))) = pairs(i + 1)
                i += 2
            End While
            Return d
        End Function

        Public Function Exec(sql As String,
                Optional params As IDictionary(Of String, Object) = Nothing) As Integer
            Using conn = OpenConn()
                Return ExecOn(conn, sql, params)
            End Using
        End Function

        Private Shared Function ExecOn(conn As DbConnection, sql As String,
                Optional params As IDictionary(Of String, Object) = Nothing) As Integer
            Using cmd = conn.CreateCommand()
                cmd.CommandText = sql
                AddParams(cmd, params)
                Return cmd.ExecuteNonQuery()
            End Using
        End Function

        Public Function Scalar(sql As String,
                Optional params As IDictionary(Of String, Object) = Nothing) As Object
            Using conn = OpenConn()
                Return ScalarOn(conn, sql, params)
            End Using
        End Function

        Private Shared Function ScalarOn(conn As DbConnection, sql As String,
                Optional params As IDictionary(Of String, Object) = Nothing) As Object
            Using cmd = conn.CreateCommand()
                cmd.CommandText = sql
                AddParams(cmd, params)
                Dim v = cmd.ExecuteScalar()
                If v Is DBNull.Value Then Return Nothing
                Return v
            End Using
        End Function

        Public Function Query(sql As String,
                Optional params As IDictionary(Of String, Object) = Nothing) As DataTable
            Using conn = OpenConn()
                Return QueryOn(conn, sql, params)
            End Using
        End Function

        Private Shared Function QueryOn(conn As DbConnection, sql As String,
                Optional params As IDictionary(Of String, Object) = Nothing) As DataTable
            Dim table As New DataTable()
            Using cmd = conn.CreateCommand()
                cmd.CommandText = sql
                AddParams(cmd, params)
                Using reader = cmd.ExecuteReader()
                    For i = 0 To reader.FieldCount - 1
                        Dim colName = reader.GetName(i)
                        Dim baseName = colName
                        Dim suffix = 2
                        While table.Columns.Contains(colName)
                            colName = baseName & "_" & suffix
                            suffix += 1
                        End While
                        table.Columns.Add(colName, GetType(Object))
                    Next
                    While reader.Read()
                        Dim row = table.NewRow()
                        For i = 0 To reader.FieldCount - 1
                            row(i) = If(reader.IsDBNull(i),
                                        DBNull.Value, reader.GetValue(i))
                        Next
                        table.Rows.Add(row)
                    End While
                End Using
            End Using
            Return table
        End Function

        Private Shared Function Lng(row As DataRow, col As String) As Long
            Dim v = row(col)
            If v Is DBNull.Value OrElse v Is Nothing Then Return 0
            Return Convert.ToInt64(v, CultureInfo.InvariantCulture)
        End Function

        Private Shared Function LngN(row As DataRow, col As String) As Long?
            Dim v = row(col)
            If v Is DBNull.Value OrElse v Is Nothing Then Return Nothing
            Return Convert.ToInt64(v, CultureInfo.InvariantCulture)
        End Function

        Private Shared Function Str(row As DataRow, col As String) As String
            Dim v = row(col)
            If v Is DBNull.Value OrElse v Is Nothing Then Return ""
            Return CStr(v)
        End Function

        Private Shared Function ObjN(v As Long?) As Object
            If v.HasValue Then Return v.Value
            Return Nothing
        End Function

        Private Shared Function ObjS(v As String) As Object
            If String.IsNullOrEmpty(v) Then Return Nothing
            Return v
        End Function

        ' Run work inside one connection + transaction.
        Private Sub InTransaction(work As Action(Of DbConnection))
            Using conn = OpenConn()
                Using tx = conn.BeginTransaction()
                    Try
                        work(conn)
                        tx.Commit()
                    Catch
                        tx.Rollback()
                        Throw
                    End Try
                End Using
            End Using
        End Sub

        ' ---- schema / seed -----------------------------------------

        Private Sub OpenDb()
            Dim fresh = Not File.Exists(DbPath)
            Using conn = OpenConn()
                ExecOn(conn,
"CREATE TABLE IF NOT EXISTS _meta(key TEXT PRIMARY KEY, value TEXT);
CREATE TABLE IF NOT EXISTS accounts(id INTEGER PRIMARY KEY, name TEXT NOT NULL, type TEXT NOT NULL, institution TEXT, opening_cents INTEGER NOT NULL DEFAULT 0, opening_date TEXT, closed INTEGER NOT NULL DEFAULT 0, note TEXT, seq INTEGER DEFAULT 0);
CREATE TABLE IF NOT EXISTS categories(id INTEGER PRIMARY KEY, name TEXT NOT NULL, parent_id INTEGER REFERENCES categories(id), kind TEXT NOT NULL, hidden INTEGER NOT NULL DEFAULT 0, seq INTEGER DEFAULT 0);
CREATE TABLE IF NOT EXISTS payees(id INTEGER PRIMARY KEY, name TEXT NOT NULL UNIQUE, last_category_id INTEGER);
CREATE TABLE IF NOT EXISTS transactions(id INTEGER PRIMARY KEY, account_id INTEGER NOT NULL REFERENCES accounts(id), date TEXT NOT NULL, payee_id INTEGER, payee TEXT, category_id INTEGER, memo TEXT, amount_cents INTEGER NOT NULL, check_number TEXT, status TEXT NOT NULL DEFAULT '', transfer_id TEXT, transfer_account_id INTEGER, import_key TEXT);
CREATE TABLE IF NOT EXISTS splits(id INTEGER PRIMARY KEY, transaction_id INTEGER NOT NULL REFERENCES transactions(id) ON DELETE CASCADE, category_id INTEGER, memo TEXT, amount_cents INTEGER NOT NULL);
CREATE TABLE IF NOT EXISTS scheduled(id INTEGER PRIMARY KEY, name TEXT NOT NULL, account_id INTEGER NOT NULL, payee TEXT, category_id INTEGER, amount_cents INTEGER NOT NULL, memo TEXT, frequency TEXT NOT NULL, next_date TEXT NOT NULL, end_date TEXT, active INTEGER NOT NULL DEFAULT 1);
CREATE TABLE IF NOT EXISTS budgets(id INTEGER PRIMARY KEY, category_id INTEGER NOT NULL, month TEXT NOT NULL DEFAULT '', amount_cents INTEGER NOT NULL, UNIQUE(category_id, month));
CREATE TABLE IF NOT EXISTS settings(key TEXT PRIMARY KEY, value TEXT);
CREATE INDEX IF NOT EXISTS idx_tx_account_date ON transactions(account_id, date, id);
CREATE INDEX IF NOT EXISTS idx_tx_date ON transactions(date);
CREATE INDEX IF NOT EXISTS idx_splits_tx ON splits(transaction_id);")
                ExecOn(conn, "PRAGMA user_version=1;")
                ExecOn(conn,
                    "INSERT OR IGNORE INTO _meta(key,value) VALUES('app','MoneyDesk'),('schema','1')")
                Dim catCount = Convert.ToInt64(ScalarOn(conn,
                    "SELECT COUNT(*) FROM categories"))
                If catCount = 0 Then SeedCategories(conn)
            End Using
        End Sub

        Private Sub SeedCategories(conn As DbConnection)
            ' (kind, parent, name) in display order.
            Dim seed As String(,) = {
                {"income", "", "Salary"}, {"income", "", "Interest"},
                {"income", "", "Other Income"},
                {"expense", "", "Housing"},
                {"expense", "Housing", "Rent/Mortgage"},
                {"expense", "Housing", "Utilities"},
                {"expense", "Housing", "Home Repair"},
                {"expense", "", "Food"},
                {"expense", "Food", "Groceries"},
                {"expense", "Food", "Dining Out"},
                {"expense", "", "Transportation"},
                {"expense", "Transportation", "Fuel"},
                {"expense", "Transportation", "Auto Repair"},
                {"expense", "Transportation", "Insurance"},
                {"expense", "", "Health"}, {"expense", "", "Shopping"},
                {"expense", "", "Entertainment"}, {"expense", "", "Taxes"},
                {"expense", "", "Fees"}, {"expense", "", "Gifts"},
                {"expense", "", "Charity"}, {"expense", "", "Education"},
                {"expense", "", "Miscellaneous"}}
            Dim ids As New Dictionary(Of String, Long)
            For i = 0 To seed.GetLength(0) - 1
                Dim parent As Object = Nothing
                If seed(i, 1) <> "" Then parent = ids(seed(i, 1))
                ExecOn(conn,
                    "INSERT INTO categories(name,parent_id,kind,seq) VALUES(@n,@p,@k,@s)",
                    P("n", seed(i, 2), "p", parent, "k", seed(i, 0), "s", i))
                ids(seed(i, 2)) = Convert.ToInt64(
                    ScalarOn(conn, "SELECT last_insert_rowid()"))
            Next
        End Sub

        Public Function GetSetting(key As String,
                                   Optional fallback As String = "") As String
            Dim v = Scalar("SELECT value FROM settings WHERE key=@k", P("k", key))
            If v Is Nothing Then Return fallback
            Return CStr(v)
        End Function

        Public Sub SetSetting(key As String, value As String)
            Exec("INSERT INTO settings(key,value) VALUES(@k,@v) " &
                 "ON CONFLICT(key) DO UPDATE SET value=@v",
                 P("k", key, "v", value))
        End Sub

        ' Dated copy beside the database (or in destDir).
        ' Returns the backup path.
        Public Function Backup(Optional destDir As String = "",
                Optional now As DateTime? = Nothing) As String
            Dim when_ = If(now.HasValue, now.Value, DateTime.Now)
            Dim dir = If(destDir <> "", destDir,
                         Path.GetDirectoryName(Path.GetFullPath(DbPath)))
            If Not Directory.Exists(dir) Then Directory.CreateDirectory(dir)
            Dim name = "moneydesk-backup-" &
                when_.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture) & ".db"
            Dim dest = Path.Combine(dir, name)
            ' Checkpoint any WAL, then copy the file.
            Try
                Exec("PRAGMA wal_checkpoint(TRUNCATE);")
            Catch
            End Try
            File.Copy(DbPath, dest, True)
            Return dest
        End Function

        ' ---- accounts ----------------------------------------------

        Public Function ListAccounts(Optional includeClosed As Boolean = True) As List(Of AccountRec)
            Dim sql = "SELECT a.*, a.opening_cents + COALESCE((SELECT SUM(t.amount_cents) FROM transactions t WHERE t.account_id=a.id),0) AS balance " &
                      "FROM accounts a"
            If Not includeClosed Then sql &= " WHERE a.closed=0"
            sql &= " ORDER BY a.seq, a.name"
            Dim list As New List(Of AccountRec)
            For Each row As DataRow In Query(sql).Rows
                list.Add(New AccountRec With {
                    .Id = Lng(row, "id"), .Name = Str(row, "name"),
                    .Type = Str(row, "type"),
                    .Institution = Str(row, "institution"),
                    .OpeningCents = Lng(row, "opening_cents"),
                    .OpeningDate = Str(row, "opening_date"),
                    .Closed = Lng(row, "closed") <> 0,
                    .Note = Str(row, "note"), .Seq = Lng(row, "seq"),
                    .BalanceCents = Lng(row, "balance")})
            Next
            Return list
        End Function

        Public Function GetAccount(id As Long) As AccountRec
            For Each a In ListAccounts()
                If a.Id = id Then Return a
            Next
            Return Nothing
        End Function

        Public Function AddAccount(a As AccountRec) As Long
            If a.Name.Trim() = "" Then Throw New ArgumentException("Account name is required.")
            If Array.IndexOf(AccountTypes, a.Type) < 0 Then
                Throw New ArgumentException("Unknown account type: " & a.Type)
            End If
            If a.OpeningDate <> "" AndAlso Not IsValidIsoDate(a.OpeningDate) Then
                Throw New ArgumentException("Opening date must be YYYY-MM-DD.")
            End If
            Exec("INSERT INTO accounts(name,type,institution,opening_cents,opening_date,closed,note,seq) " &
                 "VALUES(@n,@t,@i,@o,@od,@c,@note,(SELECT COALESCE(MAX(seq),0)+1 FROM accounts))",
                 P("n", a.Name.Trim(), "t", a.Type, "i", ObjS(a.Institution),
                   "o", a.OpeningCents, "od", ObjS(a.OpeningDate),
                   "c", If(a.Closed, 1, 0), "note", ObjS(a.Note)))
            Return Convert.ToInt64(Scalar("SELECT last_insert_rowid()"))
        End Function

        Public Sub UpdateAccount(a As AccountRec)
            If a.Name.Trim() = "" Then Throw New ArgumentException("Account name is required.")
            If Array.IndexOf(AccountTypes, a.Type) < 0 Then
                Throw New ArgumentException("Unknown account type: " & a.Type)
            End If
            Exec("UPDATE accounts SET name=@n,type=@t,institution=@i,opening_cents=@o," &
                 "opening_date=@od,closed=@c,note=@note WHERE id=@id",
                 P("n", a.Name.Trim(), "t", a.Type, "i", ObjS(a.Institution),
                   "o", a.OpeningCents, "od", ObjS(a.OpeningDate),
                   "c", If(a.Closed, 1, 0), "note", ObjS(a.Note), "id", a.Id))
        End Sub

        Public Sub DeleteAccount(id As Long)
            Dim n = Convert.ToInt64(Scalar(
                "SELECT COUNT(*) FROM transactions WHERE account_id=@id", P("id", id)))
            If n > 0 Then
                Throw New InvalidOperationException(
                    "Account has " & n & " transactions; mark it closed instead of deleting.")
            End If
            Exec("DELETE FROM scheduled WHERE account_id=@id", P("id", id))
            Exec("DELETE FROM accounts WHERE id=@id", P("id", id))
        End Sub

        ' Opening counts if opening_date <= asof or opening_date empty.
        Public Function AccountBalanceAsOf(accountId As Long, asof As String) As Long
            Dim a = GetAccount(accountId)
            If a Is Nothing Then Throw New ArgumentException("No such account.")
            Dim total As Long = 0
            If a.OpeningDate = "" OrElse a.OpeningDate <= asof Then
                total += a.OpeningCents
            End If
            Dim v = Scalar("SELECT COALESCE(SUM(amount_cents),0) FROM transactions " &
                           "WHERE account_id=@id AND date<=@d",
                           P("id", accountId, "d", asof))
            Return total + Convert.ToInt64(v)
        End Function

        Public Function AccountBalance(accountId As Long) As Long
            Dim a = GetAccount(accountId)
            If a Is Nothing Then Throw New ArgumentException("No such account.")
            Return a.BalanceCents
        End Function

        Public Function NetWorth(Optional asof As String = "") As Long
            Dim total As Long = 0
            For Each a In ListAccounts()
                If asof = "" Then
                    total += a.BalanceCents
                Else
                    total += AccountBalanceAsOf(a.Id, asof)
                End If
            Next
            Return total
        End Function

        ' ---- categories --------------------------------------------

        Public Function ListCategories(Optional includeHidden As Boolean = True) As List(Of CategoryRec)
            Dim sql = "SELECT * FROM categories"
            If Not includeHidden Then sql &= " WHERE hidden=0"
            sql &= " ORDER BY seq, name"
            Dim list As New List(Of CategoryRec)
            Dim byId As New Dictionary(Of Long, CategoryRec)
            For Each row As DataRow In Query(sql).Rows
                Dim c As New CategoryRec With {
                    .Id = Lng(row, "id"), .Name = Str(row, "name"),
                    .ParentId = LngN(row, "parent_id"),
                    .Kind = Str(row, "kind"),
                    .Hidden = Lng(row, "hidden") <> 0,
                    .Seq = Lng(row, "seq")}
                list.Add(c) : byId(c.Id) = c
            Next
            For Each c In list
                If c.ParentId.HasValue AndAlso byId.ContainsKey(c.ParentId.Value) Then
                    c.DisplayName = byId(c.ParentId.Value).Name & ":" & c.Name
                Else
                    c.DisplayName = c.Name
                End If
            Next
            ' Parents first, children right after their parent.
            Dim ordered As New List(Of CategoryRec)
            For Each c In list
                If Not c.ParentId.HasValue Then
                    ordered.Add(c)
                    For Each kid In list
                        If kid.ParentId.HasValue AndAlso kid.ParentId.Value = c.Id Then
                            ordered.Add(kid)
                        End If
                    Next
                End If
            Next
            For Each c In list ' orphans, just in case
                If Not ordered.Contains(c) Then ordered.Add(c)
            Next
            Return ordered
        End Function

        Public Function GetCategory(id As Long) As CategoryRec
            For Each c In ListCategories()
                If c.Id = id Then Return c
            Next
            Return Nothing
        End Function

        Public Function FindCategoryByDisplay(display As String) As CategoryRec
            If String.IsNullOrWhiteSpace(display) Then Return Nothing
            Dim want = display.Trim()
            For Each c In ListCategories()
                If String.Equals(c.DisplayName, want,
                                 StringComparison.OrdinalIgnoreCase) Then Return c
            Next
            For Each c In ListCategories()
                If String.Equals(c.Name, want,
                                 StringComparison.OrdinalIgnoreCase) Then Return c
            Next
            Return Nothing
        End Function

        Private Sub CheckCategoryUnique(conn As DbConnection, name As String,
                                        parentId As Long?, excludeId As Long)
            Dim n As Long
            If parentId.HasValue Then
                n = Convert.ToInt64(ScalarOn(conn,
                    "SELECT COUNT(*) FROM categories WHERE parent_id=@p AND name=@n COLLATE NOCASE AND id<>@x",
                    P("p", parentId.Value, "n", name, "x", excludeId)))
            Else
                n = Convert.ToInt64(ScalarOn(conn,
                    "SELECT COUNT(*) FROM categories WHERE parent_id IS NULL AND name=@n COLLATE NOCASE AND id<>@x",
                    P("n", name, "x", excludeId)))
            End If
            If n > 0 Then
                Throw New InvalidOperationException(
                    "A category named '" & name & "' already exists there.")
            End If
        End Sub

        Public Function AddCategory(name As String, parentId As Long?,
                                    kind As String) As Long
            If name.Trim() = "" Then Throw New ArgumentException("Category name is required.")
            If kind <> "income" AndAlso kind <> "expense" Then
                Throw New ArgumentException("Category kind must be income or expense.")
            End If
            Dim newId As Long = 0
            InTransaction(Sub(conn)
                CheckCategoryUnique(conn, name.Trim(), parentId, -1)
                ExecOn(conn,
                    "INSERT INTO categories(name,parent_id,kind,seq) VALUES(@n,@p,@k,(SELECT COALESCE(MAX(seq),0)+1 FROM categories))",
                    P("n", name.Trim(), "p", ObjN(parentId), "k", kind))
                newId = Convert.ToInt64(ScalarOn(conn, "SELECT last_insert_rowid()"))
            End Sub)
            Return newId
        End Function

        Public Sub UpdateCategory(c As CategoryRec)
            If c.Name.Trim() = "" Then Throw New ArgumentException("Category name is required.")
            If c.ParentId.HasValue AndAlso c.ParentId.Value = c.Id Then
                Throw New ArgumentException("A category cannot be its own parent.")
            End If
            InTransaction(Sub(conn)
                CheckCategoryUnique(conn, c.Name.Trim(), c.ParentId, c.Id)
                ExecOn(conn,
                    "UPDATE categories SET name=@n,parent_id=@p,kind=@k,hidden=@h WHERE id=@id",
                    P("n", c.Name.Trim(), "p", ObjN(c.ParentId), "k", c.Kind,
                      "h", If(c.Hidden, 1, 0), "id", c.Id))
            End Sub)
        End Sub

        Public Sub DeleteCategory(id As Long)
            Dim kids = Convert.ToInt64(Scalar(
                "SELECT COUNT(*) FROM categories WHERE parent_id=@id", P("id", id)))
            If kids > 0 Then
                Throw New InvalidOperationException(
                    "Category has subcategories; delete or move them first.")
            End If
            Dim used = Convert.ToInt64(Scalar(
                "SELECT (SELECT COUNT(*) FROM transactions WHERE category_id=@id)+" &
                "(SELECT COUNT(*) FROM splits WHERE category_id=@id)", P("id", id)))
            If used > 0 Then
                Throw New InvalidOperationException(
                    "Category is used by " & used & " entries; hide it instead of deleting.")
            End If
            Exec("DELETE FROM budgets WHERE category_id=@id", P("id", id))
            Exec("UPDATE payees SET last_category_id=NULL WHERE last_category_id=@id", P("id", id))
            Exec("UPDATE scheduled SET category_id=NULL WHERE category_id=@id", P("id", id))
            Exec("DELETE FROM categories WHERE id=@id", P("id", id))
        End Sub

        ' ---- payees --------------------------------------------------

        Public Function ListPayees() As List(Of PayeeRec)
            Dim list As New List(Of PayeeRec)
            For Each row As DataRow In Query(
                    "SELECT * FROM payees ORDER BY name COLLATE NOCASE").Rows
                list.Add(New PayeeRec With {
                    .Id = Lng(row, "id"), .Name = Str(row, "name"),
                    .LastCategoryId = LngN(row, "last_category_id")})
            Next
            Return list
        End Function

        ' Upsert by name (case-insensitive match keeps first spelling);
        ' remember last category when one is given. Returns payee id,
        ' or Nothing for a blank name.
        Private Function UpsertPayeeOn(conn As DbConnection, name As String,
                                       categoryId As Long?) As Long?
            If String.IsNullOrWhiteSpace(name) Then Return Nothing
            Dim trimmed = name.Trim()
            Dim existing = ScalarOn(conn,
                "SELECT id FROM payees WHERE name=@n COLLATE NOCASE", P("n", trimmed))
            If existing Is Nothing Then
                ExecOn(conn,
                    "INSERT INTO payees(name,last_category_id) VALUES(@n,@c)",
                    P("n", trimmed, "c", ObjN(categoryId)))
                Return Convert.ToInt64(ScalarOn(conn, "SELECT last_insert_rowid()"))
            End If
            Dim id = Convert.ToInt64(existing)
            If categoryId.HasValue Then
                ExecOn(conn, "UPDATE payees SET last_category_id=@c WHERE id=@id",
                       P("c", categoryId.Value, "id", id))
            End If
            Return id
        End Function

        Public Function SuggestedCategoryForPayee(name As String) As Long?
            If String.IsNullOrWhiteSpace(name) Then Return Nothing
            Dim v = Scalar("SELECT last_category_id FROM payees WHERE name=@n COLLATE NOCASE",
                           P("n", name.Trim()))
            If v Is Nothing Then Return Nothing
            Return Convert.ToInt64(v)
        End Function

        ' ---- transactions --------------------------------------------

        Private Function ReadTransactions(sql As String,
                Optional params As IDictionary(Of String, Object) = Nothing) As List(Of TransactionRec)
            Dim catNames As New Dictionary(Of Long, String)
            For Each c In ListCategories() : catNames(c.Id) = c.DisplayName : Next
            Dim acctNames As New Dictionary(Of Long, String)
            For Each a In ListAccounts() : acctNames(a.Id) = a.Name : Next
            Dim list As New List(Of TransactionRec)
            For Each row As DataRow In Query(sql, params).Rows
                Dim t As New TransactionRec With {
                    .Id = Lng(row, "id"), .AccountId = Lng(row, "account_id"),
                    .[Date] = Str(row, "date"), .PayeeId = LngN(row, "payee_id"),
                    .Payee = Str(row, "payee"),
                    .CategoryId = LngN(row, "category_id"),
                    .Memo = Str(row, "memo"),
                    .AmountCents = Lng(row, "amount_cents"),
                    .CheckNumber = Str(row, "check_number"),
                    .Status = Str(row, "status"),
                    .TransferId = Str(row, "transfer_id"),
                    .TransferAccountId = LngN(row, "transfer_account_id"),
                    .ImportKey = Str(row, "import_key")}
                If t.CategoryId.HasValue AndAlso catNames.ContainsKey(t.CategoryId.Value) Then
                    t.CategoryName = catNames(t.CategoryId.Value)
                End If
                If t.TransferAccountId.HasValue AndAlso
                   acctNames.ContainsKey(t.TransferAccountId.Value) Then
                    t.TransferAccountName = acctNames(t.TransferAccountId.Value)
                End If
                list.Add(t)
            Next
            ' Attach splits in one query.
            If list.Count > 0 Then
                Dim byId As New Dictionary(Of Long, TransactionRec)
                For Each t In list : byId(t.Id) = t : Next
                For Each row As DataRow In Query(
                        "SELECT * FROM splits ORDER BY transaction_id, id").Rows
                    Dim tid = Lng(row, "transaction_id")
                    If byId.ContainsKey(tid) Then
                        Dim s As New SplitRec With {
                            .Id = Lng(row, "id"), .TransactionId = tid,
                            .CategoryId = LngN(row, "category_id"),
                            .Memo = Str(row, "memo"),
                            .AmountCents = Lng(row, "amount_cents")}
                        If s.CategoryId.HasValue AndAlso
                           catNames.ContainsKey(s.CategoryId.Value) Then
                            s.CategoryName = catNames(s.CategoryId.Value)
                        End If
                        byId(tid).Splits.Add(s)
                    End If
                Next
            End If
            Return list
        End Function

        ' Register for one account, date/id order, running balance
        ' from the opening balance. Optional text filter matches
        ' payee/memo/check/category (running balance still computed
        ' over the full register, then filtered for display).
        Public Function Register(accountId As Long,
                Optional filter As String = "") As List(Of TransactionRec)
            Dim a = GetAccount(accountId)
            If a Is Nothing Then Throw New ArgumentException("No such account.")
            Dim all = ReadTransactions(
                "SELECT * FROM transactions WHERE account_id=@id ORDER BY date, id",
                P("id", accountId))
            Dim running = a.OpeningCents
            For Each t In all
                running += t.AmountCents
                t.RunningCents = running
            Next
            If String.IsNullOrWhiteSpace(filter) Then Return all
            Dim f = filter.Trim().ToLowerInvariant()
            Dim result As New List(Of TransactionRec)
            For Each t In all
                If t.Payee.ToLowerInvariant().Contains(f) OrElse
                   t.Memo.ToLowerInvariant().Contains(f) OrElse
                   t.CheckNumber.ToLowerInvariant().Contains(f) OrElse
                   t.CategoryName.ToLowerInvariant().Contains(f) OrElse
                   t.Date.Contains(f) Then
                    result.Add(t)
                End If
            Next
            Return result
        End Function

        Public Function GetTransaction(id As Long) As TransactionRec
            Dim list = ReadTransactions(
                "SELECT * FROM transactions WHERE id=@id", P("id", id))
            If list.Count = 0 Then Return Nothing
            Return list(0)
        End Function

        Private Shared Sub ValidateTransaction(t As TransactionRec)
            If Not IsValidIsoDate(t.Date) Then
                Throw New ArgumentException("Date must be YYYY-MM-DD.")
            End If
            If t.Status <> "" AndAlso t.Status <> "C" AndAlso t.Status <> "R" Then
                Throw New ArgumentException("Status must be blank, C or R.")
            End If
            If t.Splits.Count > 0 Then
                Dim sum As Long = 0
                For Each s In t.Splits : sum += s.AmountCents : Next
                If sum <> t.AmountCents Then
                    Throw New ArgumentException(
                        "Splits add up to " & FormatCents(sum) &
                        " but the transaction is " & FormatCents(t.AmountCents) & ".")
                End If
            End If
        End Sub

        Private Function InsertTransactionOn(conn As DbConnection,
                                             t As TransactionRec) As Long
            Dim categoryId = t.CategoryId
            If t.Splits.Count > 0 Then categoryId = Nothing
            Dim payeeId = UpsertPayeeOn(conn, t.Payee,
                                        If(t.Splits.Count > 0, Nothing, categoryId))
            ExecOn(conn,
                "INSERT INTO transactions(account_id,date,payee_id,payee,category_id,memo,amount_cents,check_number,status,transfer_id,transfer_account_id,import_key) " &
                "VALUES(@a,@d,@pid,@pay,@cat,@memo,@amt,@chk,@st,@tid,@ta,@ik)",
                P("a", t.AccountId, "d", t.Date, "pid", ObjN(payeeId),
                  "pay", ObjS(If(t.Payee, "").Trim()), "cat", ObjN(categoryId),
                  "memo", ObjS(t.Memo), "amt", t.AmountCents,
                  "chk", ObjS(t.CheckNumber), "st", t.Status,
                  "tid", ObjS(t.TransferId), "ta", ObjN(t.TransferAccountId),
                  "ik", ObjS(t.ImportKey)))
            Dim id = Convert.ToInt64(ScalarOn(conn, "SELECT last_insert_rowid()"))
            For Each s In t.Splits
                ExecOn(conn,
                    "INSERT INTO splits(transaction_id,category_id,memo,amount_cents) VALUES(@t,@c,@m,@a)",
                    P("t", id, "c", ObjN(s.CategoryId), "m", ObjS(s.Memo),
                      "a", s.AmountCents))
            Next
            Return id
        End Function

        Public Function AddTransaction(t As TransactionRec) As Long
            ValidateTransaction(t)
            If t.IsTransfer Then
                Throw New ArgumentException("Use AddTransfer for transfers.")
            End If
            Dim id As Long = 0
            InTransaction(Sub(conn) id = InsertTransactionOn(conn, t))
            Return id
        End Function

        ' Edit a plain transaction (splits replaced wholesale). If the
        ' row is one side of a transfer, amount/date/memo mirror to
        ' the other side; category/splits are not allowed there.
        Public Sub UpdateTransaction(t As TransactionRec)
            ValidateTransaction(t)
            Dim existing = GetTransaction(t.Id)
            If existing Is Nothing Then Throw New ArgumentException("No such transaction.")
            InTransaction(Sub(conn)
                If existing.IsTransfer Then
                    If t.Splits.Count > 0 Then
                        Throw New ArgumentException("Transfers cannot have splits.")
                    End If
                    ExecOn(conn,
                        "UPDATE transactions SET date=@d,payee=@pay,memo=@memo,amount_cents=@amt,check_number=@chk,status=@st WHERE id=@id",
                        P("d", t.Date, "pay", ObjS(If(t.Payee, "").Trim()),
                          "memo", ObjS(t.Memo), "amt", t.AmountCents,
                          "chk", ObjS(t.CheckNumber), "st", t.Status, "id", t.Id))
                    ExecOn(conn,
                        "UPDATE transactions SET date=@d,memo=@memo,amount_cents=@amt WHERE transfer_id=@tid AND id<>@id",
                        P("d", t.Date, "memo", ObjS(t.Memo),
                          "amt", -t.AmountCents, "tid", existing.TransferId,
                          "id", t.Id))
                Else
                    Dim categoryId = t.CategoryId
                    If t.Splits.Count > 0 Then categoryId = Nothing
                    Dim payeeId = UpsertPayeeOn(conn, t.Payee,
                        If(t.Splits.Count > 0, Nothing, categoryId))
                    ExecOn(conn,
                        "UPDATE transactions SET account_id=@a,date=@d,payee_id=@pid,payee=@pay,category_id=@cat,memo=@memo,amount_cents=@amt,check_number=@chk,status=@st WHERE id=@id",
                        P("a", t.AccountId, "d", t.Date, "pid", ObjN(payeeId),
                          "pay", ObjS(If(t.Payee, "").Trim()),
                          "cat", ObjN(categoryId), "memo", ObjS(t.Memo),
                          "amt", t.AmountCents, "chk", ObjS(t.CheckNumber),
                          "st", t.Status, "id", t.Id))
                    ExecOn(conn, "DELETE FROM splits WHERE transaction_id=@id",
                           P("id", t.Id))
                    For Each s In t.Splits
                        ExecOn(conn,
                            "INSERT INTO splits(transaction_id,category_id,memo,amount_cents) VALUES(@t,@c,@m,@a)",
                            P("t", t.Id, "c", ObjN(s.CategoryId),
                              "m", ObjS(s.Memo), "a", s.AmountCents))
                    Next
                End If
            End Sub)
        End Sub

        ' Delete a transaction; a transfer side deletes both sides.
        Public Sub DeleteTransaction(id As Long)
            Dim existing = GetTransaction(id)
            If existing Is Nothing Then Return
            If existing.IsTransfer Then
                Exec("DELETE FROM transactions WHERE transfer_id=@tid",
                     P("tid", existing.TransferId))
            Else
                Exec("DELETE FROM transactions WHERE id=@id", P("id", id))
            End If
        End Sub

        Public Sub SetTransactionStatus(id As Long, status As String)
            If status <> "" AndAlso status <> "C" AndAlso status <> "R" Then
                Throw New ArgumentException("Status must be blank, C or R.")
            End If
            Exec("UPDATE transactions SET status=@s WHERE id=@id",
                 P("s", status, "id", id))
        End Sub

        ' Create a transfer pair. amountCents is the (positive) amount
        ' moved from fromAccountId to toAccountId. Returns transfer_id.
        Public Function AddTransfer(fromAccountId As Long, toAccountId As Long,
                                    [date] As String, amountCents As Long,
                                    memo As String,
                                    Optional status As String = "") As String
            If fromAccountId = toAccountId Then
                Throw New ArgumentException("Transfer needs two different accounts.")
            End If
            If amountCents <= 0 Then
                Throw New ArgumentException("Transfer amount must be positive.")
            End If
            If Not IsValidIsoDate([date]) Then
                Throw New ArgumentException("Date must be YYYY-MM-DD.")
            End If
            Dim fromAcct = GetAccount(fromAccountId)
            Dim toAcct = GetAccount(toAccountId)
            If fromAcct Is Nothing OrElse toAcct Is Nothing Then
                Throw New ArgumentException("No such account.")
            End If
            Dim tid = Guid.NewGuid().ToString("N")
            InTransaction(Sub(conn)
                InsertTransactionOn(conn, New TransactionRec With {
                    .AccountId = fromAccountId, .[Date] = [date],
                    .Payee = "Transfer to " & toAcct.Name,
                    .Memo = memo, .AmountCents = -amountCents,
                    .Status = status, .TransferId = tid,
                    .TransferAccountId = toAccountId})
                InsertTransactionOn(conn, New TransactionRec With {
                    .AccountId = toAccountId, .[Date] = [date],
                    .Payee = "Transfer from " & fromAcct.Name,
                    .Memo = memo, .AmountCents = amountCents,
                    .Status = status, .TransferId = tid,
                    .TransferAccountId = fromAccountId})
            End Sub)
            Return tid
        End Function

        ' ---- scheduled -----------------------------------------------

        Public Function ListScheduled(Optional activeOnly As Boolean = False) As List(Of ScheduledRec)
            Dim sql = "SELECT s.*, a.name AS account_name, c.name AS cat_name, " &
                      "p.name AS parent_name FROM scheduled s " &
                      "LEFT JOIN accounts a ON a.id=s.account_id " &
                      "LEFT JOIN categories c ON c.id=s.category_id " &
                      "LEFT JOIN categories p ON p.id=c.parent_id"
            If activeOnly Then sql &= " WHERE s.active=1"
            sql &= " ORDER BY s.next_date, s.name"
            Dim today = Iso(DateTime.Today)
            Dim list As New List(Of ScheduledRec)
            For Each row As DataRow In Query(sql).Rows
                Dim catName = Str(row, "cat_name")
                If Str(row, "parent_name") <> "" Then
                    catName = Str(row, "parent_name") & ":" & catName
                End If
                Dim r As New ScheduledRec With {
                    .Id = Lng(row, "id"), .Name = Str(row, "name"),
                    .AccountId = Lng(row, "account_id"),
                    .AccountName = Str(row, "account_name"),
                    .Payee = Str(row, "payee"),
                    .CategoryId = LngN(row, "category_id"),
                    .CategoryName = catName,
                    .AmountCents = Lng(row, "amount_cents"),
                    .Memo = Str(row, "memo"),
                    .Frequency = Str(row, "frequency"),
                    .NextDate = Str(row, "next_date"),
                    .EndDate = Str(row, "end_date"),
                    .Active = Lng(row, "active") <> 0}
                r.Overdue = r.Active AndAlso r.NextDate < today
                list.Add(r)
            Next
            Return list
        End Function

        Private Shared Sub ValidateScheduled(s As ScheduledRec)
            If s.Name.Trim() = "" Then Throw New ArgumentException("Name is required.")
            If Array.IndexOf(Frequencies, s.Frequency) < 0 Then
                Throw New ArgumentException("Unknown frequency: " & s.Frequency)
            End If
            If Not IsValidIsoDate(s.NextDate) Then
                Throw New ArgumentException("Next date must be YYYY-MM-DD.")
            End If
            If s.EndDate <> "" AndAlso Not IsValidIsoDate(s.EndDate) Then
                Throw New ArgumentException("End date must be YYYY-MM-DD or blank.")
            End If
        End Sub

        Public Function AddScheduled(s As ScheduledRec) As Long
            ValidateScheduled(s)
            Exec("INSERT INTO scheduled(name,account_id,payee,category_id,amount_cents,memo,frequency,next_date,end_date,active) " &
                 "VALUES(@n,@a,@pay,@cat,@amt,@memo,@f,@next,@end,@act)",
                 P("n", s.Name.Trim(), "a", s.AccountId, "pay", ObjS(s.Payee),
                   "cat", ObjN(s.CategoryId), "amt", s.AmountCents,
                   "memo", ObjS(s.Memo), "f", s.Frequency, "next", s.NextDate,
                   "end", ObjS(s.EndDate), "act", If(s.Active, 1, 0)))
            Return Convert.ToInt64(Scalar("SELECT last_insert_rowid()"))
        End Function

        Public Sub UpdateScheduled(s As ScheduledRec)
            ValidateScheduled(s)
            Exec("UPDATE scheduled SET name=@n,account_id=@a,payee=@pay,category_id=@cat," &
                 "amount_cents=@amt,memo=@memo,frequency=@f,next_date=@next,end_date=@end,active=@act WHERE id=@id",
                 P("n", s.Name.Trim(), "a", s.AccountId, "pay", ObjS(s.Payee),
                   "cat", ObjN(s.CategoryId), "amt", s.AmountCents,
                   "memo", ObjS(s.Memo), "f", s.Frequency, "next", s.NextDate,
                   "end", ObjS(s.EndDate), "act", If(s.Active, 1, 0), "id", s.Id))
        End Sub

        Public Sub DeleteScheduled(id As Long)
            Exec("DELETE FROM scheduled WHERE id=@id", P("id", id))
        End Sub

        Private Function GetScheduled(id As Long) As ScheduledRec
            For Each s In ListScheduled()
                If s.Id = id Then Return s
            Next
            Return Nothing
        End Function

        ' Advance next_date one occurrence; deactivate past end_date.
        Private Sub AdvanceScheduledOn(conn As DbConnection, s As ScheduledRec)
            Dim nxt = Iso(AdvanceDate(ParseDate(s.NextDate), s.Frequency))
            Dim active = s.Active
            If s.EndDate <> "" AndAlso nxt > s.EndDate Then active = False
            ExecOn(conn, "UPDATE scheduled SET next_date=@n, active=@a WHERE id=@id",
                   P("n", nxt, "a", If(active, 1, 0), "id", s.Id))
        End Sub

        ' Enter: create the transaction dated next_date, then advance.
        ' Returns the new transaction id.
        Public Function EnterScheduled(id As Long) As Long
            Dim s = GetScheduled(id)
            If s Is Nothing Then Throw New ArgumentException("No such scheduled item.")
            Dim txId As Long = 0
            InTransaction(Sub(conn)
                txId = InsertTransactionOn(conn, New TransactionRec With {
                    .AccountId = s.AccountId, .[Date] = s.NextDate,
                    .Payee = If(s.Payee <> "", s.Payee, s.Name),
                    .CategoryId = s.CategoryId, .Memo = s.Memo,
                    .AmountCents = s.AmountCents})
                AdvanceScheduledOn(conn, s)
            End Sub)
            Return txId
        End Function

        Public Sub SkipScheduled(id As Long)
            Dim s = GetScheduled(id)
            If s Is Nothing Then Throw New ArgumentException("No such scheduled item.")
            InTransaction(Sub(conn) AdvanceScheduledOn(conn, s))
        End Sub

        ' Active items due within the next 7 days (overdue included,
        ' flagged). todayIso is injectable for tests.
        Public Function DueList(Optional todayIso As String = "") As List(Of ScheduledRec)
            Dim today = If(todayIso = "", DateTime.Today, ParseDate(todayIso))
            Dim limit = Iso(today.AddDays(7))
            Dim result As New List(Of ScheduledRec)
            For Each s In ListScheduled(True)
                If s.NextDate <= limit Then
                    s.Overdue = s.NextDate < Iso(today)
                    result.Add(s)
                End If
            Next
            Return result
        End Function

        ' Current balance plus scheduled occurrences from each item's
        ' next_date through today+days, expanded by frequency.
        ' accountId = Nothing means all accounts (net worth forecast).
        Public Function Forecast(accountId As Long?, days As Integer,
                Optional todayIso As String = "") As Long
            Dim today = If(todayIso = "", DateTime.Today, ParseDate(todayIso))
            Dim limit = today.AddDays(days)
            Dim total As Long
            If accountId.HasValue Then
                total = AccountBalance(accountId.Value)
            Else
                total = NetWorth()
            End If
            For Each s In ListScheduled(True)
                If accountId.HasValue AndAlso s.AccountId <> accountId.Value Then
                    Continue For
                End If
                Dim d = ParseDate(s.NextDate)
                Dim guard = 0
                While d <= limit AndAlso guard < 10000
                    If s.EndDate = "" OrElse Iso(d) <= s.EndDate Then
                        total += s.AmountCents
                    End If
                    d = AdvanceDate(d, s.Frequency)
                    guard += 1
                End While
            Next
            Return total
        End Function

        ' ---- budgets ---------------------------------------------------

        Public Sub SetBudget(categoryId As Long, month As String,
                             amountCents As Long)
            If month <> "" AndAlso
               Not (month.Length = 7 AndAlso month(4) = "-"c) Then
                Throw New ArgumentException("Budget month must be YYYY-MM or blank.")
            End If
            Exec("INSERT INTO budgets(category_id,month,amount_cents) VALUES(@c,@m,@a) " &
                 "ON CONFLICT(category_id,month) DO UPDATE SET amount_cents=@a",
                 P("c", categoryId, "m", month, "a", amountCents))
        End Sub

        Public Sub DeleteBudget(categoryId As Long, month As String)
            Exec("DELETE FROM budgets WHERE category_id=@c AND month=@m",
                 P("c", categoryId, "m", month))
        End Sub

        ' Planned (month override else default) vs actual for a month.
        ' Actual expense = -(sum of negative amounts in the category
        ' incl. splits, transfers excluded); actual income = sum of
        ' positive amounts. Parent categories roll up their children
        ' when the budget is set on the parent.
        Public Function BudgetVsActual(month As String) As List(Of BudgetRow)
            Dim fromDate = MonthStart(month)
            Dim toDate = MonthEnd(month)
            ' Actuals per category id (signed), splits included.
            Dim actual As New Dictionary(Of Long, Long)
            Dim sql =
"SELECT category_id AS cid, SUM(amount_cents) AS total FROM (
   SELECT category_id, amount_cents FROM transactions
     WHERE transfer_id IS NULL AND category_id IS NOT NULL
       AND date>=@f AND date<=@t
       AND id NOT IN (SELECT transaction_id FROM splits)
   UNION ALL
   SELECT s.category_id, s.amount_cents FROM splits s
     JOIN transactions t ON t.id=s.transaction_id
     WHERE t.transfer_id IS NULL AND s.category_id IS NOT NULL
       AND t.date>=@f AND t.date<=@t
 ) GROUP BY category_id"
            For Each row As DataRow In Query(sql, P("f", fromDate, "t", toDate)).Rows
                actual(Lng(row, "cid")) = Lng(row, "total")
            Next
            Dim cats = ListCategories()
            Dim children As New Dictionary(Of Long, List(Of Long))
            For Each c In cats
                If c.ParentId.HasValue Then
                    If Not children.ContainsKey(c.ParentId.Value) Then
                        children(c.ParentId.Value) = New List(Of Long)
                    End If
                    children(c.ParentId.Value).Add(c.Id)
                End If
            Next
            ' Planned per category: default then override wins.
            Dim planned As New Dictionary(Of Long, Long)
            Dim overrideIds As New HashSet(Of Long)
            For Each row As DataRow In Query(
                    "SELECT * FROM budgets WHERE month='' OR month=@m ORDER BY month",
                    P("m", month)).Rows
                planned(Lng(row, "category_id")) = Lng(row, "amount_cents")
                If Str(row, "month") = month Then
                    overrideIds.Add(Lng(row, "category_id"))
                End If
            Next
            Dim result As New List(Of BudgetRow)
            For Each c In cats
                If Not planned.ContainsKey(c.Id) Then Continue For
                Dim signed As Long = 0
                If actual.ContainsKey(c.Id) Then signed += actual(c.Id)
                If children.ContainsKey(c.Id) Then
                    For Each kid In children(c.Id)
                        If actual.ContainsKey(kid) Then signed += actual(kid)
                    Next
                End If
                Dim actualCents = If(c.Kind = "expense", -signed, signed)
                result.Add(New BudgetRow With {
                    .CategoryId = c.Id, .CategoryName = c.DisplayName,
                    .Kind = c.Kind, .PlannedCents = planned(c.Id),
                    .ActualCents = actualCents,
                    .HasOverride = overrideIds.Contains(c.Id)})
            Next
            Return result
        End Function

        ' ---- reports ---------------------------------------------------
        ' All category/payee/income-expense reports exclude transfers
        ' and count split amounts under their split categories.

        Private Const CategoryAmountsSql As String =
"SELECT category_id AS cid, amount_cents FROM transactions
   WHERE transfer_id IS NULL AND category_id IS NOT NULL
     AND date>=@f AND date<=@t
     AND id NOT IN (SELECT transaction_id FROM splits)
 UNION ALL
 SELECT s.category_id, s.amount_cents FROM splits s
   JOIN transactions t ON t.id=s.transaction_id
   WHERE t.transfer_id IS NULL AND s.category_id IS NOT NULL
     AND t.date>=@f AND t.date<=@t"

        ' Spending by category: expense categories, amount = positive
        ' number spent. rollup folds children into their parent.
        Public Function SpendingByCategory(fromDate As String, toDate As String,
                Optional rollup As Boolean = False) As List(Of ReportRow)
            Dim cats = ListCategories()
            Dim byId As New Dictionary(Of Long, CategoryRec)
            For Each c In cats : byId(c.Id) = c : Next
            Dim totals As New Dictionary(Of String, ReportRow)
            Dim sql = "SELECT cid, SUM(amount_cents) AS total, COUNT(*) AS n FROM (" &
                      CategoryAmountsSql & ") GROUP BY cid"
            For Each row As DataRow In Query(sql, P("f", fromDate, "t", toDate)).Rows
                Dim cid = Lng(row, "cid")
                If Not byId.ContainsKey(cid) Then Continue For
                Dim cat = byId(cid)
                If cat.Kind <> "expense" Then Continue For
                Dim label = cat.DisplayName
                If rollup AndAlso cat.ParentId.HasValue AndAlso
                   byId.ContainsKey(cat.ParentId.Value) Then
                    label = byId(cat.ParentId.Value).Name
                End If
                If Not totals.ContainsKey(label) Then
                    totals(label) = New ReportRow With {.Label = label}
                End If
                totals(label).AmountCents += -Lng(row, "total")
                totals(label).Count += Lng(row, "n")
            Next
            Dim result As New List(Of ReportRow)(totals.Values)
            result.Sort(Function(x, y) y.AmountCents.CompareTo(x.AmountCents))
            Return result
        End Function

        Public Function IncomeByCategory(fromDate As String,
                                         toDate As String) As List(Of ReportRow)
            Dim cats = ListCategories()
            Dim byId As New Dictionary(Of Long, CategoryRec)
            For Each c In cats : byId(c.Id) = c : Next
            Dim result As New List(Of ReportRow)
            Dim sql = "SELECT cid, SUM(amount_cents) AS total, COUNT(*) AS n FROM (" &
                      CategoryAmountsSql & ") GROUP BY cid"
            For Each row As DataRow In Query(sql, P("f", fromDate, "t", toDate)).Rows
                Dim cid = Lng(row, "cid")
                If Not byId.ContainsKey(cid) Then Continue For
                If byId(cid).Kind <> "income" Then Continue For
                result.Add(New ReportRow With {
                    .Label = byId(cid).DisplayName,
                    .AmountCents = Lng(row, "total"), .Count = Lng(row, "n")})
            Next
            result.Sort(Function(x, y) y.AmountCents.CompareTo(x.AmountCents))
            Return result
        End Function

        ' Net by payee (transfers excluded), biggest first by size.
        Public Function ByPayee(fromDate As String,
                                toDate As String) As List(Of ReportRow)
            Dim result As New List(Of ReportRow)
            Dim sql = "SELECT COALESCE(NULLIF(payee,''),'(no payee)') AS label, " &
                      "SUM(amount_cents) AS total, COUNT(*) AS n FROM transactions " &
                      "WHERE transfer_id IS NULL AND date>=@f AND date<=@t " &
                      "GROUP BY label"
            For Each row As DataRow In Query(sql, P("f", fromDate, "t", toDate)).Rows
                result.Add(New ReportRow With {
                    .Label = Str(row, "label"),
                    .AmountCents = Lng(row, "total"), .Count = Lng(row, "n")})
            Next
            result.Sort(Function(x, y) Math.Abs(y.AmountCents).CompareTo(
                                            Math.Abs(x.AmountCents)))
            Return result
        End Function

        ' Income vs expenses per month in range. Income = positive
        ' amounts in income categories (or uncategorized positives);
        ' expenses = negative amounts (shown positive). Split-aware
        ' for categorized rows; uncategorized non-split rows count by
        ' sign. Transfers excluded.
        Public Function IncomeVsExpensesByMonth(fromDate As String,
                                                toDate As String) As List(Of MonthRow)
            Dim cats = ListCategories()
            Dim kindOf As New Dictionary(Of Long, String)
            For Each c In cats : kindOf(c.Id) = c.Kind : Next
            Dim months As New SortedDictionary(Of String, MonthRow)
            Dim sql =
"SELECT substr(date,1,7) AS m, category_id AS cid, amount_cents FROM transactions
   WHERE transfer_id IS NULL AND date>=@f AND date<=@t
     AND id NOT IN (SELECT transaction_id FROM splits)
 UNION ALL
 SELECT substr(t.date,1,7), s.category_id, s.amount_cents FROM splits s
   JOIN transactions t ON t.id=s.transaction_id
   WHERE t.transfer_id IS NULL AND t.date>=@f AND t.date<=@t"
            For Each row As DataRow In Query(sql, P("f", fromDate, "t", toDate)).Rows
                Dim m = Str(row, "m")
                If Not months.ContainsKey(m) Then
                    months(m) = New MonthRow With {.Month = m}
                End If
                Dim cid = LngN(row, "cid")
                Dim amt = Lng(row, "amount_cents")
                Dim kind = ""
                If cid.HasValue AndAlso kindOf.ContainsKey(cid.Value) Then
                    kind = kindOf(cid.Value)
                End If
                If kind = "income" OrElse (kind = "" AndAlso amt > 0) Then
                    months(m).IncomeCents += amt
                ElseIf kind = "expense" OrElse (kind = "" AndAlso amt < 0) Then
                    months(m).ExpenseCents += -amt
                End If
            Next
            Dim result As New List(Of MonthRow)
            For Each mr In months.Values
                mr.NetCents = mr.IncomeCents - mr.ExpenseCents
                result.Add(mr)
            Next
            Return result
        End Function

        ' Net worth at each month end from the first data month (or
        ' fromMonth) through toMonth, computed from opening balances
        ' and transactions. Labels are YYYY-MM.
        Public Function NetWorthByMonth(Optional fromMonth As String = "",
                Optional toMonth As String = "") As List(Of ReportRow)
            Dim firstTx = Scalar("SELECT MIN(date) FROM transactions")
            Dim startMonth As String
            If fromMonth <> "" Then
                startMonth = fromMonth
            ElseIf firstTx IsNot Nothing Then
                startMonth = CStr(firstTx).Substring(0, 7)
            Else
                startMonth = IsoMonth(DateTime.Today)
            End If
            Dim endMonth = If(toMonth <> "", toMonth, IsoMonth(DateTime.Today))
            Dim result As New List(Of ReportRow)
            Dim cursor = ParseDate(startMonth & "-01")
            Dim last = ParseDate(endMonth & "-01")
            Dim guard = 0
            While cursor <= last AndAlso guard < 1200
                Dim m = IsoMonth(cursor)
                result.Add(New ReportRow With {
                    .Label = m, .AmountCents = NetWorth(MonthEnd(m))})
                cursor = AddMonthsClamped(cursor, 1)
                guard += 1
            End While
            Return result
        End Function

        ' Text + CSV renderings shared by GUI preview/print/export
        ' and the --report headless flag.
        Public Shared Function ReportToText(title As String,
                rows As IList(Of ReportRow), totalLabel As String) As String
            Dim sb As New StringBuilder()
            sb.AppendLine(title)
            sb.AppendLine(New String("-"c, Math.Max(10, title.Length)))
            Dim total As Long = 0
            For Each r In rows
                sb.AppendLine(r.Label.PadRight(38) &
                              FormatCents(r.AmountCents).PadLeft(14) &
                              If(r.Count > 0, "   (" & r.Count & ")", ""))
                total += r.AmountCents
            Next
            sb.AppendLine(New String("-"c, 52))
            sb.AppendLine(totalLabel.PadRight(38) &
                          FormatCents(total).PadLeft(14))
            Return sb.ToString()
        End Function

        Public Shared Function ReportToCsv(rows As IList(Of ReportRow)) As String
            Dim sb As New StringBuilder()
            sb.AppendLine("Label,Amount,Count")
            For Each r In rows
                sb.AppendLine(CsvEscape(r.Label) & "," &
                    (r.AmountCents / 100D).ToString("0.00",
                        CultureInfo.InvariantCulture) & "," & r.Count)
            Next
            Return sb.ToString()
        End Function

        Public Function BuildReport(reportType As String, fromDate As String,
                                    toDate As String,
                                    Optional rollup As Boolean = False) As List(Of ReportRow)
            Select Case reportType
                Case "spending" : Return SpendingByCategory(fromDate, toDate, rollup)
                Case "income" : Return IncomeByCategory(fromDate, toDate)
                Case "payee" : Return ByPayee(fromDate, toDate)
                Case "networth"
                    Return NetWorthByMonth(fromDate.Substring(0, 7),
                                           toDate.Substring(0, 7))
                Case "income-vs-expenses"
                    Dim rows As New List(Of ReportRow)
                    For Each m In IncomeVsExpensesByMonth(fromDate, toDate)
                        rows.Add(New ReportRow With {
                            .Label = m.Month & " income",
                            .AmountCents = m.IncomeCents})
                        rows.Add(New ReportRow With {
                            .Label = m.Month & " expenses",
                            .AmountCents = -m.ExpenseCents})
                        rows.Add(New ReportRow With {
                            .Label = m.Month & " net",
                            .AmountCents = m.NetCents})
                    Next
                    Return rows
                Case Else
                    Throw New ArgumentException("Unknown report: " & reportType)
            End Select
        End Function

        ' ---- reconcile -------------------------------------------------

        Public Function ReconcileCheck(accountId As Long, statementDate As String,
                                       statementCents As Long) As ReconcileResult
            Dim a = GetAccount(accountId)
            If a Is Nothing Then Throw New ArgumentException("No such account.")
            Dim cleared = a.OpeningCents
            Dim v = Scalar("SELECT COALESCE(SUM(amount_cents),0) FROM transactions " &
                           "WHERE account_id=@id AND status IN ('C','R') AND date<=@d",
                           P("id", accountId, "d", statementDate))
            cleared += Convert.ToInt64(v)
            Return New ReconcileResult With {
                .ClearedCents = cleared, .StatementCents = statementCents,
                .DifferenceCents = statementCents - cleared}
        End Function

        ' Mark cleared rows up to the statement date reconciled.
        ' Returns how many rows changed.
        Public Function MarkReconciled(accountId As Long,
                                       statementDate As String) As Integer
            Return Exec("UPDATE transactions SET status='R' WHERE account_id=@id " &
                        "AND status='C' AND date<=@d",
                        P("id", accountId, "d", statementDate))
        End Function

        ' ---- import ------------------------------------------------------

        ' Flag duplicates: same account + import_key (FITID), or same
        ' account + date + amount + normalized payee. Duplicates get
        ' Include=False by default.
        Public Sub FlagDuplicates(accountId As Long,
                                  rows As IList(Of ImportRow))
            Dim keys As New HashSet(Of String)
            Dim sigs As New HashSet(Of String)
            For Each row As DataRow In Query(
                    "SELECT date, amount_cents, payee, import_key FROM transactions WHERE account_id=@id",
                    P("id", accountId)).Rows
                Dim ik = Str(row, "import_key")
                If ik <> "" Then keys.Add(ik)
                sigs.Add(Str(row, "date") & "|" & Lng(row, "amount_cents") &
                         "|" & NormalizePayee(Str(row, "payee")))
            Next
            For Each r In rows
                Dim dup = False
                If r.ImportKey <> "" AndAlso keys.Contains(r.ImportKey) Then dup = True
                Dim sig = r.Date & "|" & r.AmountCents & "|" &
                          NormalizePayee(r.Payee)
                If sigs.Contains(sig) Then dup = True
                r.IsDuplicate = dup
                r.Include = Not dup
            Next
        End Sub

        ' Insert included rows; category name matched to a category
        ' when possible, else the payee's remembered category.
        ' Returns number inserted.
        Public Function CommitImport(accountId As Long,
                                     rows As IList(Of ImportRow)) As Integer
            If GetAccount(accountId) Is Nothing Then
                Throw New ArgumentException(
                    "Pick the account to import into.")
            End If
            Dim inserted = 0
            InTransaction(Sub(conn)
                For Each r In rows
                    If Not r.Include Then Continue For
                    Dim catId As Long? = Nothing
                    If r.CategoryName <> "" Then
                        Dim cat = FindCategoryByDisplay(r.CategoryName)
                        If cat IsNot Nothing Then catId = cat.Id
                    End If
                    If Not catId.HasValue Then
                        catId = SuggestedCategoryForPayee(r.Payee)
                    End If
                    InsertTransactionOn(conn, New TransactionRec With {
                        .AccountId = accountId, .[Date] = r.Date,
                        .Payee = r.Payee, .CategoryId = catId,
                        .Memo = r.Memo, .AmountCents = r.AmountCents,
                        .CheckNumber = r.CheckNumber,
                        .ImportKey = r.ImportKey})
                    inserted += 1
                Next
            End Sub)
            Return inserted
        End Function

        ' ---- demo data ---------------------------------------------------
        ' Fictional sample exercising checking + savings + credit card,
        ' ~3 months of transactions, a split, transfers, scheduled
        ' bills (one overdue on purpose, so Home flags it), budgets,
        ' and a reconciled month. Dates are relative to today.

        Public Sub SeedDemo()
            If ListAccounts().Count > 0 Then
                Throw New InvalidOperationException(
                    "Demo seed needs an empty database.")
            End If
            Dim today = DateTime.Today
            Dim m0 = New DateTime(today.Year, today.Month, 1)
            Dim m1 = AddMonthsClamped(m0, -1)   ' last month
            Dim m2 = AddMonthsClamped(m0, -2)   ' two months ago
            Dim D = Function(m As DateTime, day As Integer) _
                        Iso(New DateTime(m.Year, m.Month,
                            Math.Min(day, DateTime.DaysInMonth(m.Year, m.Month))))

            Dim checking = AddAccount(New AccountRec With {
                .Name = "Everyday Checking", .Type = "checking",
                .Institution = "First Example Bank",
                .OpeningCents = 250000, .OpeningDate = D(m2, 1),
                .Note = "Demo account - fictional"})
            Dim savings = AddAccount(New AccountRec With {
                .Name = "Rainy Day Savings", .Type = "savings",
                .Institution = "First Example Bank",
                .OpeningCents = 500000, .OpeningDate = D(m2, 1)})
            Dim card = AddAccount(New AccountRec With {
                .Name = "Example Visa", .Type = "creditcard",
                .Institution = "Example Card Co",
                .OpeningCents = -32000, .OpeningDate = D(m2, 1),
                .Note = "Balance owed shows negative"})

            Dim Cat = Function(name As String) As Long?
                          Dim c = FindCategoryByDisplay(name)
                          If c Is Nothing Then Return Nothing
                          Return c.Id
                      End Function
            Dim Tx = Sub(acct As Long, [date] As String, payee As String,
                         catName As String, cents As Long, memo As String,
                         status As String)
                         AddTransaction(New TransactionRec With {
                             .AccountId = acct, .[Date] = [date],
                             .Payee = payee, .CategoryId = Cat(catName),
                             .AmountCents = cents, .Memo = memo,
                             .Status = status})
                     End Sub

            ' Two months ago - fully reconciled month on checking.
            Tx(checking, D(m2, 3), "Acme Widgets Payroll", "Salary", 185000, "", "R")
            Tx(checking, D(m2, 5), "Maple Street Landlord", "Housing:Rent/Mortgage", -95000, "Rent", "R")
            Tx(checking, D(m2, 8), "FreshMart", "Food:Groceries", -12345, "", "R")
            Tx(checking, D(m2, 12), "City Utilities", "Housing:Utilities", -8740, "Electric + water", "R")
            Tx(checking, D(m2, 17), "Acme Widgets Payroll", "Salary", 185000, "", "R")
            Tx(checking, D(m2, 20), "Gas-N-Go", "Transportation:Fuel", -4200, "", "R")
            Tx(savings, D(m2, 28), "First Example Bank", "Interest", 1250, "Interest", "R")
            Tx(card, D(m2, 9), "Book Nook", "Entertainment", -3899, "", "R")
            Tx(card, D(m2, 15), "FreshMart", "Food:Groceries", -9610, "", "R")
            AddTransfer(checking, card, D(m2, 25), 32000,
                        "Pay statement balance", "R")

            ' Last month - cleared.
            Tx(checking, D(m1, 3), "Acme Widgets Payroll", "Salary", 185000, "", "C")
            Tx(checking, D(m1, 5), "Maple Street Landlord", "Housing:Rent/Mortgage", -95000, "Rent", "C")
            ' Split: one store trip, groceries + household shopping.
            AddTransaction(New TransactionRec With {
                .AccountId = checking, .[Date] = D(m1, 10),
                .Payee = "FreshMart", .AmountCents = -15000, .Status = "C",
                .Memo = "Weekly shop",
                .Splits = New List(Of SplitRec) From {
                    New SplitRec With {.CategoryId = Cat("Food:Groceries"),
                                       .AmountCents = -11000, .Memo = "Food"},
                    New SplitRec With {.CategoryId = Cat("Shopping"),
                                       .AmountCents = -4000, .Memo = "Household"}}})
            Tx(checking, D(m1, 12), "City Utilities", "Housing:Utilities", -9125, "", "C")
            Tx(checking, D(m1, 14), "Luigi's Pizza", "Food:Dining Out", -2850, "", "C")
            Tx(checking, D(m1, 17), "Acme Widgets Payroll", "Salary", 185000, "", "C")
            AddTransfer(checking, savings, D(m1, 18), 20000,
                        "Monthly savings", "C")
            Tx(card, D(m1, 6), "StreamFlix", "Entertainment", -1599, "", "C")
            Tx(card, D(m1, 19), "Hardware Hank's", "Housing:Home Repair", -6475, "Faucet parts", "C")
            Tx(savings, D(m1, 28), "First Example Bank", "Interest", 1310, "Interest", "C")

            ' This month - partly uncleared.
            Tx(checking, D(m0, 3), "Acme Widgets Payroll", "Salary", 185000, "", "C")
            Tx(checking, D(m0, 5), "Maple Street Landlord", "Housing:Rent/Mortgage", -95000, "Rent", "")
            Tx(checking, D(m0, Math.Max(6, today.Day)), "FreshMart",
               "Food:Groceries", -10420, "", "")
            Tx(card, D(m0, 7), "Gas-N-Go", "Transportation:Fuel", -4550, "", "")

            ' Scheduled: rent is OVERDUE on purpose (abnormal case).
            AddScheduled(New ScheduledRec With {
                .Name = "Rent", .AccountId = checking,
                .Payee = "Maple Street Landlord",
                .CategoryId = Cat("Housing:Rent/Mortgage"),
                .AmountCents = -95000, .Frequency = "monthly",
                .NextDate = Iso(today.AddDays(-3)), .Active = True,
                .Memo = "Demo: overdue, Home should flag this"})
            AddScheduled(New ScheduledRec With {
                .Name = "Paycheck", .AccountId = checking,
                .Payee = "Acme Widgets Payroll",
                .CategoryId = Cat("Salary"), .AmountCents = 185000,
                .Frequency = "biweekly",
                .NextDate = Iso(today.AddDays(4)), .Active = True})
            AddScheduled(New ScheduledRec With {
                .Name = "Utilities", .AccountId = checking,
                .Payee = "City Utilities",
                .CategoryId = Cat("Housing:Utilities"),
                .AmountCents = -9000, .Frequency = "monthly",
                .NextDate = Iso(today.AddDays(9)), .Active = True})
            AddScheduled(New ScheduledRec With {
                .Name = "Car insurance", .AccountId = checking,
                .Payee = "SafeRoad Insurance",
                .CategoryId = Cat("Transportation:Insurance"),
                .AmountCents = -64200, .Frequency = "quarterly",
                .NextDate = Iso(today.AddDays(40)), .Active = True})

            ' Budgets (monthly defaults + one override this month).
            SetBudget(Cat("Food:Groceries").Value, "", 45000)
            SetBudget(Cat("Food:Dining Out").Value, "", 12000)
            SetBudget(Cat("Housing:Utilities").Value, "", 10000)
            SetBudget(Cat("Entertainment").Value, "", 6000)
            SetBudget(Cat("Salary").Value, "", 370000)
            SetBudget(Cat("Food:Groceries").Value, IsoMonth(today), 50000)

            SetSetting("demo", "1")
        End Sub

    End Class

End Namespace
