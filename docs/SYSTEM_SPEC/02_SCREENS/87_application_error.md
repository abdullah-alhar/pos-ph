# Application error

| Detail | Description |
|---|---|
| Type | notification |
| Purpose | Explain problems during a session. |
| Used by | Anyone using the affected operation |
| How to reach it | An action fails or reaches general error handling. |
| Where the user goes next | See actions below. |
| Frequency and priority | As needed, important. |

## Information shown

- Business errors use specific wording. Known failures can include a reference; unexpected errors can say “That did not work, but your data is safe. Try again; if it repeats, tell support: {reference}.”

## Things the user can do

- Correct the stated problem, retry, or note the support reference. Acknowledge the fallback system message if shown.

## Things the user can enter

- None.

## States

- AI connectivity problems use warnings. Background task failures may only be logged.

## Keyboard

No special key for transient notices; acknowledge a system message if needed. See [Keyboard and scanner](../06_KEYBOARD_AND_SCANNER.md).

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) for the limits, default values and examples behind this behavior.

## Edge cases

- Missing printer differs from low disk space.
- Repeated failures can produce separate references.
- Background failure may have no immediate notice.
- Before normal notifications initialize, an error can use a system message.
- The message does not guarantee the affected action finished.

## Open questions

None identified in the source review.
