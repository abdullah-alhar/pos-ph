# Damaged data support message

| Detail | Description |
|---|---|
| Type | dialog |
| Purpose | Give the operator a support reference and available backup location. |
| Used by | Anyone affected at start |
| How to reach it | No backup, declined startup restore, or failed startup restore. |
| Where the user goes next | See actions below. |
| Frequency and priority | Rare, critical. |

## Information shown

- Paths and reference vary. Failures can say “The backup could not be restored automatically. Call support with this number: {reference}”.

## Things the user can do

- Acknowledge. VetPOS exits.

## Things the user can enter

- None.

## States

- No sales open in this state.

## Keyboard

Use the system’s message acknowledgment control. See [Keyboard and scanner](../06_KEYBOARD_AND_SCANNER.md).

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) for the limits, default values and examples behind this behavior.

## Edge cases

- Declining leaves the damaged file untouched.
- Missing backup skips restoration.
- Failed copy reports its own message.
- The diagnostics reference is generated for the incident.
- Successful startup restore skips this message.

## Open questions

None identified in the source review.
