# Import receipt design

- Type: dialog
- Purpose: Choose a file containing a receipt design.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Bill editor → Import.
- Where the user goes next: Returns to the initiating screen unless continuation is stated.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

## Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| File picker | Available receipt-design files | VetPOS receipt design | Provided by the operating system |

## Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Open | Choose one file | Loads chosen content into editor; Save is separate. |
| Cancel | Cancel | Keeps current work. |

## Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Source file | Existing receipt-design file | Required to import | Open accepts a selected file. |

## States

Unavailable files or unusable content can produce “That file is not a valid receipt design.” An imported invalid design may produce “Imported with warning: {reason}”.

## Keyboard

No dedicated shortcut beyond normal dialog navigation. Tab moves between available actions; Escape or Cancel may dismiss the dialog. Scanner input has no dedicated handling here.

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) and [Settings](../09_SETTINGS.md).

## Edge cases

- Cancel keeps current design.
- Valid import becomes an edit.
- A readable empty design may be imported for recovery.
- Required components must still be added before saving.
- Original design can be returned through Undo.

## Open questions

UNKNOWN: keyboard focus order and native dialog text were not verified on Windows.
