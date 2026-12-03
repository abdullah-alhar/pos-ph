# Held bills

- **Type** dialog
- **Purpose** Restore a bill saved temporarily by a cashier.
- **Used by** Owner or cashier
- **How to reach it** Choose Held in Billing, or open the held-bill notification.
- **Where the user goes next** Load into Billing and remove from the held list.
- **How often used** Occasional (estimated).
- **Priority** Important.

## Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Held bills | Label, total, unit count, time and cashier | Counter pickup · Rs 950.00, 3 item(s) · held 14:35 by Kavi | From oldest held entry to newest |

## Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Recall bill | Pointer or keyboard | Enter | Load into Billing and remove from the held list. | The held count updates. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

## Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Held bill | Required choice | First entry selected. | Choose by arrow keys or pointer. |

## States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. “There are no held bills.” appears instead when empty. A nonempty cart must be cleared, paid or held first.

## Keyboard

First held bill is selected. ↑ and ↓ select another. Enter recalls and Esc cancels.

## Rules touched

See [business rules](../05_BUSINESS_RULES.md).

## Edge cases

- The creator of a held bill can be missing and name appears empty.
- An unlabeled bill is shown as Bill.
- A bill recalled meanwhile gives “That held bill is gone (someone recalled it).”
- Unreadable data can give “That held bill could not be read.”
- Payment still checks current stock after recall.

## Open questions

No unresolved behavior identified by source review.
