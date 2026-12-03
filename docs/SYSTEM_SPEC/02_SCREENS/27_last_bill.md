# Last bill #{number}

- **Type** dialog
- **Purpose** Inspect the latest saved bill of the signed-in user and reprint it.
- **Used by** Owner or cashier
- **How to reach it** Invoke Open last bill from Billing.
- **Where the user goes next** Return to Billing and send a reprint.
- **How often used** Occasional (estimated).
- **Priority** Important.

## Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Bill identity | Number, date and time, cashier and status | Last bill #1001 · 02/12/2026 14:35 · Cashier: Kavi | Latest saved sale of the current user |
| Items | Quantity, name and saved total | 2 × Puppy food — Rs 950.00 | Historical sale items |
| Total / Paid / Change | Saved monetary values | Total: Rs 950.00 · Paid: Rs 950.00 · Change: Rs 50.00 | Original sale data |
| Note | Optional saved free text | Note: Customer: Nila | Shown when present. |

## Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Reprint (COPY) | Pointer or keyboard | Enter | Return to Billing and send a reprint. | No change to original sale. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

## Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| None | — | — | — |

## States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. If none, “There is no saved bill yet.” If data disappeared, “That bill could not be found.” Voided bills are labeled “VOIDED”.

## Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

## Rules touched

See [business rules](../05_BUSINESS_RULES.md).

## Edge cases

- A signed-in user with no sales gets no dialog.
- A voided latest sale can be inspected and reprinted.
- There is no note if it was blank.
- The cashier record can be absent.
- Printer failure preserves the original sale.

## Open questions

No unresolved behavior identified by source review.
