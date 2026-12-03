# Search

| Detail | Description |
|---|---|
| Type | popup menu |
| Purpose | Find destinations and common actions by typing words. |
| Used by | Owner and Cashier, with role-filtered actions |
| How to reach it | Select Search or use its shortcut outside Billing. |
| Where the user goes next | See actions below. |
| Frequency and priority | As needed, important. |

## Information shown

| Item | Meaning and source | Type and format | Example | When absent |
|---|---|---|---|---|
| Command results | Available actions whose title or category contains all typed words | Ordered list of title, category and shortcut | New bill · Billing · Ctrl+N | Empty when no matches |
| Selected command | First match initially, or user’s current selection | Action choice | Backup now | Absent without matches or permission |

## Things the user can do

| Action | Key or pointer | Result | Confirmation and stored effect |
|---|---|---|---|
| Find an action | Ctrl+K outside Billing or choose Search | Prompts for search | No change to records |
| Run action | Up/Down then Enter, or choose with pointer | Opens or runs selected action | Any side effect follows the selected action |
| Dismiss | Esc | Returns to current work | No change to records |

## Things the user can enter

| Field | Type and required | Default | Limits and validation | Enter |
|---|---|---|---|---|
| Type a screen or an action… | Optional text | Blank | Terms ignore case. All terms must match. | Run selected match |

## States

- Starts with available commands and first selected. A query with no matches leaves no selected action. Offline access depends on selected action.

## Keyboard

Ctrl+K; Up or Down cycles results; Enter runs selected action; Esc closes. See [Keyboard and scanner](../06_KEYBOARD_AND_SCANNER.md).

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) for the limits, default values and examples behind this behavior.

## Edge cases

- An empty query lists all eligible commands.
- Searches ignore case.
- Repeating Home can produce duplicate results.
- Billing uses Ctrl+K for Add customer.
- No action runs when Enter is pressed with no match.

## Open questions

None identified in the source review.
