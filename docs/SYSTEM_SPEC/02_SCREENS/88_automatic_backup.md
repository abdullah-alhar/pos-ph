# Automatic backup

| Detail | Description |
|---|---|
| Type | background process |
| Purpose | Keep a recent verified copy of shop records. |
| Used by | Runs for the shop; owners manage configuration |
| How to reach it | Starts after application services start, then checks periodically. |
| Where the user goes next | See actions below. |
| Frequency and priority | Once per eligible calendar day while running, important. |

## Information shown

- Backup details and time are available to owners in Settings. An overdue verified backup can appear under Notifications.

## Things the user can do

- Owner can make a manual backup, configure an extra destination or restore a selected copy.

## Things the user can enter

- Daily backup choice, retained count, optional extra destination.

## States

- First check after 20 seconds, then hourly. The scheduler skips when today already has an automatic backup. Internal failure logging may be the immediate result.

## Keyboard

None. See [Keyboard and scanner](../06_KEYBOARD_AND_SCANNER.md).

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) for the limits, default values and examples behind this behavior.

## Edge cases

- Disabled schedule skips automatic backups.
- Old backups are pruned by kind and setting.
- Extra destination can be unavailable.
- A pre-update/pre-restore copy is separate from normal copies.
- Backup work does not require sign-in.

## Open questions

None identified in the source review.
