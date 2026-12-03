# Restore this backup?

- Type: dialog
- Purpose: Confirm replacing current shop data with a backup.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Settings → Backups → Restore on a backup, or choose an external backup file.
- Where the user goes next: Returns to the initiating screen unless continuation is stated.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

## Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Backup name and consequence | Selected file and replacement scope | All data is replaced with {file}. A copy of today’s data is saved first, so this can be undone. VetPOS restarts after. | Always |

## Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Restore | Confirm | Tries to verify and replace data after making a safety copy; success opens Data restored. |
| Cancel | Cancel | Leaves current data unchanged. |

## Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Decision | Restore or cancel | Confirmation required | Use Restore to proceed. |

## States

Restore works locally. Failed verification or failed replacement reports an error; success prompts restart.

## Keyboard

No dedicated shortcut beyond normal dialog navigation. Tab moves between available actions; Escape or Cancel may dismiss the dialog. Scanner input has no dedicated handling here.

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) and [Settings](../09_SETTINGS.md).

## Edge cases

- Cancel avoids replacement.
- Selected file is named.
- Invalid data can be refused.
- A safety copy is created first.
- Users sign in again after restart.

## Open questions

UNKNOWN: keyboard focus order and native dialog text were not verified on Windows.
