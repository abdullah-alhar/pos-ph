# Saved receipt versions

- Type: dialog
- Purpose: Pick a past receipt design to restore into the editor.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Bill editor → Versions.
- Where the user goes next: Returns to the initiating screen unless continuation is stated.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

## Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Version choices | Date/time and change description for a snapshot | Before save; AI: {summary} | Up to 30 saved snapshots |

## Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Select version | Choose a listed version | Loads it into the editor; Save is separate. |
| Cancel | Cancel | Keeps current work. |

## Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Version | One saved snapshot | Required to restore | Choose to continue. |

## States

If there are no saved versions the app reports “No saved versions yet. Versions are saved automatically when you save or apply changes.” without opening the choices.

## Keyboard

No dedicated shortcut beyond normal dialog navigation. Tab moves between available actions; Escape or Cancel may dismiss the dialog. Scanner input has no dedicated handling here.

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) and [Settings](../09_SETTINGS.md).

## Edge cases

- Empty history yields a message.
- Recent AI edits can have before and after records.
- Restore allows further manual editing.
- Restoring a version does not restore shared shop details.
- Previously exported files are unaffected.

## Open questions

UNKNOWN: keyboard focus order and native dialog text were not verified on Windows.
