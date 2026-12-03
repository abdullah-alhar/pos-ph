# Test receipt

| Detail | Description |
|---|---|
| Type | Print output |
| Purpose | Check that receipt content prints with the intended device and paper. |
| Used by | Owner through Settings or Bill editor. |
| How to reach it | Choose Test print in Bill editor, or Test receipt in the Printer section of Settings. |
| Where the user goes next | Remain in the current screen, check output and make corrections as needed. |
| Frequency and priority | Setup and troubleshooting, occasional. |

## Information shown

| Item | Meaning and source | Example | When available |
|---|---|---|---|
| Shop name, receipt number, date, cashier | Name from the shop setting and example sale data | Bill 1043, Nimal | Selected receipt components can include them |
| Items and amounts | Four example items and their amounts | Example total Rs 13,360.00 | When Items and Total are included |
| Tender and change | Synthetic cash amount and change | Cash Rs 14,000.00, change Rs 640.00 | When included in design |
| Copy indication | Test uses the reprint state | COPY | Where implemented by the current receipt settings |

## Things the user can do

| Action | How | Outcome |
|---|---|---|
| Send a test | Tab or choose the test action, then activate | One output using the saved receipt definition |
| Correct and try again | Change printer or receipt settings, then repeat | A new test output. Editor test saves first |

## Things the user can enter

No input specific to the test output. The initiating screen supplies receipt and printer choices.

## States

Test output is synthetic and needs the chosen device or file destination. None selected, invalid design, missing printer or failure can produce a warning. File mode reports where output was saved.

## Keyboard

Tab to the action and use Enter or Space, subject to focus. No dedicated test shortcut was found.

## Rules touched

See [Printing and hardware](../07_PRINTING_AND_HARDWARE.md).

## Edge cases

- Missing connection mode is rejected by either initiating workflow.
- Editor test validates required receipt content before proceeding.
- Editor test saves changes before sending.
- A test does not create a sale or move stock.
- Printer settings can select local file output even with no physical printer.

## Open questions

UNKNOWN: Physical device output, script rendering, and focus order have not been tested.
