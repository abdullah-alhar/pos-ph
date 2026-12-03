# Void bill #[number]?

- Type: dialog
- Purpose: Record a reason for undoing a completed bill and warn that money must be returned to the customer.
- Used by: Owner and Cashier.
- How to reach it: Select a Completed bill in Reports → Bills, then choose Void bill.
- Where the user goes next: Submission by a Cashier opens Owner approval. For an Owner it proceeds directly to void the bill.
- How often used: rare (workflow estimate).
- Priority for the user: critical.

## Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Bill number and amount | Sale targeted for reversal | Number and Rs | Bill #112 · Rs 1,000.00 | Selected bill | Never |
| Consequence | Retains the bill marked VOIDED, restores its items to stock and tells the user to give the money back | Text | “Give the money back to the customer.” | Void workflow | Never |

## Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Void bill | Enter or choose action | Validates reason; approval or void follows | This is a confirmation / both, with Owner approval for Cashier | Void status, reason and inventory changes only on completed void |
| Cancel | Esc or Cancel | Same bill remains selected | Both | Nothing |

## Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Reason | Text, required | Blank | Minimum three characters. “Write why (e.g. "customer returned all items").” | Void bill |

## States

Works offline. Success says “Bill #[number] voided. Stock is back.” An already voided or missing bill returns an error. Cancelling approval also leaves the bill unvoided.

## Keyboard

Tab and Shift+Tab stay within the dialog. Enter submits from an input; Esc cancels. Space can activate a focused action. No separate scanner routing was found. Focus starts on Reason.

## Rules touched

Void returns sold inventory to its batches where recorded and retains the historical bill as Voided. For example, two units originally sold add two units back. Any cash refund is handled by the cashier. See [Business rules](../05_BUSINESS_RULES.md).

## Edge cases

1. Empty and two-character reasons fail.
2. The void action is unavailable for a bill already marked Voided.
3. A Cashier who cancels PIN entry never voids the bill.
4. A concurrent void is rejected.
5. Reprint remains available after reversal.

## Open questions

None identified in source.
