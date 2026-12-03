# Bill draft autosave

- **Type** background process
- **Purpose** Keep the current unpaid cart recoverable for the signed-in user.
- **Used by** Owner or cashier
- **How to reach it** Runs after current bill totals change, or when an action explicitly saves the draft.
- **Where the user goes next** Restore the unfinished bill when offered after opening Billing.
- **How often used** Every sale (estimated).
- **Priority** Critical.

## Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Recovery data | Items, prices, quantities and discounts | 2 units and a whole-bill discount | Stored per user as an unfinished cart. |

## Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Recover | Via Billing | — | Restore the unfinished bill when offered after opening Billing. | The user can also choose to start new. |

## Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| None | — | — | — |

## States

Save is queued 400 ms after the most recent bill recalculation. Empty cart removes the draft. Periodic save errors are logged. The background process itself has no direct user interaction.

## Keyboard

The process has no keyboard inputs. Use Billing to recover an unfinished bill.

## Rules touched

See [business rules](../05_BUSINESS_RULES.md).

## Edge cases

- Frequent edits reschedule the save.
- Empty cart clears the persisted draft.
- Each signed-in user can have a distinct draft.
- Customer details, notes and replacement context are outside the cart payload.
- An interruption before the deferred write can lose the latest changes.

## Open questions

UNKNOWN: The exact last successfully persisted cart after a real interruption was not tested.
