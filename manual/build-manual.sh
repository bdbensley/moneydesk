#!/bin/sh
# Build the MoneyDesk instruction manual PDF from moneydesk-manual.html.
# Uses the newsletter WeasyPrint venv; recreate with:
#   python3 -m venv ~/workspace/.tools/newsvenv && ~/workspace/.tools/newsvenv/bin/pip install weasyprint
set -e
cd "$(dirname "$0")"
~/workspace/.tools/newsvenv/bin/python -m weasyprint moneydesk-manual.html moneydesk-manual.pdf
cp moneydesk-manual.pdf ~/workspace/your_files/moneydesk-manual.pdf
pdfinfo moneydesk-manual.pdf | grep -E 'Pages|Page size'
