# Choose a backup to restore

- Type: dialog
- Purpose: Select a backup file that is not in the displayed list.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Settings → Backups → Restore from another file….
- Where the user goes next: Returns to the initiating screen unless continuation is stated.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

## Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| File picker | Backup location and available files | VetPOS backup | Starts at the backups folder |

## Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Open | Select a backup file | Continues to Restore this backup? |
| Cancel | Cancel | Stops the restore flow. |

## Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Backup file | Existing file | Required | Open selects it; restore still requires confirmation. |

## States

Available locally. File validity is checked by the restore operation.

## Keyboard

No dedicated shortcut beyond normal dialog navigation. Tab moves between available actions; Escape or Cancel may dismiss the dialog. Scanner input has no dedicated handling here.

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) and [Settings](../09_SETTINGS.md).

## Edge cases

- Cancelling stops restore.
- Existing local file can be selected.
- Selecting a file alone leaves data unchanged.
- Corrupt backup can fail verification.
- Selecting a backup from another disk is possible if accessible.

## Open questions

UNKNOWN: keyboard focus order and native dialog text were not verified on Windows.
