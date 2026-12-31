# MoneyDesk canonical spec (both versions implement exactly this)

Offline-first personal finance. No cloud, no subscription, data in one
SQLite file on the user's machine. Gambas3 (Linux) and VB.NET WinForms
net48 (Windows) open the SAME database file. Authors: Brett Bensley
and Mark Bensley. Support: Venmo @Brett-Bensley-2, PayPal
https://www.paypal.me/BrettBensley or bdbensley@gmail.com.
No business-exclusion text (not QC software).

## Money and dates
- All amounts INTEGER cents. Signed: positive = money in, negative =
  money out. Credit-card/loan balances are normally negative (owed).
- Dates ISO text YYYY-MM-DD. Months YYYY-MM.
- PRAGMA foreign_keys=ON, PRAGMA user_version=1.

## Schema (exact)
_meta(key TEXT PRIMARY KEY, value TEXT)  -- app='MoneyDesk', schema='1'
accounts(id INTEGER PRIMARY KEY, name TEXT NOT NULL, type TEXT NOT NULL,
  institution TEXT, opening_cents INTEGER NOT NULL DEFAULT 0,
  opening_date TEXT, closed INTEGER NOT NULL DEFAULT 0, note TEXT,
  seq INTEGER DEFAULT 0)
  type in: checking, savings, creditcard, cash, loan, investment, other
  liability types: creditcard, loan
categories(id INTEGER PRIMARY KEY, name TEXT NOT NULL,
  parent_id INTEGER REFERENCES categories(id), kind TEXT NOT NULL,
  hidden INTEGER NOT NULL DEFAULT 0, seq INTEGER DEFAULT 0)
  kind: income | expense. UNIQUE(parent_id, name) enforced in code
  (SQLite NULL parent breaks unique index; check in code).
payees(id INTEGER PRIMARY KEY, name TEXT NOT NULL UNIQUE,
  last_category_id INTEGER)
transactions(id INTEGER PRIMARY KEY,
  account_id INTEGER NOT NULL REFERENCES accounts(id),
  date TEXT NOT NULL, payee_id INTEGER, payee TEXT,
  category_id INTEGER, memo TEXT, amount_cents INTEGER NOT NULL,
  check_number TEXT, status TEXT NOT NULL DEFAULT '',
  transfer_id TEXT, transfer_account_id INTEGER, import_key TEXT)
  status: '' uncleared, 'C' cleared, 'R' reconciled.
  transfer: two rows share transfer_id (unique string), opposite
  amounts, category_id NULL, transfer_account_id = other account.
  payee text stored denormalized AND payee_id when known.
splits(id INTEGER PRIMARY KEY,
  transaction_id INTEGER NOT NULL REFERENCES transactions(id) ON DELETE CASCADE,
  category_id INTEGER, memo TEXT, amount_cents INTEGER NOT NULL)
  If splits exist they must sum to transaction amount; category_id
  on the transaction is NULL then.
scheduled(id INTEGER PRIMARY KEY, name TEXT NOT NULL,
  account_id INTEGER NOT NULL, payee TEXT, category_id INTEGER,
  amount_cents INTEGER NOT NULL, memo TEXT, frequency TEXT NOT NULL,
  next_date TEXT NOT NULL, end_date TEXT, active INTEGER NOT NULL DEFAULT 1)
  frequency: weekly, biweekly, monthly, quarterly, yearly
budgets(id INTEGER PRIMARY KEY, category_id INTEGER NOT NULL,
  month TEXT NOT NULL DEFAULT '', amount_cents INTEGER NOT NULL)
  month='' = every month default; 'YYYY-MM' overrides that month.
  UNIQUE(category_id, month). amount = planned spend (positive) for
  expense, planned income (positive) for income.
settings(key TEXT PRIMARY KEY, value TEXT)

