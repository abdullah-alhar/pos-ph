# Products

- Type: screen
- Purpose: Find, review and maintain products and stock status.
- Used by: Owner and Cashier.
- How to reach it: Products navigation, Ctrl+3, Low stock list in Search, a low-stock notification, or a Home product shortcut.
- Where the user goes next: Select a product or choose Add product for the editor. Add with AI opens the assistant. Ctrl+2 opens Stock in.
- How often used: daily (workflow estimate).
- Priority for the user: important.

## Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Product | Name and primary barcode | Text | Kitten Food 2 kg; 2000000000015 | Product record | Barcode can be blank |
| Category | Product grouping | Text | Pet food | Product category | Can be empty for incomplete historical records |
| Price | Current catalogue selling price | Rs | 5,450.00 | Product record | No matching entry |
| Stock | Units on hand | Whole number | 12 | Product stock | No matching entry |
| Status | Availability and expiry | Text | Out of stock, Low stock, In stock, Expired stock, Expires soon | Reorder point, units and batch dates | Expiry indicators only apply to qualifying stock |
| Low stock (n) | Number of qualifying products | Whole number | 8 | Active catalogue, reorder and units | Count can be zero |

## Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Filter | Tab or pointer, choose All products, Low stock or Switched off | Reloads matching products | None / both | Only updates the view |
| Search | Type into search field | Refreshes results as input changes | None / both | Nothing |
| Open product | Choose a result | Shows product and stock batches | None / both | Nothing |
| Add product | Ctrl+N or Add product | Opens New product | None / both | Nothing until save |
| Add with AI | Choose action | Opens assistant with a product-entry prompt | AI availability applies | Requires later AI confirmation to save |

## Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Search | Text, optional | Blank | Catalogue search uses name and barcode. Low stock search uses the product name | No direct submission needed |
| Filter | Choice | All products | All products, Low stock, Switched off | Select to apply |

## States

Loading products… appears while loading. “Nothing here” shows “No products match. Change the search or the filter, or add a product.” The load error says “Products could not be loaded. Try refreshing the list.” Offline product work uses shop records. All products is active-only. The standard catalogue query fetches at most 1,000 per search. There is no page-selection action. Successful searches return ranked matches, or alphabetical entries without a search. Low-stock results sort by quantity then name. Editor permissions apply per action.

## Keyboard

Tab and Shift+Tab traverse available actions. No special Delete binding was found. Typing into Product search filters the list. Ctrl+N opens New product. Ctrl+S saves with an editor open. Esc closes the editor. Search has no dedicated scanner timing detection.

## Rules touched

An item with a positive reorder point may be flagged when stock is at or below that point. For example, 2 units at a reorder point of 3 qualifies as low. See [Business rules](../05_BUSINESS_RULES.md).

## Edge cases

1. Zero stock shows “Out of stock”.
2. An inactive product is found through “Switched off”.
3. A product without a barcode can be found by its name.
4. Products can have availability and expiry warnings together.
5. A catalogue with above 1,000 matching results requires more specific searches; there is no paging action.

## Open questions

None identified in source.
