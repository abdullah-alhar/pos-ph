# Unsupported system

| Detail | Description |
|---|---|
| Type | dialog |
| Purpose | Explain why VetPOS cannot start. |
| Used by | Anyone opening VetPOS |
| How to reach it | Launch on an unsupported system. |
| Where the user goes next | See actions below. |
| Frequency and priority | Rare, critical. |

## Information shown

- “VetPOS needs Windows 10 (version 1809 or newer) or Windows 11. Please update Windows.” or “VetPOS needs 64-bit Windows.”

## Things the user can do

- Acknowledge the notice. The application exits.

## Things the user can enter

- None.

## States

- A supported machine proceeds to normal startup.

## Keyboard

Use the system’s message acknowledgment control. See [Keyboard and scanner](../06_KEYBOARD_AND_SCANNER.md).

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) for the limits, default values and examples behind this behavior.

## Edge cases

- Old Windows fails first.
- Non-64-bit Windows fails the second check.
- A supported machine proceeds.
- No session is opened.
- This dialog does not repair the environment.

## Open questions

None identified in the source review.
