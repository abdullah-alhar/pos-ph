# Uninstall VetPOS?

- Type: dialog
- Purpose: Confirm removing the app and optionally removing its shop data.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Settings → About, updates & uninstall → Uninstall VetPOS….
- Where the user goes next: Returns to the initiating screen unless continuation is stated.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

## Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Consequence | App closes and is removed | VetPOS will close and be removed from this PC. | Always |
| Data choice | Whether data is also removed | Also delete the shop’s data (products, bills, backups). A copy is saved to Documents first. | Always |

## Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Uninstall | Confirm | Verifies installed copy and creates backup before removal; optional data removal is separately gated. |
| Cancel | Cancel | Leaves app and data alone. |

## Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Also delete shop data | On/off; defaults off | Optional | Selected on confirmation. |

## States

Portable copy sends the user to the system’s app list and reports that it was not installed with Setup. Unexpected files in the data folder prevent automatic deletion and a copy is kept in Documents.

## Keyboard

No dedicated shortcut beyond normal dialog navigation. Tab moves between available actions; Escape or Cancel may dismiss the dialog. Scanner input has no dedicated handling here.

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) and [Settings](../09_SETTINGS.md).

## Edge cases

- Cancel leaves app installed.
- Default keeps shop data.
- Checked option creates a copy in Documents first.
- Extra content can prevent automatic deletion.
- App closes if installed uninstall starts.

## Open questions

UNKNOWN: keyboard focus order and native dialog text were not verified on Windows.
