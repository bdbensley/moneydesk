' MoneyDesk — Copyright (c) 2026 Brett Bensley and Mark Bensley.
' Dual-licensed under the MIT License and the Apache License, Version 2.0.
Option Strict On
Option Explicit On

Imports System.Data.Common
Imports System.Data.SQLite

Namespace MoneyDesk

    ' The one place the shipped app names its SQLite provider.
    ' Db.vb works against System.Data.Common; the headless tests inject
    ' Microsoft.Data.Sqlite connections instead. Same SQL, same schema.
    Public Module Provider

        Public Function CreateConnection(path As String) As DbConnection
            Dim b As New SQLiteConnectionStringBuilder With {
                .DataSource = path,
                .Version = 3,
                .ForeignKeys = True}
            Return New SQLiteConnection(b.ConnectionString)
        End Function

    End Module

End Namespace
