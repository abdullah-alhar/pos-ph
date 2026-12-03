# Session maintenance

| Detail | Description |
|---|---|
| Type | background process |
| Purpose | Save unfinished work, refresh shop notices and lock an idle session. |
| Used by | Owner and Cashier while signed in |
| How to reach it | Runs as billing changes or as signed-in timers become due. |
| Where the user goes next | See actions below. |
| Frequency and priority | Throughout the shift, important. |

## Information shown

- Draft restore offer on Billing, updated notices, or Lock screen when eligible.

## Things the user can do

- Restore or discard a stored draft. Follow notices. Unlock or switch user after idle lock.

## Things the user can enter

- Inactivity threshold set by owner in Settings.

## States

- Draft changes wait 400 ms before saving. Notices first refresh after 30 seconds then every three minutes. Idle is checked every 30 seconds.

## Keyboard

None. See [Keyboard and scanner](../06_KEYBOARD_AND_SCANNER.md).

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) for the limits, default values and examples behind this behavior.

## Edge cases

- Rapid cart changes postpone the timer.
- Empty carts clear their saved draft.
- Drafts are per user.
- Inactivity setting zero disables auto-lock.
- Background exceptions may be logged without an immediate message.

## Open questions

None identified in the source review.
