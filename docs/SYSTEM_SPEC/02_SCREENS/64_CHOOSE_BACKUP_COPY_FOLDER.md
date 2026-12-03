# Choose a folder for a second copy (e.g. a USB drive)

- Type: dialog
- Purpose: Select an optional second backup destination.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Settings → Backups → Choose….
- Where the user goes next: Returns to the initiating screen unless continuation is stated.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

## Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Folder chooser | Available destinations | USB drive or another disk | Provided by the operating system |

## Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Select folder | Confirm | Fills the destination on the form; Save backup settings is separate. |
| Cancel | Cancel | Keeps the existing field value. |

## Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Destination | Directory path, optional in Settings | Provide if a second copy is wanted | Confirm populates the form. |

## States

Local chooser is available offline. An empty second destination can be saved.

## Keyboard

No dedicated shortcut beyond normal dialog navigation. Tab moves between available actions; Escape or Cancel may dismiss the dialog. Scanner input has no dedicated handling here.

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) and [Settings](../09_SETTINGS.md).

## Edge cases

- Cancel changes nothing.
- Saving with blank disables second copy.
- Selecting does not save automatically.
- A selected removable drive may later be unavailable.
- The local backup is still the primary copy.

## Open questions

UNKNOWN: keyboard focus order and native dialog text were not verified on Windows.
