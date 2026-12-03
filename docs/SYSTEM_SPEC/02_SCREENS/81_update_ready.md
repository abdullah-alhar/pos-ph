# Update ready

| Detail | Description |
|---|---|
| Type | notification |
| Purpose | Let the user restart at a safe point after an update is ready. |
| Used by | Signed-in Owner and Cashier |
| How to reach it | A new version finishes downloading. |
| Where the user goes next | See actions below. |
| Frequency and priority | When a release is available, occasional. |

## Information shown

- “Update ready. Restart when you finish work.” Version is available in additional help text.

## Things the user can do

- “Later” dismisses the prompt; it can install on exit. “Restart now” saves the current billing draft and creates a backup before applying the update and reopening.

## Things the user can enter

- None.

## States

- The reminder is absent before a version is ready and after dismissal. “The update installs by itself the next time VetPOS closes.” is shown after Later.

## Keyboard

Tab then Enter on Later or Restart now. See [Keyboard and scanner](../06_KEYBOARD_AND_SCANNER.md).

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) for the limits, default values and examples behind this behavior.

## Edge cases

- Open billing draft is saved before manual restart.
- If draft save fails, restart does not proceed.
- If backup fails, update is deferred.
- Portable builds do not self-update.
- Local feeds may be reachable without internet.

## Open questions

None identified in the source review.