## Default categories (seeded once on new DB, user-editable)
Income: Salary, Interest, Other Income
Expense: Housing (Rent/Mortgage, Utilities, Home Repair),
Food (Groceries, Dining Out), Transportation (Fuel, Auto Repair,
Insurance), Health, Shopping, Entertainment, Taxes, Fees, Gifts,
Charity, Education, Miscellaneous
(Parent:child display "Food:Groceries".)

## Core rules (identical both versions, headless-tested)
- Account balance = opening_cents + SUM(amount_cents). Balance-as-of
  date filters date<=asof (opening counts if opening_date<=asof or
  opening_date empty).
- Register: transactions of account sorted date,id with running
  balance starting at opening.
- Add/edit/delete transaction; splits validated sum; payee upserted,
  last_category remembered and offered.
- Transfer create/edit/delete keeps pair consistent (edit amount/date
  on one side mirrors other; delete removes both). Transfers excluded
  from category/payee/income-expense reports and budgets.
- Scheduled: next occurrence advance by frequency (monthly clamps
  day, e.g. Jan 31 -> Feb 28); Enter creates transaction dated
  next_date and advances (deactivate past end_date); Skip advances
  only. Due list = active and next_date <= today+7 (overdue flagged).
- Forecast(account or all, days): current balance + scheduled
  occurrences with next_date..today+days expanded by frequency.
- Budget vs actual(month): per category planned (override else
  default), actual expense = -(sum of negative amounts in category
  incl. splits, transfers excluded), actual income = sum positive.
  Over/under = planned-actual for expense.
- Reports (date range): spending by category (expense, incl splits,
  rollup to parent optional), by payee, income vs expenses by month,
  net worth = sum all account balances (assets positive, liabilities
  negative) and net-worth-by-month-end series computed from data.
  CSV export of any report; print via text report.
- Reconcile(account, statement_date, statement_cents): cleared
  balance = opening + sum(status in C,R and date<=statement_date);
  difference = statement - cleared; zero = reconciled; marking
  reconciled sets C->R for date<=statement_date.
- Import parsers (pure, testable):
  CSV: layout detected from the file (comma/semicolon/tab/pipe,
    header row found after any preamble, or headerless with columns
    inferred from the data); mapping date/payee/amount/memo/check
    columns by header name guess (incl. Withdrawal/Deposit Amount,
    Money Out/In) + explicit mapping; amounts may be one signed
    column or debit/credit pair, DR/CR or trailing minus; dates ISO
    or M/D/YYYY, optionally with a time. Zero-row loads explain
    themselves and point at the mapping boxes.
  QIF: !Type:Bank etc, D/T/P/M/N/L/^ records.
  OFX/QFX: STMTTRN blocks DTPOSTED/TRNAMT/NAME/MEMO/CHECKNUM/FITID.
  Duplicate detection: same account, date, amount_cents, normalized
  payee (or import_key=FITID) -> flagged, skipped by default.
  Import review list before commit (GUI); core returns parsed rows
  with duplicate flags; commit inserts non-duplicates.
- Backup: dated copy moneydesk-backup-YYYYMMDD-HHMMSS.db.
- Demo DB fictional separate; real DB starts clean (seeded categories
  only, no accounts... GUI offers first account). Demo exercises:
  checking+savings+credit card, 2-3 months transactions, splits,
  transfer, scheduled bills (one overdue = abnormal case flagged),
  budgets, a reconciled month.
- Database password: NOT implemented (no honest cross-version
  encryption); README says protect the file/OS account. Do not fake.

## GUI (both)
Tabs/pages: Home (account balances, net worth, due bills), Register
(account picker, grid w/ running balance, entry fields, splits editor,
transfer mode, search/filter, cleared toggle), Scheduled, Budgets,
Reports (type+range, preview text, simple bar chart drawn, print,
CSV), Import (file, mapping for CSV, review grid, commit), plus
Accounts/Categories management, Reconcile dialog, About with authors
+ support + "desktop, not cloud" tagline. Designer-built forms.
Headless flags where feasible: --seed-demo <path>, --report <type>
to stdout/CSV for verification.
