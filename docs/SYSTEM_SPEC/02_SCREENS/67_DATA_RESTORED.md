# Data restored

- Type: dialog
- Purpose: Tell the owner that restored data will be loaded after restart.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Confirm Restore and wait for successful replacement.
- Where the user goes next: Returns to the initiating screen unless continuation is stated.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

## Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Completion | Next step after successful restore | VetPOS will now restart to load the restored data. | After a successful restore only |

## Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Acknowledge | Dismiss completion | App requests restart and shuts down the current process. |

## Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Acknowledgment | Single action | No data entry | Dismiss to continue. |

## States

Reached only on successful data replacement.

## Keyboard

No dedicated shortcut beyond normal dialog navigation. Tab moves between available actions; Escape or Cancel may dismiss the dialog. Scanner input has no dedicated handling here.

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) and [Settings](../09_SETTINGS.md).

## Edge cases

- Failed restore never opens this message.
- Restored data is loaded after restart.
- Previous session ends.
- Source backup remains available.
- Safety copy preserves the replaced data.

## Open questions

UNKNOWN: keyboard focus order and native dialog text were not verified on Windows.
