# Printing and hardware

| Output | Where it comes from | Paper, destination and content |
|---|---|---|
| Sale receipt or copy | Pay, Billing history, Reports history | Receipt paper 80 mm or 58 mm. Uses current design and printer settings. Configuration can include shop name/contact/mark, receipt number, date/time, cashier, items, quantities, prices and discounts, subtotal, discount, total, payment method/amount/reference, change, note, custom text, separators, code, copy and void indicators. See receipt screen specifications for exact fields and limits. |
| Test receipt | Settings → Printer and Bill editor | Uses synthetic sale data. Editor test saves first; Settings test uses the currently saved receipt design with current printer form values. |
| Barcode labels | Labels | A4 with 24 at 70 × 37 mm, 40 at 52.5 × 29.7 mm, or 65 at 38.1 × 21.2 mm. Roll options 50 × 25 mm and 38 × 25 mm. Options include shop name, product name, price and barcode. Selected product and requested copies determine each printed label. |
| PDF report | Reports → Export PDF | File formatted for printing, including shop name, report title, period, summaries and details appropriate to the report. |
| Spreadsheet report | Reports → Export Excel | File with report scope and fields. Printing is performed outside VetPOS. |

A receipt printer can be a Windows-installed compatible printer, a reachable network receipt printer or a local output file for proofing. Network connection defaults to 9100 and times out after five seconds. Device settings include paper capacity, cut, feed, drawer pulse and original copies. Copies are clamped to 1–3 and reprints send one. Cash drawer pulse is optional for original receipts containing cash, once per receipt set. Owner manual pulse requires a Windows or network printer mode. Physical compatibility depends on the printer and attached drawer.

A missing Windows receipt printer choice prompts “Choose the receipt printer in Settings → Printer.” A connection failure says “The printer did not answer. Check it is on, has paper and is connected.” with detail when available. Successful sale data remains saved. Automatic printing can skip when no device is configured. Labels use the system printing chooser. A valid 13-digit retail code uses EAN-13. Other supported text uses Code 128. If encoding fails, the printed value can be plain text. Standard receipt reprints use current shop identity and receipt definition with stored transaction details. Real receipts omit batch and expiry from prepared item content even where the receipt definition supports them. Its dedicated customer field says Walk-in.

Keyboard-emulating scanners work as text entry. Set the scanner to send Enter. No other scanner interface or device compatibility list was found.
