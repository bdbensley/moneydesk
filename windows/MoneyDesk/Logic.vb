' MoneyDesk — Copyright (c) 2026 Brett Bensley and Mark Bensley.
' Dual-licensed under the MIT License and the Apache License, Version 2.0.
Option Strict On
Option Explicit On

Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Text
Imports System.Text.RegularExpressions

Namespace MoneyDesk

    ' Pure, GUI-free helpers: money/date parsing, schedule arithmetic,
    ' and the CSV / QIF / OFX import parsers. All amounts are integer
    ' cents; positive = money in, negative = money out. Dates are ISO
    ' text YYYY-MM-DD. This exact source is linked into the headless
    ' tests, and mirrors the Gambas3 version's rules.
    Public Module Logic

        Public Const Authors As String = "Brett Bensley and Mark Bensley"
        Public Const SupportLine As String =
            "Support the efforts by contributions to Venmo @Brett-Bensley-2, " &
            "or PayPal https://www.paypal.me/BrettBensley or bdbensley@gmail.com."
        Public Const TermsText As String =
            "TERMS OF USE, DISCLAIMER, AND LIMITATION OF LIABILITY" & vbCrLf & vbCrLf &
            "1. Acceptance. By installing, copying, or using MoneyDesk, you accept these terms. If you do not accept them, do not use the program. These terms apply to every copy, including copies you share with others, so pass them along with the program. MoneyDesk's source code is dual-licensed under the MIT License and the Apache License, Version 2.0 (see LICENSE-MIT and LICENSE-APACHE); those licenses govern your rights in the source code, and these terms supplement them for use of the program and do not limit any rights the licenses grant you. If these terms and a license conflict as to the source code, the license governs." & vbCrLf & vbCrLf &
            "2. Provided ""as is"" - no warranty. MoneyDesk is provided ""as is"" and ""as available,"" free of charge, with no warranty of any kind, express or implied, including any implied warranty of merchantability, fitness for a particular purpose, accuracy, or non-infringement. The authors do not promise that the program is error-free, that it will meet your needs, that it will work with your computer, printer, saw, or other equipment or services, or that defects will be corrected. Software can contain mistakes even after careful testing, and you use it at your own risk." & vbCrLf & vbCrLf &
            "3. Verify before you rely on it. You are responsible for checking everything the program calculates or records before you rely on it: account balances, transactions, categories, splits and transfers, scheduled bills and deposits, budgets, reconciliation figures, imported bank-file entries, and every report, including any figures you use for taxes. Imported files can contain duplicates or entries the program reads differently than your bank intended; review imports before accepting them, and confirm balances and tax figures against your bank statements and your own records." & vbCrLf & vbCrLf &
            "4. Backups are your responsibility. Back up your data file regularly, keep copies somewhere other than the computer the program runs on (for example a USB flash drive or another computer), and test that a backup actually restores before you need it. A backup you have never tested may not save you. The authors are not responsible for lost, corrupted, or overwritten data, however it happens - program error, computer or drive failure, power loss, theft, accident, or misuse. If losing the data would hurt you, your backup routine is the protection, not this program." & vbCrLf & vbCrLf &
            "5. Security and passwords. You are responsible for who can reach the computer and the data file. The data file holds your financial records and has no password of its own; keep the computer, the data file, and every backup private and protected with your own passwords and physical security. Anyone who can open the data file can read and change it." & vbCrLf & vbCrLf &
            "6. Proper use. Use the program only for lawful purposes and only with data you have the right to hold. Do not use it to defraud anyone, evade taxes, or misrepresent your finances. You are responsible for your own records, filings, and dealings with your bank and tax authorities, and for complying with the laws that apply to you, including tax and privacy laws." & vbCrLf & vbCrLf &
            "7. No professional advice. MoneyDesk is a record-keeping tool, not an accountant, tax advisor, lawyer, or other professional. Nothing in the program, its manual, or its reports is tax, accounting, legal, or other professional advice. For advice about your situation, consult a qualified professional." & vbCrLf & vbCrLf &
            "8. Limitation of liability. To the fullest extent permitted by law, the authors (Brett Bensley and Mark Bensley) and Bensley Computers are not liable for any damages arising from the use of, or inability to use, this program - including lost profits, lost or corrupted data, overdraft or late fees, tax penalties or interest, amounts owed to or by others, or any indirect, incidental, consequential, or punitive damages - even if advised such damages were possible. If liability cannot be excluded entirely, it is limited to the amount you paid for the program, which may be nothing. Some places do not allow certain warranty exclusions or liability limits, so parts of these terms may not apply to you; the rest still applies." & vbCrLf & vbCrLf &
            "9. Support and updates. Support, fixes, and updates are offered, if at all, as a courtesy and may be changed or stopped at any time. Voluntary contributions toward the effort do not create a warranty, a support contract, or any other obligation." & vbCrLf & vbCrLf &
            "10. About these terms. These terms are written in plain English to state clearly who bears which risk; they are not legal advice and do not guarantee any particular legal outcome. If you need terms reviewed for your business, or if any part of these terms is unclear, consult your own attorney." & vbCrLf & vbCrLf

        Public Const Tagline As String =
            "MoneyDesk - your money on your desktop, not in the cloud. " &
            "No subscription, no account, one SQLite file you own."

        Public ReadOnly AccountTypes As String() = {
            "checking", "savings", "creditcard", "cash", "loan",
            "investment", "other"}
        Public ReadOnly Frequencies As String() = {
            "weekly", "biweekly", "monthly", "quarterly", "yearly"}

        Public Function IsLiability(accountType As String) As Boolean
            Return accountType = "creditcard" OrElse accountType = "loan"
        End Function

        ' ---- money -------------------------------------------------

        ' Parse "1,234.56", "$-12.3", "(45.00)" (accounting negative),
        ' "-7", "45.00-" (trailing minus), "45.00 DR" / "45.00 CR"
        ' into cents. Rounds half away from zero to the cent.
        Public Function TryParseCents(text As String,
                                      ByRef cents As Long) As Boolean
            cents = 0
            If text Is Nothing Then Return False
            Dim s = text.Trim()
            If s = "" Then Return False
            Dim neg = False
            If s.StartsWith("(") AndAlso s.EndsWith(")") Then
                neg = True
                s = s.Substring(1, s.Length - 2).Trim()
            End If
            ' Bank suffixes: DR = money out, CR = money in.
            Dim upper = s.ToUpperInvariant()
            If upper.EndsWith(" DR") OrElse upper.EndsWith("DR") AndAlso
               s.Length > 2 AndAlso Char.IsDigit(s(s.Length - 3)) Then
                neg = True
                s = s.Substring(0, s.Length - 2).Trim()
            ElseIf upper.EndsWith(" CR") OrElse
                   upper.EndsWith("CR") AndAlso s.Length > 2 AndAlso
                   Char.IsDigit(s(s.Length - 3)) Then
                s = s.Substring(0, s.Length - 2).Trim()
            End If
            If s.EndsWith("-") Then
                neg = Not neg
                s = s.Substring(0, s.Length - 1).Trim()
            End If
            s = s.Replace("$", "").Replace("£", "").Replace("€", "") _
                 .Replace(" ", "")
            ' Decimal comma ("45,00", common in semicolon CSV files)
            ' versus thousands commas ("1,234.56").
            If Regex.IsMatch(s, "^[+-]?\d+,\d{1,2}$") Then
                s = s.Replace(",", ".")
            Else
                s = s.Replace(",", "")
            End If
            If s.StartsWith("+") Then s = s.Substring(1)
            If s.StartsWith("-") Then
                neg = Not neg
                s = s.Substring(1)
            End If
            If s = "" Then Return False
            Dim v As Decimal
            If Not Decimal.TryParse(s, NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, v) Then Return False
            Dim c = Math.Round(v * 100D, MidpointRounding.AwayFromZero)
            cents = CLng(c)
            If neg Then cents = -cents
            Return True
        End Function

        Public Function ParseCents(text As String) As Long
            Dim c As Long
            If Not TryParseCents(text, c) Then
                Throw New FormatException("Not an amount: " & text)
            End If
            Return c
        End Function

        Public Function FormatCents(cents As Long) As String
            Dim neg = cents < 0
            Dim a = Math.Abs(cents)
            Dim s = (a \ 100).ToString("#,##0", CultureInfo.InvariantCulture) &
                    "." & (a Mod 100).ToString("00")
            Return If(neg, "-" & s, s)
        End Function

        Public Function FormatCentsSigned(cents As Long) As String
            If cents > 0 Then Return "+" & FormatCents(cents)
            Return FormatCents(cents)
        End Function

        ' ---- dates -------------------------------------------------

        Public Function Iso(d As DateTime) As String
            Return d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
        End Function

        Public Function IsoMonth(d As DateTime) As String
            Return d.ToString("yyyy-MM", CultureInfo.InvariantCulture)
        End Function

        ' Accept YYYY-MM-DD, M/D/YYYY, M/D/YY, YYYY/MM/DD, M-D-YYYY,
        ' 1-Dec-2026, Dec 1 2026, and dates with a time after them
        ' ("12/01/2026 12:00:00 AM" - the time is ignored).
        Public Function TryParseDate(text As String,
                                     ByRef result As DateTime) As Boolean
            result = DateTime.MinValue
            If text Is Nothing Then Return False
            Dim s = text.Trim().Trim(""""c)
            If s = "" Then Return False
            ' OFX timestamps: 20260115120000[.000][-5:EST] -> take date part
            If s.Length >= 8 AndAlso Regex.IsMatch(s, "^\d{8}") Then
                Return DateTime.TryParseExact(s.Substring(0, 8), "yyyyMMdd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, result)
            End If
            ' Drop a trailing time of day, if present.
            Dim timeAt = Regex.Match(s, "\s+\d{1,2}:\d{2}(:\d{2})?\s*([AaPp][Mm])?$")
            If timeAt.Success Then s = s.Substring(0, timeAt.Index).Trim()
            Dim formats = {"yyyy-MM-dd", "M/d/yyyy", "MM/dd/yyyy",
                           "M/d/yy", "yyyy/MM/dd", "d-MMM-yyyy",
                           "d-MMM-yy", "M-d-yyyy", "MM-dd-yyyy",
                           "yyyy.MM.dd", "MMM d yyyy", "MMM d, yyyy",
                           "MMMM d, yyyy", "d MMM yyyy", "d MMMM yyyy"}
            Return DateTime.TryParseExact(s, formats,
                CultureInfo.InvariantCulture, DateTimeStyles.None, result)
        End Function

        Public Function ParseDate(text As String) As DateTime
            Dim d As DateTime
            If Not TryParseDate(text, d) Then
                Throw New FormatException("Not a date: " & text)
            End If
            Return d.Date
        End Function

        Public Function IsValidIsoDate(text As String) As Boolean
            Dim d As DateTime
            Return text IsNot Nothing AndAlso text.Length = 10 AndAlso
                   TryParseDate(text, d) AndAlso Iso(d) = text
        End Function

        ' Advance one occurrence. Monthly/quarterly/yearly clamp the
        ' day to the target month (Jan 31 -> Feb 28; Feb 29 yearly ->
        ' Feb 28 in non-leap years).
        Public Function AdvanceDate(d As DateTime, frequency As String) As DateTime
            Select Case frequency
                Case "weekly" : Return d.AddDays(7)
                Case "biweekly" : Return d.AddDays(14)
                Case "monthly" : Return AddMonthsClamped(d, 1)
                Case "quarterly" : Return AddMonthsClamped(d, 3)
                Case "yearly" : Return AddMonthsClamped(d, 12)
                Case Else
                    Throw New ArgumentException("Unknown frequency: " & frequency)
            End Select
        End Function

        Public Function AddMonthsClamped(d As DateTime, months As Integer) As DateTime
            Dim total = (d.Year * 12 + (d.Month - 1)) + months
            Dim y = total \ 12
            Dim m = (total Mod 12) + 1
            Dim day = Math.Min(d.Day, DateTime.DaysInMonth(y, m))
            Return New DateTime(y, m, day)
        End Function

        Public Function MonthStart(month As String) As String
            Return month & "-01"
        End Function

        Public Function MonthEnd(month As String) As String
            Dim y = CInt(month.Substring(0, 4))
            Dim m = CInt(month.Substring(5, 2))
            Return month & "-" & DateTime.DaysInMonth(y, m).ToString("00")
        End Function

        Public Function NormalizePayee(name As String) As String
            If name Is Nothing Then Return ""
            Dim s = Regex.Replace(name.Trim().ToUpperInvariant(),
                                  "[^A-Z0-9]+", " ").Trim()
            Return Regex.Replace(s, "\s+", " ")
        End Function

        ' ---- import rows -------------------------------------------

        Public Class ImportRow
            Public Property [Date] As String = ""
            Public Property Payee As String = ""
            Public Property AmountCents As Long
            Public Property Memo As String = ""
            Public Property CheckNumber As String = ""
            Public Property CategoryName As String = ""
            Public Property ImportKey As String = ""
            Public Property IsDuplicate As Boolean
            Public Property Include As Boolean = True
        End Class

        Public Class CsvMapping
            Public Property DateCol As Integer = -1
            Public Property PayeeCol As Integer = -1
            Public Property AmountCol As Integer = -1
            Public Property DebitCol As Integer = -1
            Public Property CreditCol As Integer = -1
            Public Property MemoCol As Integer = -1
            Public Property CheckCol As Integer = -1
            Public Property CategoryCol As Integer = -1
        End Class

        ' What MoneyDesk worked out about a CSV file's layout: the
        ' delimiter, where the header row is (-1 = no header row),
        ' the column headings to show in the mapping boxes, and the
        ' guessed column mapping. Bank files vary a lot (preamble
        ' lines, no header, semicolons/tabs, "Withdrawal Amount"
        ' instead of "Debit"), so the layout is detected from the
        ' file itself instead of assuming line 1 is a comma header.
        Public Class CsvLayout
            Public Property Delimiter As Char = ","c
            Public Property HeaderIndex As Integer = -1
            Public Property Headers As New List(Of String)
            Public Property Mapping As New CsvMapping
        End Class

        ' Split one CSV line honoring double quotes ("" = escaped quote).
        Public Function SplitCsvLine(line As String,
                                     Optional delimiter As Char = ","c) _
                                     As List(Of String)
            Dim fields As New List(Of String)
            Dim sb As New StringBuilder()
            Dim inQuotes = False
            Dim i = 0
            While i < line.Length
                Dim ch = line(i)
                If inQuotes Then
                    If ch = """"c Then
                        If i + 1 < line.Length AndAlso line(i + 1) = """"c Then
                            sb.Append(""""c) : i += 1
                        Else
                            inQuotes = False
                        End If
                    Else
                        sb.Append(ch)
                    End If
                ElseIf ch = """"c AndAlso sb.ToString().Trim() = "" Then
                    inQuotes = True
                    sb.Length = 0
                ElseIf ch = delimiter Then
                    fields.Add(sb.ToString().Trim()) : sb.Length = 0
                Else
                    sb.Append(ch)
                End If
                i += 1
            End While
            fields.Add(sb.ToString().Trim())
            Return fields
        End Function

        ' Split CSV text into records. A quoted field may contain
        ' line breaks, so records are not simply lines.
        Public Function CsvRecords(text As String, delimiter As Char) _
                                   As List(Of List(Of String))
            Dim records As New List(Of List(Of String))
            If text Is Nothing Then Return records
            Dim s = text.TrimStart(ChrW(&HFEFF))
            Dim sb As New StringBuilder()
            Dim inQuotes = False
            Dim i = 0
            While i < s.Length
                Dim ch = s(i)
                If ch = """"c Then
                    If inQuotes AndAlso i + 1 < s.Length AndAlso
                       s(i + 1) = """"c Then
                        sb.Append("""""") : i += 1
                    Else
                        inQuotes = Not inQuotes
                        sb.Append(ch)
                    End If
                ElseIf (ch = vbLf(0) OrElse ch = vbCr(0)) AndAlso
                       Not inQuotes Then
                    If ch = vbCr(0) AndAlso i + 1 < s.Length AndAlso
                       s(i + 1) = vbLf(0) Then i += 1
                    Dim line = sb.ToString() : sb.Length = 0
                    If line.Trim() <> "" Then
                        records.Add(SplitCsvLine(line, delimiter))
                    End If
                Else
                    sb.Append(ch)
                End If
                i += 1
            End While
            If sb.ToString().Trim() <> "" Then
                records.Add(SplitCsvLine(sb.ToString(), delimiter))
            End If
            Return records
        End Function

        Public Function CsvEscape(field As String) As String
            If field Is Nothing Then Return ""
            If field.Contains(",") OrElse field.Contains("""") OrElse
               field.Contains(vbLf) OrElse field.Contains(vbCr) Then
                Return """" & field.Replace("""", """""") & """"
            End If
            Return field
        End Function

        Private Function NormalizeHeader(h As String) As String
            If h Is Nothing Then Return ""
            Dim s = Regex.Replace(h.Trim().TrimStart(ChrW(&HFEFF)) _
                                  .ToLowerInvariant(), "[^a-z0-9]+", " ")
            Return Regex.Replace(s, "\s+", " ").Trim()
        End Function

        ' First header (not already used) matching any synonym,
        ' exact match first, then "contains".
        Private Function HeaderIndex(headers As IList(Of String),
                                     used As HashSet(Of Integer),
                                     ParamArray names As String()) As Integer
            For Each name In names
                For i = 0 To headers.Count - 1
                    If Not used.Contains(i) AndAlso
                       NormalizeHeader(headers(i)) = name Then Return i
                Next
            Next
            For Each name In names
                For i = 0 To headers.Count - 1
                    If Not used.Contains(i) AndAlso
                       NormalizeHeader(headers(i)).Contains(name) Then
                        Return i
                    End If
                Next
            Next
            Return -1
        End Function

        ' Guess column mapping from header names. Debit/credit are
        ' claimed before the plain amount column so that
        ' "Withdrawal Amount" is money out, not a signed amount;
        ' a running-balance column is never the amount.
        Public Function GuessCsvMapping(headers As IList(Of String)) As CsvMapping
            Dim map As New CsvMapping()
            Dim used As New HashSet(Of Integer)
            map.DateCol = HeaderIndex(headers, used,
                "date", "posted", "posting", "when", "day")
            If map.DateCol >= 0 Then used.Add(map.DateCol)
            map.DebitCol = HeaderIndex(headers, used,
                "debit", "withdrawal", "money out", "paid out",
                "payments", "charges", "spent")
            If map.DebitCol >= 0 Then used.Add(map.DebitCol)
            map.CreditCol = HeaderIndex(headers, used,
                "credit", "deposit", "money in", "paid in",
                "receipts", "received")
            If map.CreditCol >= 0 Then used.Add(map.CreditCol)
            ' Amount: skip balance columns even though they may
            ' contain the word "amount" nowhere - "Running Bal."
            ' must not win over a real amount column.
            Dim amtUsed As New HashSet(Of Integer)(used)
            For i = 0 To headers.Count - 1
                Dim h = NormalizeHeader(headers(i))
                If h.Contains("balance") OrElse h = "bal" OrElse
                   h.EndsWith(" bal") Then amtUsed.Add(i)
            Next
            map.AmountCol = HeaderIndex(headers, amtUsed,
                "amount", "amt", "value", "total", "sum")
            If map.AmountCol >= 0 Then used.Add(map.AmountCol)
            map.PayeeCol = HeaderIndex(headers, used,
                "payee", "description", "merchant", "narration",
                "particulars", "counterparty", "details", "name",
                "who", "transaction")
            If map.PayeeCol >= 0 Then used.Add(map.PayeeCol)
            map.CheckCol = HeaderIndex(headers, used,
                "check", "cheque")
            If map.CheckCol >= 0 Then used.Add(map.CheckCol)
            map.CategoryCol = HeaderIndex(headers, used, "categor")
            If map.CategoryCol >= 0 Then used.Add(map.CategoryCol)
            map.MemoCol = HeaderIndex(headers, used,
                "memo", "note", "reference", "comment", "additional info")
            If map.MemoCol >= 0 Then used.Add(map.MemoCol)
            ' A lone memo column can serve as the payee.
            If map.PayeeCol < 0 AndAlso map.MemoCol >= 0 Then
                map.PayeeCol = map.MemoCol : map.MemoCol = -1
            End If
            Return map
        End Function

        Private Function MappingScore(map As CsvMapping) As Integer
            Dim score = 0
            If map.DateCol >= 0 Then score += 3
            If map.AmountCol >= 0 OrElse map.DebitCol >= 0 OrElse
               map.CreditCol >= 0 Then score += 3
            If map.PayeeCol >= 0 Then score += 2
            If map.MemoCol >= 0 Then score += 1
            If map.CheckCol >= 0 Then score += 1
            If map.CategoryCol >= 0 Then score += 1
            Return score
        End Function

        ' Fill any still-missing date/amount/payee columns by
        ' looking at the data itself: the column whose values
        ' parse as dates, the column whose values parse as money,
        ' and the longest-text column for the payee.
        Private Sub InferMappingFromData(records As List(Of List(Of String)),
                                         startAt As Integer,
                                         map As CsvMapping)
            Dim width = 0
            For i = startAt To records.Count - 1
                width = Math.Max(width, records(i).Count)
            Next
            If width = 0 Then Return
            Dim used As New HashSet(Of Integer)
            For Each c In {map.DateCol, map.PayeeCol, map.AmountCol,
                           map.DebitCol, map.CreditCol, map.MemoCol,
                           map.CheckCol, map.CategoryCol}
                If c >= 0 Then used.Add(c)
            Next
            If map.DateCol < 0 Then
                Dim best = -1, bestHits = 0
                For column = 0 To width - 1
                    If used.Contains(column) Then Continue For
                    Dim hits = 0, seen = 0
                    For i = startAt To records.Count - 1
                        Dim v = Col(records(i), column)
                        If v = "" Then Continue For
                        seen += 1
                        Dim d As DateTime
                        If TryParseDate(v, d) Then hits += 1
                    Next
                    If seen > 0 AndAlso hits * 2 >= seen AndAlso
                       hits > bestHits Then
                        best = column : bestHits = hits
                    End If
                Next
                If best >= 0 Then map.DateCol = best : used.Add(best)
            End If
            If map.AmountCol < 0 AndAlso map.DebitCol < 0 AndAlso
               map.CreditCol < 0 Then
                Dim best = -1, bestHits = 0
                For column = 0 To width - 1
                    If used.Contains(column) Then Continue For
                    Dim hits = 0, seen = 0
                    For i = startAt To records.Count - 1
                        Dim v = Col(records(i), column)
                        If v = "" Then Continue For
                        seen += 1
                        Dim c As Long
                        Dim d As DateTime
                        If TryParseCents(v, c) AndAlso
                           Not TryParseDate(v, d) Then hits += 1
                    Next
                    If seen > 0 AndAlso hits * 2 >= seen AndAlso
                       hits > bestHits Then
                        best = column : bestHits = hits
                    End If
                Next
                If best >= 0 Then map.AmountCol = best : used.Add(best)
            End If
            If map.PayeeCol < 0 Then
                Dim best = -1, bestLen = 0
                For column = 0 To width - 1
                    If used.Contains(column) Then Continue For
                    Dim total = 0
                    For i = startAt To records.Count - 1
                        total += Col(records(i), column).Length
                    Next
                    If total > bestLen Then best = column : bestLen = total
                Next
                If best >= 0 Then map.PayeeCol = best : used.Add(best)
            End If
        End Sub

        ' Work out a CSV file's layout: try comma, semicolon, tab
        ' and pipe; find the header row among the first records
        ' (skipping any preamble); if there is no header row,
        ' infer the columns from the data and label them
        ' "Column 1", "Column 2", ... for the mapping boxes.
        Public Function AnalyzeCsv(text As String) As CsvLayout
            Dim best As CsvLayout = Nothing
            Dim bestScore = -1
            For Each delim In {","c, ";"c, vbTab(0), "|"c}
                Dim records = CsvRecords(text, delim)
                If records.Count = 0 Then Continue For
                Dim layout As New CsvLayout With {.Delimiter = delim}
                Dim headerAt = -1
                Dim headerScore = 0
                Dim scan = Math.Min(records.Count, 25)
                For i = 0 To scan - 1
                    If records(i).Count < 2 Then Continue For
                    Dim guess = GuessCsvMapping(records(i))
                    Dim score = MappingScore(guess)
                    ' A data row is not a header: if the guessed
                    ' date cell itself parses as a date, skip it.
                    Dim d As DateTime
                    If guess.DateCol >= 0 AndAlso
                       TryParseDate(Col(records(i), guess.DateCol), d) Then
                        Continue For
                    End If
                    If score > headerScore Then
                        headerScore = score : headerAt = i
                        layout.Mapping = guess
                    End If
                Next
                Dim score2 As Integer
                If headerAt >= 0 AndAlso headerScore >= 6 Then
                    layout.HeaderIndex = headerAt
                    layout.Headers = New List(Of String)(records(headerAt))
                    InferMappingFromData(records, headerAt + 1,
                                         layout.Mapping)
                    score2 = headerScore * 10 + records(headerAt).Count
                Else
                    layout.HeaderIndex = -1
                    layout.Mapping = New CsvMapping()
                    InferMappingFromData(records, 0, layout.Mapping)
                    Dim width = 0
                    For Each r In records
                        width = Math.Max(width, r.Count)
                    Next
                    For c = 1 To width
                        layout.Headers.Add("Column " & c)
                    Next
                    score2 = MappingScore(layout.Mapping) * 10 + width
                    ' A real header beats a no-header guess at the
                    ' same score; commas win ties (listed first).
                    If layout.Mapping.DateCol < 0 OrElse
                       (layout.Mapping.AmountCol < 0 AndAlso
                        layout.Mapping.DebitCol < 0 AndAlso
                        layout.Mapping.CreditCol < 0) Then
                        score2 -= 100
                    End If
                End If
                If score2 > bestScore Then
                    bestScore = score2 : best = layout
                End If
            Next
            If best Is Nothing Then best = New CsvLayout()
            Return best
        End Function

        Private Function Col(fields As IList(Of String), idx As Integer) As String
            If idx < 0 OrElse idx >= fields.Count Then Return ""
            Return fields(idx).Trim()
        End Function

        ' Parse CSV text. The layout (delimiter, header row or
        ' none, preamble) is detected from the text; map gives
        ' the column indices, usually from AnalyzeCsv or the
        ' mapping boxes. Rows that do not parse (bad date / no
        ' amount) are skipped and counted in skipped.
        Public Function ParseCsv(text As String, map As CsvMapping,
                                 ByRef skipped As Integer) As List(Of ImportRow)
            skipped = 0
            Dim rows As New List(Of ImportRow)
            Dim layout = AnalyzeCsv(text)
            ' Fill any column the caller left unmapped from the
            ' detected layout (e.g. a headerless file, where the
            ' headings are only "Column 1", "Column 2", ...).
            Dim guess = layout.Mapping
            map = New CsvMapping With {
                .DateCol = If(map.DateCol >= 0, map.DateCol, guess.DateCol),
                .PayeeCol = If(map.PayeeCol >= 0, map.PayeeCol, guess.PayeeCol),
                .AmountCol = If(map.AmountCol >= 0 OrElse
                                map.DebitCol >= 0 OrElse map.CreditCol >= 0,
                                map.AmountCol, guess.AmountCol),
                .DebitCol = If(map.DebitCol >= 0 OrElse map.AmountCol >= 0,
                               map.DebitCol, guess.DebitCol),
                .CreditCol = If(map.CreditCol >= 0 OrElse map.AmountCol >= 0,
                                map.CreditCol, guess.CreditCol),
                .MemoCol = If(map.MemoCol >= 0, map.MemoCol, guess.MemoCol),
                .CheckCol = If(map.CheckCol >= 0, map.CheckCol, guess.CheckCol),
                .CategoryCol = If(map.CategoryCol >= 0, map.CategoryCol,
                                  guess.CategoryCol)}
            Dim records = CsvRecords(text, layout.Delimiter)
            Dim startAt = layout.HeaderIndex + 1
            For i = startAt To records.Count - 1
                Dim f = records(i)
                Dim d As DateTime
                If Not TryParseDate(Col(f, map.DateCol), d) Then
                    skipped += 1 : Continue For
                End If
                Dim amount As Long
                Dim ok As Boolean
                If map.AmountCol >= 0 AndAlso
                   Col(f, map.AmountCol) <> "" Then
                    ok = TryParseCents(Col(f, map.AmountCol), amount)
                ElseIf map.DebitCol >= 0 OrElse map.CreditCol >= 0 Then
                    Dim debit, credit As Long
                    Dim hasDebit = TryParseCents(Col(f, map.DebitCol), debit)
                    Dim hasCredit = TryParseCents(Col(f, map.CreditCol), credit)
                    ok = hasDebit OrElse hasCredit
                    ' Debit column = money out, credit = money in;
                    ' tolerate banks that already sign the debit.
                    amount = Math.Abs(credit) - Math.Abs(debit)
                Else
                    ok = False
                End If
                If Not ok Then skipped += 1 : Continue For
                rows.Add(New ImportRow With {
                    .[Date] = Iso(d), .Payee = Col(f, map.PayeeCol),
                    .AmountCents = amount, .Memo = Col(f, map.MemoCol),
                    .CheckNumber = Col(f, map.CheckCol),
                    .CategoryName = Col(f, map.CategoryCol)})
            Next
            Return rows
        End Function

        ' Column headings for the mapping boxes: the file's own
        ' header row when it has one, else "Column 1", ... .
        Public Function CsvHeaders(text As String) As List(Of String)
            Return AnalyzeCsv(text).Headers
        End Function

        ' QIF: !Type:Bank / !Type:CCard etc; records of D(date)
        ' T(amount) P(payee) M(memo) N(check) L(category) ended by ^.
        ' Split lines S/E/$ are folded into the memo (not split rows).
        Public Function ParseQif(text As String,
                                 ByRef skipped As Integer) As List(Of ImportRow)
            skipped = 0
            Dim rows As New List(Of ImportRow)
            Dim cur As ImportRow = Nothing
            Dim haveDate = False, haveAmount = False
            Dim lines = text.Replace(vbCrLf, vbLf).Replace(vbCr, vbLf).Split(vbLf(0))
            For Each raw In lines
                Dim line = raw.TrimEnd()
                If line = "" Then Continue For
                If line.StartsWith("!") Then Continue For
                If line = "^" Then
                    If cur IsNot Nothing Then
                        If haveDate AndAlso haveAmount Then
                            rows.Add(cur)
                        Else
                            skipped += 1
                        End If
                    End If
                    cur = Nothing : haveDate = False : haveAmount = False
                    Continue For
                End If
                If cur Is Nothing Then cur = New ImportRow()
                Dim code = line(0)
                Dim val = line.Substring(1).Trim()
                Select Case code
                    Case "D"c
                        Dim d As DateTime
                        ' QIF dates may be M/D'YY
                        Dim cleaned = val.Replace("'", "/").Replace(" ", "")
                        If TryParseDate(cleaned, d) Then
                            cur.Date = Iso(d) : haveDate = True
                        End If
                    Case "T"c, "U"c
                        Dim c As Long
                        If TryParseCents(val, c) Then
                            cur.AmountCents = c : haveAmount = True
                        End If
                    Case "P"c : cur.Payee = val
                    Case "M"c : cur.Memo = val
                    Case "N"c : cur.CheckNumber = val
                    Case "L"c : cur.CategoryName = val
                    Case "S"c, "E"c, "$"c
                        If cur.Memo <> "" Then cur.Memo &= "; "
                        cur.Memo &= val
                End Select
            Next
            If cur IsNot Nothing Then
                If haveDate AndAlso haveAmount Then rows.Add(cur) Else skipped += 1
            End If
            Return rows
        End Function

        ' OFX/QFX: STMTTRN blocks (SGML-style, tags often unclosed).
        ' Reads DTPOSTED, TRNAMT, NAME (or PAYEE/NAME), MEMO,
        ' CHECKNUM, FITID (kept as import_key for duplicate checks).
        Public Function ParseOfx(text As String,
                                 ByRef skipped As Integer) As List(Of ImportRow)
            skipped = 0
            Dim rows As New List(Of ImportRow)
            Dim blocks = Regex.Split(text, "<STMTTRN>", RegexOptions.IgnoreCase)
            For i = 1 To blocks.Length - 1
                Dim b = blocks(i)
                Dim endIdx = b.IndexOf("</STMTTRN>", StringComparison.OrdinalIgnoreCase)
                If endIdx >= 0 Then b = b.Substring(0, endIdx)
                Dim row As New ImportRow With {
                    .Payee = OfxTag(b, "NAME"),
                    .Memo = OfxTag(b, "MEMO"),
                    .CheckNumber = OfxTag(b, "CHECKNUM"),
                    .ImportKey = OfxTag(b, "FITID")}
                Dim d As DateTime
                Dim cents As Long
                If TryParseDate(OfxTag(b, "DTPOSTED"), d) AndAlso
                   TryParseCents(OfxTag(b, "TRNAMT"), cents) Then
                    row.Date = Iso(d)
                    row.AmountCents = cents
                    If row.Payee = "" Then row.Payee = row.Memo
                    rows.Add(row)
                Else
                    skipped += 1
                End If
            Next
            Return rows
        End Function

        Private Function OfxTag(block As String, tag As String) As String
            Dim m = Regex.Match(block, "<" & tag & ">([^<\r\n]*)",
                                RegexOptions.IgnoreCase)
            If Not m.Success Then Return ""
            Return m.Groups(1).Value.Trim()
        End Function

        Public Function DetectImportFormat(fileName As String,
                                           text As String) As String
            Dim ext = ""
            Dim dot = fileName.LastIndexOf("."c)
            If dot >= 0 Then ext = fileName.Substring(dot + 1).ToLowerInvariant()
            If ext = "qif" Then Return "qif"
            If ext = "ofx" OrElse ext = "qfx" Then Return "ofx"
            If ext = "csv" OrElse ext = "txt" Then Return "csv"
            Dim head = If(text.Length > 2000, text.Substring(0, 2000), text)
            If head.IndexOf("<STMTTRN>", StringComparison.OrdinalIgnoreCase) >= 0 OrElse
               head.IndexOf("OFXHEADER", StringComparison.OrdinalIgnoreCase) >= 0 Then
                Return "ofx"
            End If
            If head.TrimStart().StartsWith("!Type", StringComparison.OrdinalIgnoreCase) Then
                Return "qif"
            End If
            Return "csv"
        End Function

    End Module

End Namespace
