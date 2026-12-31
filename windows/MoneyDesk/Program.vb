' MoneyDesk — Copyright (c) 2026 Brett Bensley and Mark Bensley.
' Dual-licensed under the MIT License and the Apache License, Version 2.0.
Option Strict On
Option Explicit On

Imports System
Imports System.IO
Imports System.Threading
Imports System.Windows.Forms

Namespace MoneyDesk

    ' Entry point.
    '   MoneyDesk.exe [database.db]
    '   MoneyDesk.exe --seed-demo <path>  write a fresh demo database, exit
    '   MoneyDesk.exe --report <type> [db] print a report (CSV) to stdout
    '     type: spending | income | payee | income-vs-expenses | networth
    ' With no argument: moneydesk.db beside the program if it exists,
    ' otherwise %AppData%\MoneyDesk\moneydesk.db (created clean, with
    ' seeded categories and no accounts, on first run).
    Public Module Program

        <STAThread>
        Public Sub Main(args As String())
            If args.Length >= 2 AndAlso args(0) = "--seed-demo" Then
                Try
                    If File.Exists(args(1)) Then File.Delete(args(1))
                    Dim demo As New Db(args(1),
                                       AddressOf Provider.CreateConnection)
                    demo.SeedDemo()
                    Environment.ExitCode = 0
                Catch
                    Environment.ExitCode = 1
                End Try
                Return
            End If
            If args.Length >= 2 AndAlso args(0) = "--report" Then
                Try
                    Dim path = If(args.Length >= 3, args(2), DefaultDbPath())
                    Dim db As New Db(path, AddressOf Provider.CreateConnection)
                    Dim rows = db.BuildReport(args(1), "0001-01-01",
                                              "9999-12-31")
                    Console.Write(Db.ReportToCsv(rows))
                    Environment.ExitCode = 0
                Catch ex As Exception
                    Console.Error.WriteLine(ex.Message)
                    Environment.ExitCode = 1
                End Try
                Return
            End If
            Application.EnableVisualStyles()
            Application.SetCompatibleTextRenderingDefault(False)
            Application.SetUnhandledExceptionMode(
                UnhandledExceptionMode.CatchException)
            AddHandler Application.ThreadException,
                Sub(sender, e) ShowFriendlyError(e.Exception)
            AddHandler AppDomain.CurrentDomain.UnhandledException,
                Sub(sender, e)
                    Dim ex = TryCast(e.ExceptionObject, Exception)
                    If ex IsNot Nothing Then ShowFriendlyError(ex)
                End Sub
            Application.Run(New FMain(args))
        End Sub

        ' Last-resort handler: friendly message, optional copy of
        ' the technical details for a bug report. Normal validation
        ' is handled in the form and never reaches here.
        Private Sub ShowFriendlyError(ex As Exception)
            Try
                Dim details = ex.ToString()
                Dim answer = MessageBox.Show(
                    "MoneyDesk hit an unexpected problem:" & vbCrLf &
                    vbCrLf & ex.Message & vbCrLf & vbCrLf &
                    "Your database file has not been changed by " &
                    "this message. Copy the technical details to " &
                    "the clipboard for a bug report?",
                    "MoneyDesk", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning)
                If answer = DialogResult.Yes Then
                    Clipboard.SetText(details)
                End If
            Catch
                ' Never let the error handler itself crash the app.
            End Try
        End Sub

        Public Function DefaultDbPath() As String
            Dim beside = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                                      "moneydesk.db")
            If File.Exists(beside) Then Return beside
            Return Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.ApplicationData),
                "MoneyDesk", "moneydesk.db")
        End Function

    End Module

End Namespace
