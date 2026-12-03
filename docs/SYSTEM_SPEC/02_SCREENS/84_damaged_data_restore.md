# Damaged shop data recovery

| Detail | Description |
|---|---|
| Type | dialog |
| Purpose | Offer startup recovery using the most recent backup file by write time. |
| Used by | Anyone opening this copy before sign-in |
| How to reach it | Open an application instance that detects damaged data. |
| Where the user goes next | See actions below. |
| Frequency and priority | Rare, critical. |

## Information shown

- “The shop’s database file is damaged, so VetPOS cannot open it safely.” Restore offer gives backup timestamp and support reference.

## Things the user can do

- Yes moves damaged data aside, copies the chosen backup and tries to restart. No leads to support instructions. No backup leads directly to support instructions.

## Things the user can enter

- None.

## States

- Automatic restoration can fail and leave a support reference. The known damaged files are retained under a different name if moved successfully.

## Keyboard

Choose Yes or No through the system dialog. See [Keyboard and scanner](../06_KEYBOARD_AND_SCANNER.md).

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) for the limits, default values and examples behind this behavior.

## Edge cases

- A backup must exist to see Yes/No.
- The latest file is selected only from the standard backup location.
- A previous backup can omit newer work.
- Startup recovery does not demand owner sign-in.
- The next startup rechecks restored data.

## Open questions

None identified in the source review.
