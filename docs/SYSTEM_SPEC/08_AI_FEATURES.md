# AI features

AI starts disabled. Owners configure the service in [Settings](09_SETTINGS.md#ai-service). Billing, local stock work, reports and manual receipt editing operate independently of AI.

## Entry points and roles

| Entry | Who | Reach and purpose |
| --- | --- | --- |
| [AI Assistant](02_SCREENS/59_AI_ASSISTANT.md) | Owners and cashiers | Home, signed-in navigation or Ctrl+7 opens the session conversation. |
| [AI Assistant in current work](02_SCREENS/60_AI_ASSISTANT_IN_CURRENT_WORK.md) | Owners and cashiers | Ctrl+J, global Ask AI, command search or Billing’s Ask AI opens the same conversation with active work context. |
| Add with AI | Owners | Products opens the contextual conversation with “Add these products: ” entered for review. |
| [Design with AI](02_SCREENS/51_DESIGN_WITH_AI.md) | Owners | Bill editor requests and previews a proposed receipt change. |
| Test AI | Owners | Settings → AI assistant tests the selected service and key without saving them. Testing is available while the global assistant switch is off. |

General chat history is shared between its two entry points during one signed-in session. New chat clears it. The user can dictate a question, edit the transcription and request playback of the latest answer on supported computers.

## Shop lookups

| Lookup | Facts returned | Limits and roles |
| --- | --- | --- |
| Sales summary | Shop date, queried dates, bills including voided count, units, sales, discounts, average bill, and payments by method | Both roles. Cashier breakdown limited to owners and 30 entries. |
| Product sales | Product, dates, bills and units, sales and discounts | Both roles. Profit is owner-only. Defaults to 30 days including today. |
| Best-selling products | Names, units and sales | Both roles. Default 10, allowed 1–30. |
| Expiry | Product, expiry date, quantity and days remaining | Both roles. Default 30 days, allowed 1–90. Up to 30 batches plus count. |
| Categories | Names and product counts | Both roles. Up to 50 entries plus count. |
| Low stock | Product names, stock and reorder levels | Both roles. Up to 30 entries plus count. |
| Product search | Name, barcode, category, selling price, stock, generic name and available quantities per price | Both roles. Search length 1–200 characters. Up to eight matches and 15 price options per match. |
| Bill by number | Status, date/time, cashier, note, subtotal, discounts, total, paid, change, purchased items and payment methods/amounts | Both roles. Positive bill number required. |
| Find bills | Bill number, status, date/time, cashier, units, methods and total | Both roles. Defaults to today and 20 matches, allowed 1–50. |
| Held bills | Label, cashier, item count, total and date/time | Both roles. Up to 25 entries plus count. |
| Stock value | Product count, out-of-stock count, total units, value at selling prices and leading categories by units | Both roles. Cost value and potential profit owner-only. Up to ten leading categories. |
| Suppliers and deliveries | Supplier names, phone, address, and recent delivery number, date and item count | Both roles. Delivery costs owner-only. Up to 30 suppliers and ten deliveries. |
| Changes | Date/time, action, user, explanation and previous/new values | Both roles for price and discount history. Owner search can query general activity. Up to 30 entries, dates default to today. |
| Product batches | Name, total stock, batch identifier, quantity, expiry and selling price | Both roles. Batch cost owner-only. |
| Shop information | Name, phone, address, currency, printer mode and paper width, backup schedule and AI provider | Both roles. The provider key is excluded. |
| Profit | Sales, cost of goods sold, profit, margin percentage and sales/profit per product | Owners only. Up to ten products. |
| Open an area of VetPOS | Destination actions in an answer | Both roles for allowed areas. Profit, Bill editor and Settings destinations are owner-only. Up to four distinct links in a reply. |

The assistant is instructed to look up actual shop figures. It can also answer general questions, draft messages, calculate discounts and translate between English, Tamil, Sinhala and Singlish. Generated wording and accuracy depend on the selected service. Translation in chat is independent of the app’s language.

## Data sent and recorded

- Billing context can include the customer name and phone, bill note, total and up to 15 items, or the number and total of a just-completed bill. Products can supply the filter, search and selection. Stock in can supply supplier, invoice and quantity counts. Reports can supply selected dates, report and bill total. Bill editor can supply paper width, component count and unsaved-state indicator. Settings can supply the selected section.
- The selected service receives the question, recent conversation, available work context and lookup results. Existing bill notes and supplier contact information can therefore go to that service. Settings advises keeping passwords, payment details and other private information out of chat.
- General chat sends up to ten recent non-error messages, each limited to 3,000 characters. A new question has an 8,000-character limit, at most six service exchanges, up to ten calls per exchange, and an overall 60-second deadline. Applicable date-range queries stop at about one year.
- Local AI activity stores the user, question, service/model, elapsed time, status, answer and lookup or change names. This is separate from the conversation shown during the session.
- Receipt requests send the new instruction and a description of the working design. They do not send the bill selected for the preview as a sales lookup. There are at most five exchanges and up to 12 proposed operations per exchange.
- Connection testing uses a 45-second limit. Individual exchanges have provider-dependent limits of 30 seconds for Google Gemini and 90 seconds for other services, subject to earlier overall cancellation where applicable.

## Owner approval

| Proposal | Information to review | Effect after approval |
| --- | --- | --- |
| Create category | Category name | Creates the named category. |
| Create products | Names and selling prices, plus optional barcodes, category, unit, cost, reorder level and expiry tracking | Creates up to 100 entries per proposal. Pack sizes are separate products. Entries missing a name or selling price can be skipped. |
| Change one product | Matched product and changes to name, category, selling price, cost, reorder level or active status | Product is checked again. A requested category can be created during the operation. |
| Remove one product | Matched product and proposed removal | Unused products can be deleted. Products with bills or stock history are taken off sale. |
| Add stock | Matched products, quantity, optional cost and selling price, optional invoice | Records up to 100 entries. This method supplies no supplier, batch identifier or expiry. A changed selling price can apply to all on-hand stock of a product. |
| Correct stock | Matched batch, proposed quantity change and reason | Updates the batch under the ordinary stock correction rules. |
| Edit a bill design | Rendered preview and description of changes | Apply updates the working design. Save uses that design for future receipts. Discard clears the proposal. |

General chat proposals remain pending until an owner confirms. Up to five proposals can be offered per reply. Confirm all changes tries each pending proposal individually, so outcomes can vary across one group. Permission is checked again when the change is saved.

The receipt helper can add, edit, remove or reorder receipt components, use a built-in receipt design, reduce paper use or change either receipt message. The proposed design must use known component types and include visible Items and Total. A response with advice but no design change appears as a reply.

## Availability and examples

| Scenario | Outcome |
| --- | --- |
| AI switched off | “The AI assistant is switched off. The owner can switch it on in Settings → AI.” New requests stop. |
| Hosted service unavailable | The AI workflow shows a connection or provider error. The main work remains available. |
| Local service reachable | General chat and receipt AI can use the local provider without an internet connection. |
| Owner asks “What is running low?” | A lookup can return stock and offer the low stock list. Illustrative answer: “Flea comb: 2 on hand, reorder at 4.” |
| Cashier asks “What was our profit this month?” | The shop’s profit data is withheld. |
| Owner asks “Create puppy food 1 kg at Rs 1,800 and 3 kg at Rs 4,900.” | Two separate products can be proposed for confirmation. |

**CONFLICT:** Applying an existing receipt proposal revalidates its content and leaves the AI switch unchecked. Confirming an existing general proposal rechecks owner permission and leaves that switch unchecked. Both features check the switch when starting a new request.

**UNKNOWN:** Live provider access, generated answers, speech on target hardware and keyboard-only proposal approval.
