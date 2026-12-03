# Notifications

| Detail | Description |
|---|---|
| Type | notification |
| Purpose | Find shop conditions requiring action. |
| Used by | Owner and Cashier; some notices are owner-only |
| How to reach it | Choose Notifications or run it from Search. |
| Where the user goes next | See actions below. |
| Frequency and priority | Daily and as issues arise, important. |

## Information shown

| Item | Meaning and source | Type and format | Example | When absent |
|---|---|---|---|---|
| Attention count | Warning or danger notices currently available | Whole number | 2 | Absent at zero |
| Notice contents | Notice title and linked details from stock, held bill age, verified backup age or today’s activity | List | No backup for more than 2 days | Empty when no current notices |
| Clear state | No notices found | Text | All clear | Only when list is empty |

## Things the user can do

| Action | Key or pointer | Result | Confirmation and stored effect |
|---|---|---|---|
| Open Notifications | Choose Notifications or find through Search | Refreshes current notices | No settings written |
| Follow notice | Tab and Enter or pointer | Opens Products, Billing, Settings or Reports | Owner required for backup destination |
| Close | Choose Close | Returns to prior work | Esc conflict described below |

## Things the user can enter

- None.

## States

- “All clear” and “Nothing needs attention: stock and backups are fine.” when there are no notices. Failed refresh is recorded internally.

## Keyboard

Search via Ctrl+K outside Billing; “Close” is available with Tab/Enter. Esc advertised; see open question. See [Keyboard and scanner](../06_KEYBOARD_AND_SCANNER.md).

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) for the limits, default values and examples behind this behavior.

## Edge cases

- Held notice can exist with warning count zero.
- Low/zero stock are grouped separately.
- Descriptions list up to three distinct names plus remaining count.
- Missing backups matter for owner only.
- No expiry notice here, although Home and Reports show expiry.

## Open questions

CONFLICT C01. Notifications advertises Esc, but the signed-in Esc handler checks Search, Help and the account menu and does not check Notifications alone.
