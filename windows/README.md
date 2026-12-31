# MoneyDesk 1.0.1 for Windows

Offline personal finance by **Brett Bensley and Mark Bensley**.
Your money on your desktop, not in the cloud: no account, no
subscription, no bank login. Everything lives in one SQLite `.db`
file on your machine, and the same file opens in the Linux
(Gambas3) version of MoneyDesk.

Shared free of charge; you may copy and share it freely.
Support the efforts by contributions to Venmo **@Brett-Bensley-2**,
or PayPal https://www.paypal.me/BrettBensley or bdbensley@gmail.com.

## What it does

- **Home** — account balances, net worth, 30-day forecast, and bills
  due in the next 7 days (overdue ones flagged in red). Enter or
  skip a due bill right there.
- **Register** — one account at a time with running balance; add,
  edit, delete; splits across categories; transfers between accounts
  (both sides stay in sync); payee autocomplete that remembers each
  payee's last category; search/filter; cleared toggle.
- **Scheduled** — weekly, biweekly, monthly, quarterly, yearly bills
  and income. Enter posts the transaction and advances; Skip just
  advances. Monthly dates clamp to month end (Jan 31 → Feb 28).
  An optional end date deactivates the item when passed.
- **Budgets** — planned vs actual per category for a month. A budget
  with no month applies every month; a month budget overrides it for
  that month only. Actuals include splits, exclude transfers, and a
  parent-category budget rolls up its children.
- **Reports** — spending by category (optional roll-up to parent),
  income by category, by payee, income vs expenses by month, net
  worth by month. Preview, bar chart, print, and CSV export.
- **Import** — CSV (with column mapping guessed from the header row,
  signed amount or debit/credit pair), QIF, and OFX/QFX bank files.
  Review grid before anything is saved; duplicates (same account,
  date, amount, payee — or same OFX FITID) are flagged and unchecked
  by default.
- **Accounts & Categories** — add/edit/delete, opening balances,
  closed accounts, hidden categories, subcategories shown as
  `Food:Groceries`. A starter category set is seeded in every new
  database and is fully editable.
- **Reconcile** — enter the statement date and balance; MoneyDesk
  shows the cleared balance and the difference. At zero, mark the
  cleared rows reconciled.
- **Backup** — File → Back up now writes a dated copy
  (`moneydesk-backup-YYYYMMDD-HHMMSS.db`) beside your database.

Amounts are signed: positive = money in, negative = money out.
Credit-card and loan balances are normally negative (money owed).

## Running it

Requirements: Windows 7 SP1, Windows 10, or Windows 11 with
**.NET Framework 4.8** (built into Windows 10/11; a free Microsoft
update on Windows 7 SP1).

