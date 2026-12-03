# Restore the unfinished bill?

- **Type** dialog
- **Purpose** Recover a draft after the app closes or power goes off.
- **Used by** Owner or cashier
- **How to reach it** Open Billing for the first time in a signed-in session with a saved nonempty draft and no current items.
- **Where the user goes next** Load the saved draft into Billing.
- **How often used** Occasional (estimated).
- **Priority** Important.

## Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Draft summary | Unit count and total | A bill with 2 item(s), Rs 950.00, was not finished (the app closed or the power went off). | Most recent saved draft for this user |

## Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Restore bill | Pointer or keyboard | Enter | Load the saved draft into Billing. | The saved items and discounts return. |
| Start new | Pointer or keyboard | — | Decline restoration and clear the saved draft. | Removes the saved draft for this user. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

## Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| None | — | — | — |

## States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. The question is omitted when no saved draft exists. Esc declines the recovery and therefore also clears the saved draft.

## Keyboard

Enter restores. Esc declines and clears the saved draft. The dialog accepts no scanner input.

## Rules touched

See [business rules](../05_BUSINESS_RULES.md).

## Edge cases

- Another user’s draft is not offered.
- An empty saved draft is ignored.
- An in-progress bill prevents the offer.
- Recent edits inside the save interval may be missing.
- Customer and note metadata are outside the saved cart.

## Open questions

UNKNOWN: Whether a particular crash falls before or after the queued write depends on timing.
