# Use the selected design?

- Type: dialog
- Purpose: Confirm using a named receipt template.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Choose a built-in or saved template in Bill editor.
- Where the user goes next: Returns to the initiating screen unless continuation is stated.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

## Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Template name | Included in confirmation question | Use the Classic design? | Changes with selection |

## Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Use design | Confirm | Loads the selected template; Undo available. |
| Cancel | Cancel | Keeps the working design. |

## Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Decision | Confirmation choice | Confirmation required to load | Use design confirms. |

## States

Available offline. A missing custom template cannot be loaded.

## Keyboard

No dedicated shortcut beyond normal dialog navigation. Tab moves between available actions; Escape or Cancel may dismiss the dialog. Scanner input has no dedicated handling here.

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) and [Settings](../09_SETTINGS.md).

## Edge cases

- Classic can be accepted.
- Declining keeps current edits.
- Custom names appear in the question.
- An accepted change is undoable.
- Save is separate from choosing.

## Open questions

UNKNOWN: keyboard focus order and native dialog text were not verified on Windows.
