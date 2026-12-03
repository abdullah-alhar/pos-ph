# Data folder unavailable

| Detail | Description |
|---|---|
| Type | dialog |
| Purpose | Tell the user why startup stopped before opening shop data. |
| Used by | Anyone opening VetPOS |
| How to reach it | Launch when the shop data folder cannot be created or initialized. |
| Where the user goes next | See actions below. |
| Frequency and priority | Rare, critical. |

## Information shown

- “VetPOS cannot create its data folder.” followed by system details.

## Things the user can do

- Acknowledge. VetPOS exits.

## Things the user can enter

- None.

## States

- The system details depend on the failing operation.

## Keyboard

Use the system’s message acknowledgment control. See [Keyboard and scanner](../06_KEYBOARD_AND_SCANNER.md).

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) for the limits, default values and examples behind this behavior.

## Edge cases

- Missing but writable folder is created.
- Access denied can block startup.
- Existing accessible folder proceeds normally.
- No user is signed in yet.
- The dialog does not offer a location chooser.

## Open questions

None identified in the source review.
