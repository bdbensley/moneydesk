MoneyDesk 1.0.1

# MoneyDesk (Linux / Gambas3)

Your money, on your desktop — not in someone else's cloud.

Offline personal finance: accounts, a checkbook-style register,
split transactions, transfers, scheduled bills with a due list and
forecast, budgets, reports with a bar chart, statement reconcile,
and CSV/QIF/OFX import with duplicate detection. No cloud, no
subscription, no account to create. Your data is one SQLite file on
your own machine, and the same file opens in the Windows version
(MoneyDesk for Windows, Visual Basic .NET).

Authors: **Brett Bensley and Mark Bensley**

Support the effort: contributions via Venmo **@Brett-Bensley-2**, or
PayPal <https://www.paypal.me/BrettBensley> or bdbensley@gmail.com.

## Install and run

```sh
sudo apt install gambas3 gambas3-gb-db gambas3-gb-db-sqlite3
gbr3 moneydesk.gambas          # your real data
gbr3 moneydesk.gambas demo     # fictional demo data (moneydesk-demo.db)
gbr3 moneydesk.gambas /path/to/somefile.db
```

Or open the project folder in the Gambas IDE and run it there; the
main window is a designer form (`FMain.form`), so you can drag
controls around and change the program yourself.

Headless options:

```sh
gbr3 moneydesk.gambas --seed-demo moneydesk-demo.db   # write demo db, exit
gbr3 moneydesk.gambas --report category moneydesk-demo.db
# report types: category, payee, income-expense, networth
```

## First run

With no database argument, MoneyDesk uses `moneydesk.db` beside the
program if one is already there, otherwise
`~/moneydesk-data/moneydesk.db` (created on first run). A new
database starts clean: the default categories are seeded, there are
no accounts, and the program opens on the Accounts tab so you can
add your first account. The demo database is separate and
fictional: checking, savings and a credit card, about two months of
transactions, a split, transfers, scheduled bills (the rent is
overdue, so you can see how MoneyDesk flags it), budgets, and a
reconciled month.

## Using it

- **Home** — every account balance, net worth, a 30/90-day forecast
  that includes scheduled items, and bills due in the next 7 days
  (overdue flagged).
- **Register** — pick an account; transactions in date order with a
  running balance. Click a row to edit it. Amounts are signed:
  negative is money out. The payee's last category is offered
  automatically. Splits go in the Splits box as
  `Food:Groceries=-61.42; Shopping=-25.00` and must add up to the
  transaction amount. Tick **Transfer to** to move money between
  accounts (both sides stay in step; editing or deleting one side
  fixes the other). **Toggle cleared** flips the C flag;
  **Reconcile...** compares the cleared balance to a statement
  balance and marks cleared items R when they agree.
- **Scheduled** — recurring bills and income (weekly, biweekly,
  monthly, quarterly, yearly; monthly clamps the day, so Jan 31
  becomes Feb 28). **Enter now** posts the transaction and advances
  to the next date; **Skip once** just advances. An end date stops
  the series.
- **Budgets** — planned vs actual per category for a month. A
  budget is either every-month or, with **This month only** ticked,
  an override for the month shown. A parent category's actual
  includes its subcategories.
- **Reports** — spending by category (splits included, optional
  rollup to parent), totals by payee, income vs expenses by month,
  and net worth by month end. Text preview, bar chart, CSV export,
  and printing. Transfers never count as income or spending.
- **Import** — CSV, QIF, or OFX/QFX from your bank. For CSV you can
  adjust which column is date/payee/amount/debit/credit and re-read.
  Rows are reviewed before anything is written; duplicates (same
  date, amount and payee, or the same OFX FITID) are flagged and
  skipped unless you tick **Include duplicates**.
- **Accounts / Categories** — add, edit, close, hide. Credit-card
  and loan balances owed are negative. Categories are two levels,
  shown as `Food:Groceries`.

