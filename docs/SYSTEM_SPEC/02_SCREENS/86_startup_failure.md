# Startup error

| Detail | Description |
|---|---|
| Type | dialog |
| Purpose | Explain the failure and provide a reference for support. |
| Used by | Anyone affected at start |
| How to reach it | An unhandled startup operation fails. |
| Where the user goes next | See actions below. |
| Frequency and priority | Rare, critical. |

## Information shown

- “VetPOS could not start.” followed by recovery instructions or error details.
- The startup error can offer copyable details and a way to open the logs folder.

## Things the user can do

- Close the app. When offered, copy details or open the logs folder.

## Things the user can enter

- None.

## States

- If the normal loading surface is unavailable, a system message is used.

## Keyboard

Enter or Esc closes the startup error when its main action has focus; standard acknowledgment in fallback. See [Keyboard and scanner](../06_KEYBOARD_AND_SCANNER.md).

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) for the limits, default values and examples behind this behavior.

## Edge cases

- Known system problems have tailored wording.
- Unexpected errors can include a shortened diagnostic.
- Startup exits after acknowledgment.
- An error reference is generated.
- Support details depend on how far startup got.

## Open questions

None identified in the source review.
