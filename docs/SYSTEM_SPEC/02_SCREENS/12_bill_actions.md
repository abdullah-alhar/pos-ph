# Billing actions menu

- **Type** popup menu
- **Purpose** Reach sale-history, customer, product-price, drawer, lock and clear actions.
- **Used by** Owner or cashier
- **How to reach it** Use the contextual menu for Billing outside a selected item, or invoke it while the scan input has focus.
- **Where the user goes next** Open Past bills.
- **How often used** Occasional (estimated).
- **Priority** Important.

## Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Available actions | Eight Billing operations | Past bills; Edit last bill; Reprint last bill; Add customer; Check product price; Open cash drawer; Lock screen; Clear bill | Actions with role requirements indicate “Owner permission needed”. |

## Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Past bills | Pointer or keyboard | F7 | Open Past bills. | Signed-in user. |
| Edit last bill | Pointer or keyboard | Ctrl+E | Open latest own bill in edit mode. | Owner. |
| Reprint last bill | Pointer or keyboard | F10 | Print latest own bill. | Signed-in user. |
| Add customer | Pointer or keyboard | Ctrl+K | Open Add customer. | Optional sale metadata. |
| Check product price | Pointer or keyboard | Ctrl+P | Open product lookup. | No change to bill. |
| Open cash drawer | Pointer or keyboard | Ctrl+D | Request hardware and record action. | Owner. |
| Lock screen | Pointer or keyboard | Ctrl+Shift+L | Open lock workflow. | Current draft is retained for the user. |
| Clear bill | Pointer or keyboard | Ctrl+Delete | Ask for confirmation. | Records successful clearing. |

## Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| None | — | — | — |

## States

Available during Billing whether or not the bill has items. Restricted actions are disabled here. Available offline.

## Keyboard

Use menu navigation, Enter and Esc. Open with Menu or Shift+F10.

## Rules touched

See [business rules](../05_BUSINESS_RULES.md).

## Edge cases

- An owner can request the drawer.
- A cashier sees the permission reason for the drawer.
- An empty bill gives “The bill is already empty.”
- A cashier with no own sale cannot reprint last.
- Price lookup does not add the product.

## Open questions

No unresolved behavior identified by source review.
