# Export receipt design

- Type: dialog
- Purpose: Choose a location for a copy of the working design.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Bill editor → Export.
- Where the user goes next: Returns to the initiating screen unless continuation is stated.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

## Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Destination file | Operating system save location | VetPOS receipt design | Provided by the operating system |

## Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Save | Choose destination | Writes current design, then shows “Receipt design exported.” |
| Cancel | Cancel | Returns without exporting. |

## Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Destination | File name and location | Required to export | Save confirms. |

## States

Export works offline. The export path does not run the normal Save validation first.

## Keyboard

No dedicated shortcut beyond normal dialog navigation. Tab moves between available actions; Escape or Cancel may dismiss the dialog. Scanner input has no dedicated handling here.

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) and [Settings](../09_SETTINGS.md).

## Edge cases

- Existing destination may require an operating system prompt.
- Cancelling creates no export.
- An invalid working design can be exported.
- Pending proposal is separate from the working design.
- Export leaves the saved receipt unchanged.

## Open questions

UNKNOWN: keyboard focus order and native dialog text were not verified on Windows.
