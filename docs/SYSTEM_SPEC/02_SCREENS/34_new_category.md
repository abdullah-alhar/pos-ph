# New category

- Type: dialog
- Purpose: Create and select a category for the current product.
- Used by: Owner and Cashier.
- How to reach it: Choose New for Category in the Product editor.
- Where the user goes next: On Add, return to the editor and select the new category. Cancel returns without creating it.
- How often used: occasional (workflow estimate).
- Priority for the user: important.

## Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Name | Proposed category | Text | Pet food | User input | Blank before entry |

## Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Add | Enter or choose action | Creates category, refreshes category options and selects it | Both | Category record |
| Cancel | Esc or Cancel | Returns to editor | Both | Nothing |

## Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Name | Text, required | Blank | Trimmed, 1–60 characters. “Enter a name (60 letters at most).” | Add |

## States

Works offline. A duplicate yields “"[name]" already exists.” The category save error is presented by the app after the initial prompt has closed.

## Keyboard

Tab and Shift+Tab stay within the dialog. Enter submits from an input; Esc cancels. Space can activate a focused action. No separate scanner routing was found. Focus starts on Name.

## Rules touched

Saved categories are available immediately and are not tied to the later product save. Category options follow configured order then name. See [Business rules](../05_BUSINESS_RULES.md).

## Edge cases

1. A blank name is rejected.
2. Whitespace is stripped.
3. More than 60 characters are rejected.
4. A duplicate cannot be created.
5. Closing the product draft after creating a category leaves the saved category available.

## Open questions

None identified in source.