Keep `MoneyDesk.exe`, `MoneyDesk.cfg`, `System.Data.SQLite.dll`, and the **`x86\` and
`x64\` folders** (they hold the native `SQLite.Interop.dll`) together
in the same folder — the program will not start without them.

**First run / SmartScreen:** the exe is not code-signed, so Windows
may show "Windows protected your PC" the first time you run a copy
you downloaded. If you got MoneyDesk from Brett, click **More info**,
then **Run anyway**. That is only needed once per downloaded copy.

With no argument, MoneyDesk opens `moneydesk.db` beside the program
if it exists, otherwise `%AppData%\MoneyDesk\moneydesk.db`, created
clean (seeded categories, no accounts) on first run. You can also
pass a database path: `MoneyDesk.exe C:\path\to\file.db`, or use
File → Open / New database.

Try the included fictional demo first: File → Open database →
`moneydesk-demo.db`. It has checking, savings, and a credit card,
about three months of transactions, a split, transfers, budgets, a
reconciled month, and one deliberately overdue rent bill so you can
see how Home flags it. Delete it whenever you like; your real
database starts clean.

Headless flags (for scripts/checks):
`MoneyDesk.exe --seed-demo <path>` writes a fresh demo database;
`MoneyDesk.exe --report <spending|income|payee|income-vs-expenses|networth> [db]`
prints that report as CSV.

## Your data, honestly

- One SQLite file. Copy it to back it up; File → Back up now does a
  dated copy for you. Keep backups somewhere else too (USB stick,
  another drive).
- **There is no database password.** MoneyDesk does not fake
  encryption it cannot do honestly across both versions. Protect the
  file the way you protect the computer: a Windows account password,
  BitLocker if you have it, and care about who can open the folder.
  Anyone who can open the `.db` file can read it with any SQLite tool.
- MoneyDesk never connects to your bank and never sends anything
  anywhere. Import files are read from disk only.

## Import formats

- **CSV** — header row required. Mapping for date / payee / amount
  (or debit + credit) / memo / check number is guessed from header
  names and can be changed before loading again. Dates may be
  `YYYY-MM-DD` or `M/D/YYYY`; amounts may include `$`, commas, and
  accounting parentheses for negatives.
- **QIF** — `!Type:Bank` (and similar) files; D/T/P/M/N/L records.
  QIF split lines are folded into the memo, not split rows.
- **OFX/QFX** — `STMTTRN` blocks; date, amount, name, memo, check
  number, and FITID (kept for duplicate detection on re-import).

Imported rows get a category from the file's category column when it
matches one of yours, otherwise the payee's remembered category,
otherwise none — fix any of them in the register afterwards.

## Schema summary (shared with the Linux version)

SQLite, `PRAGMA user_version=1`, foreign keys on. Amounts are
integer cents; dates are ISO text `YYYY-MM-DD`; months `YYYY-MM`.

| Table | Holds |
|---|---|
| `_meta` | `app='MoneyDesk'`, `schema='1'` |
| `accounts` | name, type (checking/savings/creditcard/cash/loan/investment/other), institution, opening_cents, opening_date, closed, note, seq |
| `categories` | name, parent_id, kind (income/expense), hidden, seq |
| `payees` | name (unique), last_category_id |
| `transactions` | account_id, date, payee_id, payee, category_id, memo, amount_cents, check_number, status (`''`/`C`/`R`), transfer_id, transfer_account_id, import_key |
| `splits` | transaction_id, category_id, memo, amount_cents (must sum to the transaction) |
| `scheduled` | name, account_id, payee, category_id, amount_cents, memo, frequency, next_date, end_date, active |
| `budgets` | category_id, month (`''` = every month), amount_cents |
| `settings` | key/value |

A transfer is two transaction rows sharing a `transfer_id`, with
opposite amounts and each naming the other account.

## Building / modifying

Visual Basic .NET, WinForms, SDK-style project targeting .NET
Framework 4.8; opens in Visual Studio 2019/2022. The form is
designer-built (`MoneyDesk/FMain.Designer.vb`) — drag controls
around in the designer; `FMain.vb` is event wiring only. All money
rules live GUI-free in `MoneyDesk/Db.vb` + `MoneyDesk/Logic.vb`
against `System.Data.Common`; `Provider.vb` is the one place the
shipped app names System.Data.SQLite.

```
dotnet build MoneyDesk.sln -c Release
dotnet run --project MoneyDesk.Tests -c Release            (headless tests)
dotnet run --project MoneyDesk.Tests -c Release -- --seed-demo moneydesk-demo.db
```

`MoneyDesk.Tests` targets .NET 8 so the core tests run anywhere; it
links the exact `Logic.vb`/`Db.vb` sources and injects
Microsoft.Data.Sqlite connections. Expected values are hand-computed.

## First-run checklist

1. Extract the zip first (right-click -> Extract All) somewhere
   you own (e.g. Documents), keeping the `x86`/`x64` folders
   beside the exe. Do not run MoneyDesk.exe from inside the zip
   or a temporary preview folder.
2. Run `MoneyDesk.exe`; if SmartScreen appears, More info → Run anyway.
3. File → Open database → `moneydesk-demo.db`; check Home shows the
   overdue rent flagged, and the register balances look sane.
4. Try entering the due paycheck, running a spending report, and
   printing it.
5. File → New database for your real money; add your accounts on the
   Accounts & Categories tab with opening balances/dates.
6. File → Back up now once, so you know where backups land.

## Not yet tested on real Windows

This build was compiled and its core logic headless-tested (136
checks) on Linux; the GUI itself has **not** been run on Windows
yet. Please verify on your machine: first launch and SmartScreen
prompt, tab layout and fonts at your display scaling, typing and
autocomplete in the register, the splits grid combo, import file
dialog and review grid, report printing to a real printer, and
opening the same `.db` in the Linux version. Report anything odd —
a screenshot helps.


What's new in 1.0.1

- Importing a bank file before adding any account now shows a
  friendly prompt guiding you to add the account first, instead
  of an error dialog. If accounts exist, the first is picked
  automatically when none is selected.
- Bank CSV import reads more bank dialects: "Withdrawal Amount /
  Deposit Amount" and "Money Out / Money In" columns, files with
  no header row or with preamble lines before the header,
  semicolon- or tab-delimited files, DR/CR amounts, and dates
  with a time after them. If a file still loads no rows,
  MoneyDesk now says so plainly and points at the column
  mapping boxes instead of leaving an empty grid.
- The package carries a plain `MoneyDesk.cfg` (Windows) /
  `moneydesk.cfg` (Linux) configuration file; there is no
  `.exe.config` file to confuse anybody.

## Instruction manual

`moneydesk-manual.pdf`, included in this package, is the full end-user
instruction manual: getting started on Windows and Linux, accounts,
the register, splits and transfers, reconciling, scheduled bills,
budgets, reports, importing bank CSV/QIF/OFX files, backup, a worked
example, troubleshooting, and a quick-reference card.

## License

MoneyDesk is dual-licensed under the MIT License and the Apache License, Version 2.0. You may use, modify, and distribute it under the terms of either license — see `LICENSE-MIT` and `LICENSE-APACHE`. Copyright (c) 2026 Brett Bensley and Mark Bensley.

## Terms of Use, Disclaimer, and Limitation of Liability

**1. Acceptance.** By installing, copying, or using MoneyDesk, you accept these terms. If you do not accept them, do not use the program. These terms apply to every copy, including copies you share with others, so pass them along with the program. MoneyDesk's source code is dual-licensed under the MIT License and the Apache License, Version 2.0 (see LICENSE-MIT and LICENSE-APACHE); those licenses govern your rights in the source code, and these terms supplement them for use of the program and do not limit any rights the licenses grant you. If these terms and a license conflict as to the source code, the license governs.

**2. Provided "as is" - no warranty.** MoneyDesk is provided "as is" and "as available," free of charge, with no warranty of any kind, express or implied, including any implied warranty of merchantability, fitness for a particular purpose, accuracy, or non-infringement. The authors do not promise that the program is error-free, that it will meet your needs, that it will work with your computer, printer, saw, or other equipment or services, or that defects will be corrected. Software can contain mistakes even after careful testing, and you use it at your own risk.

**3. Verify before you rely on it.** You are responsible for checking everything the program calculates or records before you rely on it: account balances, transactions, categories, splits and transfers, scheduled bills and deposits, budgets, reconciliation figures, imported bank-file entries, and every report, including any figures you use for taxes. Imported files can contain duplicates or entries the program reads differently than your bank intended; review imports before accepting them, and confirm balances and tax figures against your bank statements and your own records.

**4. Backups are your responsibility.** Back up your data file regularly, keep copies somewhere other than the computer the program runs on (for example a USB flash drive or another computer), and test that a backup actually restores before you need it. A backup you have never tested may not save you. The authors are not responsible for lost, corrupted, or overwritten data, however it happens - program error, computer or drive failure, power loss, theft, accident, or misuse. If losing the data would hurt you, your backup routine is the protection, not this program.

**5. Security and passwords.** You are responsible for who can reach the computer and the data file. The data file holds your financial records and has no password of its own; keep the computer, the data file, and every backup private and protected with your own passwords and physical security. Anyone who can open the data file can read and change it.

**6. Proper use.** Use the program only for lawful purposes and only with data you have the right to hold. Do not use it to defraud anyone, evade taxes, or misrepresent your finances. You are responsible for your own records, filings, and dealings with your bank and tax authorities, and for complying with the laws that apply to you, including tax and privacy laws.

**7. No professional advice.** MoneyDesk is a record-keeping tool, not an accountant, tax advisor, lawyer, or other professional. Nothing in the program, its manual, or its reports is tax, accounting, legal, or other professional advice. For advice about your situation, consult a qualified professional.

**8. Limitation of liability.** To the fullest extent permitted by law, the authors (Brett Bensley and Mark Bensley) and Bensley Computers are not liable for any damages arising from the use of, or inability to use, this program - including lost profits, lost or corrupted data, overdraft or late fees, tax penalties or interest, amounts owed to or by others, or any indirect, incidental, consequential, or punitive damages - even if advised such damages were possible. If liability cannot be excluded entirely, it is limited to the amount you paid for the program, which may be nothing. Some places do not allow certain warranty exclusions or liability limits, so parts of these terms may not apply to you; the rest still applies.

**9. Support and updates.** Support, fixes, and updates are offered, if at all, as a courtesy and may be changed or stopped at any time. Voluntary contributions toward the effort do not create a warranty, a support contract, or any other obligation.

**10. About these terms.** These terms are written in plain English to state clearly who bears which risk; they are not legal advice and do not guarantee any particular legal outcome. If you need terms reviewed for your business, or if any part of these terms is unclear, consult your own attorney.
