# Automatic updates

| Detail | Description |
|---|---|
| Type | background process |
| Purpose | Check for an available version and prepare it without interrupting an active till. |
| Used by | Runs for signed-in shop users; Settings are owner-only |
| How to reach it | Starts checking after sign-in when idle, and periodically thereafter. |
| Where the user goes next | See actions below. |
| Frequency and priority | Periodic, occasional. |

## Information shown

- A prepared version shows “Update ready. Restart when you finish work.” Manual checks show progress and errors.

## Things the user can do

- The user can restart when work is done or choose Later. The owner can check manually or cancel a manual check.

## Things the user can enter

- Update feed and automatic check preference.

## States

- About 10 seconds after sign-in if eligible, then every two hours. Automatic activity stops when the till becomes busy; next eligible retry is scheduled.

## Keyboard

None. See [Keyboard and scanner](../06_KEYBOARD_AND_SCANNER.md).

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) for the limits, default values and examples behind this behavior.

## Edge cases

- Offline remote feed can fail quietly.
- A local feed can work if reachable.
- Installed copy is needed.
- Active dialog makes automatic work ineligible.
- A downloaded version waits for a verified backup before installation.

## Open questions

None identified in the source review.