**Back up** (File menu, or the Home tab) writes a dated copy,
`moneydesk-backup-YYYYMMDD-HHMMSS.db`, beside your database. Copy
that file somewhere safe now and then — it is your whole financial
history in one file, which is the point, and also the risk.

## Your data file

One SQLite database. All amounts are integer **cents**, signed
(positive = money in, negative = money out). Dates are ISO text
`YYYY-MM-DD`, months `YYYY-MM`. Schema version 1
(`PRAGMA user_version=1`):

| Table | Contents |
|---|---|
| `_meta` | `app='MoneyDesk'`, `schema='1'` |
| `accounts` | id, name, type (checking/savings/creditcard/cash/loan/investment/other), institution, opening_cents, opening_date, closed, note, seq |
| `categories` | id, name, parent_id, kind (income/expense), hidden, seq |
| `payees` | id, name (unique), last_category_id |
| `transactions` | id, account_id, date, payee_id, payee, category_id, memo, amount_cents, check_number, status (`''`/`C`/`R`), transfer_id, transfer_account_id, import_key |
| `splits` | id, transaction_id, category_id, memo, amount_cents (must sum to the transaction) |
| `scheduled` | id, name, account_id, payee, category_id, amount_cents, memo, frequency, next_date, end_date, active |
| `budgets` | id, category_id, month (`''` = every month), amount_cents |
| `settings` | key, value |

Example: a $61.42 grocery split line is a `splits` row with
`amount_cents = -6142` and the `Food:Groceries` category id; the
parent transaction carries the full receipt total and no category
of its own. A transfer is two `transactions` rows sharing one
`transfer_id`, with opposite amounts and each naming the other
account in `transfer_account_id`.

Because it is plain SQLite, you can inspect or rescue your data
with any SQLite tool, and the Windows version opens the identical
file. Keep the two programs from writing at the exact same moment
if you share the file over a network drive; one at a time is fine.

## Import formats

- **CSV** — header row required. Date/payee/amount/memo/check/
  category columns are guessed from the header names and can be
  remapped on the Import tab. Amounts may be one signed column or a
  debit/credit pair (debit = money out). Dates ISO or M/D/YYYY.
  Quoted fields are honoured.
- **QIF** — `!Type:Bank` and friends; D/T/P/M/N/L records. Split
  lines (S/E/$) are ignored; the T total is imported. A category
  name that does not exist yet is created.
- **OFX/QFX** — `STMTTRN` blocks: DTPOSTED, TRNAMT, NAME, MEMO,
  CHECKNUM, FITID (kept as the duplicate-detection key).

## About passwords — honestly

MoneyDesk has **no database password**. There is no honest
encryption that both the Linux and Windows versions could share
without faking it, so none is faked. The database file is readable
by anyone who can read the file. Protect it the way you protect
other important files: a password on your computer account, disk
encryption if you use it, and backups kept somewhere private. If
that is not enough for your situation, this is the wrong tool —
better to know now.

## For the programmer

`Data.module` (SQLite, schema, backup) and `Logic.module` (every
rule: balances, splits, transfers, scheduled advance/forecast,
budgets, reports, reconcile, import parsers) are GUI-free and
covered by headless tests with hand-computed expected values:

```sh
cp .src/Data.module .src/Logic.module tests/.src/
gbc3 tests && gbx3 tests
```

`FMain.form` is the designer-built window; `FMain.class` is only
wiring. `FPrompt` is the small prompt dialog (reconcile).

## Not yet tested on Brett's machine

Verified here: clean compile, the headless test suite, demo data,
reports from the command line, and the window under a virtual
display (see `screenshot-*.png`). Not yet exercised on a real
desktop: typing and tabbing through the entry fields, the file
open/save dialogs, printing to a physical printer, and importing a
real bank's CSV/QIF/OFX file (banks vary; if yours imports wrong,
send the header row and it can be taught).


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
