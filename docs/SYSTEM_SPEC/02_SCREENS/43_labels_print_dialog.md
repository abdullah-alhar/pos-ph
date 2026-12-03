# Print labels — choose printer

- Type: dialog
- Purpose: Choose the printer and submit the prepared label job.
- Used by: Owner and Cashier.
- How to reach it: Choose Print labels or Ctrl+P in Labels when the effective copy count is above zero.
- Where the user goes next: Confirm to produce Labels print output, or cancel back to Labels.
- How often used: occasional (workflow estimate).
- Priority for the user: critical.

## Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Printer | System printer choices and preferences | System-provided | Sticker printer | Printers available to the operating system | No installed device |

## Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Print | System action | Sends prepared labels | This is the confirmation / both | Label print job |
| Cancel | System action | Returns to Labels | Both | Nothing |

## Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Printer and preferences | System choices | System default | Labels sends all prepared pages; page range selection is disabled | System behavior |

## States

The chooser requires no internet for a local printer. Success text identifies the number of labels and the chosen printer. A print error is handled by the app. An app success message reports submission only.

## Keyboard

The operating system supplies keyboard behavior. Actual printer preferences and keyboard traversal were not exercised.

## Rules touched

Paper type comes from Labels and the selected device needs the corresponding media. This action prints all effective copies. See [Business rules](../05_BUSINESS_RULES.md).

## Edge cases

1. Zero copies prevent opening the chooser.
2. Cancel leaves the draft available.
3. System choices depend on installed devices.
4. Missing barcode can yield a warning without preventing the chooser.
5. Multiple sheets or roll labels are submitted as one job.

## Open questions

UNKNOWN: System chooser wording, initial focus, default printer and behavior without installed printers depend on equipment and were not run.
