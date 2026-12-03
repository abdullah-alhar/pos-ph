# Reset to Classic?

- Type: dialog
- Purpose: Confirm replacing the working receipt with the built-in design.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Bill editor → Reset Classic.
- Where the user goes next: Returns to the initiating screen unless continuation is stated.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

## Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Explanation | Consequence and reversal | You can undo with Ctrl+Z. | Always |

## Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Reset to Classic | Confirm | Loads Classic in the editor; Undo remains available. |
| Cancel | Cancel | Keeps the working design. |

## Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Decision | Confirmation choice | Confirmation required to replace design | Use the named action. |

## States

Confirmation available offline. No changes have been saved at confirmation time.

## Keyboard

No dedicated shortcut beyond normal dialog navigation. Tab moves between available actions; Escape or Cancel may dismiss the dialog. Scanner input has no dedicated handling here.

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) and [Settings](../09_SETTINGS.md).

## Edge cases

- Cancel leaves edits as-is.
- Reset replaces the working design.
- Ctrl+Z restores the prior design.
- Saving subsequently changes future receipts.
- A prior design missing required pieces can be recovered this way.

## Open questions

UNKNOWN: keyboard focus order and native dialog text were not verified on Windows.
