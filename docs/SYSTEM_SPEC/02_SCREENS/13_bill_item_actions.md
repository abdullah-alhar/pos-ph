# Bill item actions menu

- **Type** popup menu
- **Purpose** Change or remove one selected sale item.
- **Used by** Owner or cashier
- **How to reach it** Use the contextual menu on a bill item, or invoke it with an item selected and focus outside the scan input.
- **Where the user goes next** Open Quantity.
- **How often used** Occasional (estimated).
- **Priority** Important.

## Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Selected item actions | Actions for a single item | Change quantity, Change price, Item discount, Remove item | Change price has an owner permission reason where required. |

## Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Change quantity | Pointer or keyboard | F3 | Open Quantity. | Signed-in user. |
| Change price | Pointer or keyboard | F4 | Open Price. | Owner. |
| Item discount | Pointer or keyboard | F5 | Open item discount. | Signed-in user. |
| Remove item | Pointer or keyboard | Delete | Remove or ask for confirmation, then return to Billing. | Setting determines confirmation. |

## Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| None | — | — | — |

## States

Menu applies only when an item is selected. Owner-only pricing is disabled for cashiers. Available offline.

## Keyboard

Menu keys navigate options. The operation shortcuts also work in Billing in their documented context.

## Rules touched

See [business rules](../05_BUSINESS_RULES.md).

## Edge cases

- No selected item opens the Billing actions menu.
- Pointer invocation identifies the item under it.
- Quantity may be constrained by stock.
- Removal may invalidate a bill discount.
- Cancelling a confirmation keeps the item.

## Open questions

No unresolved behavior identified by source review.
