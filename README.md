# MoneyDesk

Your money, on your desktop — not in someone else's cloud. MoneyDesk
is offline-first personal finance in the spirit of Microsoft Money:
no subscription, no account to create, no data leaving your machine.
Your finances live in one file you own.

![MoneyDesk register](linux/screenshot-register.png)

**What it does:** accounts (checking, savings, credit card, cash,
loan, investment), a Money-style register with categories, payees,
splits and transfers, scheduled bills and deposits with a cash-flow
forecast, monthly budgets with budget-vs-actual, reports (spending by
category and payee, income vs. expenses, net worth), statement
reconciliation, and import of bank files — CSV, QIF, and OFX/QFX —
with review and duplicate detection. Dated backups, and a fictional
demo database to explore first.

**Two versions, one database.** Windows (Visual Basic .NET, Windows
7 SP1/10/11) and Linux (Gambas3) open the same SQLite database file,
so you can start on one and continue on the other.

A full 37-page instruction manual in the classic style is included
(`manual/moneydesk-manual.pdf`).

**One honest note:** the database file itself has no password —
protect it like any important file, with your computer's own sign-in
and backups.

## Download

Ready-to-run packages are on the
[Releases page](https://github.com/bdbensley/moneydesk/releases):
`moneydesk-windows-distribution.zip`,
`moneydesk-distribution.zip` (Linux), and `moneydesk-manual.pdf`.

## Build from source

- **Linux:** install Gambas 3 (`sudo apt install gambas3
  gambas3-gb-db gambas3-gb-db-sqlite3`), then open `linux/` in the
  Gambas IDE or compile with `gbc3`. See `linux/README.md`.
- **Windows:** open `windows/MoneyDesk.sln` in Visual Studio
  (.NET Framework 4.8). See `windows/README.md`.

The shared database schema is specified in `SPEC.md`.

## License

MoneyDesk is dual-licensed under the MIT License and the Apache License, Version 2.0. You may use, modify, and distribute it under the terms of either license — see `LICENSE-MIT` and `LICENSE-APACHE`. Copyright (c) 2026 Brett Bensley and Mark Bensley.

By Brett Bensley and Mark Bensley. Support our efforts with a
contribution: Venmo @Brett-Bensley-2, or PayPal
https://www.paypal.me/BrettBensley or bdbensley@gmail.com.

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
