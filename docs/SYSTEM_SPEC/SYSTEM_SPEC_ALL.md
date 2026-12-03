# VetPOS system specification

## Contents

- [VetPOS system overview](#vetpos-system-overview)
- [Users, roles and permissions](#users-roles-and-permissions)
- [Screen and workflow inventory](#screen-and-workflow-inventory)
- [Individual specifications](#individual-specifications)
- [User flows](#user-flows)
- [Data model](#data-model)
- [Business rules](#business-rules)
- [Keyboard and scanner](#keyboard-and-scanner)
- [Printing and hardware](#printing-and-hardware)
- [AI features](#ai-features)
- [Settings](#settings)
- [Alerts and notifications](#alerts-and-notifications)
- [Offline work, updates and backups](#offline-work-updates-and-backups)
- [User-visible wording](#user-visible-wording)
- [Sample data](#sample-data)
- [Functional constraints](#functional-constraints)
- [Feature status](#feature-status)
- [Screen briefs](#screen-briefs)
- [Self-check](#self-check)

## VetPOS system overview

VetPOS 1.1.1 is a Windows point-of-sale system for veterinary pharmacies, pet shops and general retail. Staff identify products by barcode or name, prepare bills, take payment, hold and resume work, and issue receipts. Owners also oversee pricing, stock deliveries, expiry and reports, and manage staff, backups, printing, receipt content and optional AI. Core work uses local data. AI needs its configured provider and remote updates need a reachable feed. Money is in Sri Lankan rupees. The working date format is DD/MM/YYYY.

Priorities and intervals are workflow estimates.

| Priority | Cashier job | Frequency | Owner job | Frequency |
|---|---|---|---|---|
| 1 | Add sale items by barcode or name | Every sale | Keep the till working and resolve checkout issues | Throughout the day |
| 2 | Check quantity, price, stock and total | Every sale | Maintain product names, prices and medicine details | As products change |
| 3 | Take payment and give change | Every sale | Record deliveries, batches, dates and suppliers | Each delivery |
| 4 | Issue a receipt and start a new bill | Every sale | Resolve low stock, expiry and count discrepancies | Daily |
| 5 | Correct an item or apply a discount | During sales | Check sales, payment mix and recent bills | Daily |
| 6 | Look up a product, shelf price or barcode | As needed | Review discounts, price changes, voids and profit | Daily or weekly |
| 7 | Hold and recall a bill | During interruptions | Approve voids, returns and replacements | As needed |
| 8 | Sign in, lock or switch users | Each shift or break | Verify and restore backups | Routine and exceptional |
| 9 | Find and reprint a bill | As needed | Manage staff access | When staff change |
| 10 | Enter stock or print labels | When assigned | Configure receipts, devices, updates and AI | At setup and as needed |

## Users, roles and permissions

| Action | Owner | Cashier |
|---|---|---|
| Home, Billing, Products, Stock in, Labels, general Reports and AI Assistant | Yes | Yes |
| Sell, adjust quantity, enter customer details, discount, take split tender, hold and recall | Yes | Yes |
| Change current-bill selling price, direct Edit last bill shortcut, manually open cash drawer | Yes | Owner permission required |
| Find and reprint a stored bill | Yes | Yes |
| Latest bill in Billing | Latest own bill | Latest own bill |
| Edit or return items from Past bills, void from Reports | Reason required | Owner PIN and reason required |
| Add or edit products and categories, enter stock and manage suppliers | Yes | Yes |
| Remove products or correct stock by hand | Yes | Owner permission required |
| Profit, report cost totals and Activity log | Yes | Restricted in Reports |
| Bill editor, Settings, AI and device configuration, staff management and backup restore | Yes | Restricted |
| Change own PIN | Yes | Yes |
| Ask general AI and use allowed read functions when enabled | Yes | Yes, role restrictions apply |
| Protected AI changes and receipt design assistance | Yes, confirmation as applicable | Restricted |
| Restart for a downloaded update | Yes | Yes |

First setup creates an Owner when there are no accounts. At least one active Owner must remain. Username is 2–40 letters, digits, periods, underscores or hyphens. Full name is required and at most 80 characters after trimming. A PIN uses 4–8 ASCII digits. Up to eight active accounts appear for selection, with typed usernames available. The latest signed-in account may be suggested.

Wrong username, PIN or disabled account counts as failure for that username. Five failures impose a 30-second wait. Successful sign-in resets attempts. Unlock requires the same active user’s PIN and has its own five-attempt, 30-second wait. Switching users attempts a draft save and returns to sign-in. The next user has a separate draft. Owner approval for bill changes uses a separate PIN check and records the approver where applicable.

## Screen and workflow inventory

94 documented entries. Included functions are listed by their user-facing name where available.

| Name | Type | Specification |
|---|---|---|
| VetPOS startup | screen | [Open](#vetpos-startup) |
| Set up your shop | screen | [Open](#set-up-your-shop) |
| Sign in | screen | [Open](#sign-in) |
| Lock screen | screen | [Open](#lock-screen) |
| Home | screen | [Open](#home) |
| Search | popup menu | [Open](#search) |
| Keyboard shortcuts | dialog | [Open](#keyboard-shortcuts) |
| Notifications | notification | [Open](#notifications) |
| Signed-in account | popup menu | [Open](#signed-in-account) |
| Billing | screen | [Open](#billing) |
| Product suggestions | popup list | [Open](#product-suggestions) |
| Billing actions menu | popup menu | [Open](#billing-actions-menu) |
| Bill item actions menu | popup menu | [Open](#bill-item-actions-menu) |
| Take payment | dialog | [Open](#take-payment) |
| Past bills | dialog | [Open](#past-bills) |
| Restore the unfinished bill? | dialog | [Open](#restore-the-unfinished-bill) |
| Which price? — {product} | dialog | [Open](#which-price--product) |
| Quantity — {product} | dialog | [Open](#quantity--product) |
| Price — {product} | dialog | [Open](#price--product) |
| Discount — {product} | dialog | [Open](#discount--product) |
| Bill discount | dialog | [Open](#bill-discount) |
| Remove this item? | dialog | [Open](#remove-this-item) |
| Start a new bill? | dialog | [Open](#start-a-new-bill) |
| Clear the current bill? | dialog | [Open](#clear-the-current-bill) |
| Hold this bill | dialog | [Open](#hold-this-bill) |
| Held bills | dialog | [Open](#held-bills) |
| Last bill #{number} | dialog | [Open](#last-bill-number) |
| Add customer | dialog | [Open](#add-customer) |
| Check product price | dialog | [Open](#check-product-price) |
| Price lookup | dialog | [Open](#price-lookup) |
| Pick batch — {product} | dialog | [Open](#pick-batch--product) |
| Finish this bill first | dialog | [Open](#finish-this-bill-first) |
| Change bill {number}? | dialog | [Open](#change-bill-number) |
| Return items from bill {number}? | dialog | [Open](#return-items-from-bill-number) |
| Owner approval | dialog | [Open](#owner-approval) |
| Add note to bill | dialog | [Open](#add-note-to-bill) |
| {Product name} | dialog | [Open](#product-name) |
| Sale receipt | print output | [Open](#sale-receipt) |
| Bill draft autosave | background process | [Open](#bill-draft-autosave) |
| Products | screen | [Open](#products) |
| New product / product name | screen | [Open](#new-product--product-name) |
| Add this product? / Save the changes? | dialog | [Open](#add-this-product--save-the-changes) |
| Replace the barcode? | dialog | [Open](#replace-the-barcode) |
| New category | dialog | [Open](#new-category) |
| Remove [product name]? | dialog | [Open](#remove-product-name) |
| Change expiry date | dialog | [Open](#change-expiry-date) |
| Change stock of this batch | dialog | [Open](#change-stock-of-this-batch) |
| Stock in | screen | [Open](#stock-in) |
| Stock in product matches | popup menu | [Open](#stock-in-product-matches) |
| New supplier | dialog | [Open](#new-supplier) |
| New price for [product name] | dialog | [Open](#new-price-for-product-name) |
| Labels | screen | [Open](#labels) |
| Labels product matches | popup menu | [Open](#labels-product-matches) |
| Print labels — choose printer | dialog | [Open](#print-labels--choose-printer) |
| VetPOS labels | print output | [Open](#vetpos-labels) |
| Reports | screen | [Open](#reports) |
| Report product matches | popup menu | [Open](#report-product-matches) |
| Void bill #[number]? | dialog | [Open](#void-bill-number) |
| Owner approval — void bill | dialog | [Open](#owner-approval--void-bill) |
| Reports — save exported report | dialog | [Open](#reports--save-exported-report) |
| Export PDF — report | print output | [Open](#export-pdf--report) |
| Export Excel — report | export output | [Open](#export-excel--report) |
| Bill editor | screen | [Open](#bill-editor) |
| Design with AI | screen | [Open](#design-with-ai) |
| Reset to Classic? | dialog | [Open](#reset-to-classic) |
| Use the selected design? | dialog | [Open](#use-the-selected-design) |
| Save design as template | dialog | [Open](#save-design-as-template) |
| Import receipt design | dialog | [Open](#import-receipt-design) |
| Export receipt design | dialog | [Open](#export-receipt-design) |
| Saved receipt versions | dialog | [Open](#saved-receipt-versions) |
| Choose the shop logo | dialog | [Open](#choose-the-shop-logo) |
| AI Assistant | screen | [Open](#ai-assistant) |
| AI Assistant (current work) | dialog | [Open](#ai-assistant-current-work) |
| Settings | screen | [Open](#settings) |
| Add a user | dialog | [Open](#add-a-user) |
| Change {full name} | dialog | [Open](#change-full-name) |
| Choose a folder for a second copy (e.g. a USB drive) | dialog | [Open](#choose-a-folder-for-a-second-copy-eg-a-usb-drive) |
| Choose a backup to restore | dialog | [Open](#choose-a-backup-to-restore) |
| Restore this backup? | dialog | [Open](#restore-this-backup) |
| Data restored | dialog | [Open](#data-restored) |
| Uninstall VetPOS? | dialog | [Open](#uninstall-vetpos) |
| Receipt draft autosave | background process | [Open](#receipt-draft-autosave) |
| Change my PIN | dialog | [Open](#change-my-pin) |
| Update ready | notification | [Open](#update-ready) |
| Unsupported system | dialog | [Open](#unsupported-system) |
| Data folder unavailable | dialog | [Open](#data-folder-unavailable) |
| Damaged shop data recovery | dialog | [Open](#damaged-shop-data-recovery) |
| Damaged data support message | dialog | [Open](#damaged-data-support-message) |
| Startup error | dialog | [Open](#startup-error) |
| Application error | notification | [Open](#application-error) |
| Automatic backup | background process | [Open](#automatic-backup) |
| Automatic updates | background process | [Open](#automatic-updates) |
| Session maintenance | background process | [Open](#session-maintenance) |
| Test receipt | print output | [Open](#test-receipt) |

## Individual specifications

### VetPOS startup

| Detail | Description |
|---|---|
| Type | screen |
| Purpose | Report startup progress until first setup or sign-in is ready. |
| Used by | Anyone opening VetPOS |
| How to reach it | Open the application. |
| Where the user goes next | See actions below. |
| Frequency and priority | Each launch, critical. |

#### Information shown

| Item | Meaning and source | Type and format | Example | When absent |
|---|---|---|---|---|
| Starting services… | App services are starting | Status text | Starting services… | Once startup advances |
| Opening database… | Opens and verifies saved shop records | Status text | Opening database… | After opening finishes |
| Preparing sign-in… | Chooses existing sign-in or first setup | Status text | Preparing sign-in… | Once the destination opens |
| Opening the till for {full name}… | Signed-in person is entering the till | Status text | Opening the till for Nimal… | Except during sign-in transition |

#### Things the user can do

| Action | Key or pointer | Result | Confirmation and stored effect |
|---|---|---|---|
| Wait for startup | None | Set up your shop or Sign in opens | No confirmation |
| Open a second copy | Windows launch | Existing active copy can receive focus | No confirmation and no new work session |

#### Things the user can enter

- None.

#### States

- New data opens first setup. Existing accounts lead to Sign in. Offline startup is supported.

#### Keyboard

No entry during normal load. See [Keyboard and scanner](#keyboard-and-scanner).

#### Rules touched

See [Business rules](#business-rules) for the limits, default values and examples behind this behavior.

#### Edge cases

- Second launch activates the running copy.
- Missing data folder is created when accessible.
- Setup is opened when there are no accounts.
- Low disk space warns after start.
- Startup failures can end the session.

#### Open questions

None identified in the source review.

### Set up your shop

| Detail | Description |
|---|---|
| Type | screen |
| Purpose | Create the shop identity and first owner account. |
| Used by | First owner during initialization |
| How to reach it | Open VetPOS when there are no stored accounts. |
| Where the user goes next | See actions below. |
| Frequency and priority | Once per new store, critical. |

#### Information shown

| Item | Meaning and source | Type and format | Example | When absent |
|---|---|---|---|---|
| The shop | Prompts for shop identity | Text | The shop | Always present during setup |
| The owner’s account | Prompts for the initial account | Text | Your name, Username, PIN | Always present during setup |
| Sample catalogue option | Requests optional training data | Yes/no | Add 24 sample products | Always present during setup |

#### Things the user can do

| Action | Key or pointer | Result | Confirmation and stored effect |
|---|---|---|---|
| Create and start | Choose action or Enter from confirmation PIN | Opens Home as the new owner when fields pass | PIN confirmation required; creates owner, saves shop name and conditionally creates sample data |

#### Things the user can enter

| Field | Type and required | Default | Limits and validation | Enter |
|---|---|---|---|---|
| Shop name | Required text | Blank | Enter the shop's name. | Next field |
| Your name | Required text | Blank | Enter your name. Maximum 80 after trimming. | Next field |
| Username | Required text | owner | 2–40 letters, digits, periods, underscores or hyphens. | Next field |
| PIN (4–8 digits) | Required secret | Blank | A PIN is 4 to 8 digits. | Next field |
| Same PIN again | Required secret | Blank | The two PINs are not the same. | Create and start |
| Add 24 sample products | Optional choice | Off | Applied only if catalogue is empty. | Next control |

#### States

- Errors include “Enter the shop’s name.” (source uses a straight apostrophe), “Enter your name.”, “A PIN is 4 to 8 digits.” and “The two PINs are not the same.” Offline setup uses local data.

#### Keyboard

Enter advances focus and submits from Same PIN again. Tab moves between controls. See [Keyboard and scanner](#keyboard-and-scanner).

#### Rules touched

See [Business rules](#business-rules) for the limits, default values and examples behind this behavior.

#### Edge cases

- An existing account prevents first-owner creation.
- Empty shop is rejected.
- Empty owner name is rejected.
- Different PINs are rejected.
- An existing catalogue prevents optional sample insertion.

#### Open questions

None identified in the source review.

### Sign in

| Detail | Description |
|---|---|
| Type | screen |
| Purpose | Identify the user and open the till with that user’s permissions. |
| Used by | Active Owner and Cashier accounts |
| How to reach it | Start with stored accounts, log out, or choose “Sign in as someone else” from the locked screen. |
| Where the user goes next | See actions below. |
| Frequency and priority | Start of a shift and staff changes, critical. |

#### Information shown

| Item | Meaning and source | Type and format | Example | When absent |
|---|---|---|---|---|
| Shop name | Identity from saved shop settings | Text | Happy Paws Vet Shop | May be blank in incomplete setup |
| Account names and roles | Active users only, ordered by role then name; initial choice can be latest prior login | List of full name and role | Nimal · Cashier | Typed mode or more than eight active users |
| PIN prompt | Signed-in identity choice and current mode | Text | Enter the PIN for Nimal | Changes to Enter your PIN when the username is typed |
| Failure notice | Local sign-in validation or waiting period | Text | Too many wrong PINs. Wait 30 seconds. | Until failure |

#### Things the user can do

| Action | Key or pointer | Result | Confirmation and stored effect |
|---|---|---|---|
| Choose user | Pointer, or horizontal arrows when PIN has focus | Changes the staff identity and clears typed PIN | No change to account |
| Use typed username | Choose the available mode | Shows username input | No change to account |
| Sign in | Enter from PIN or choose Sign in | Opens Home when valid | Records sign-in time and activity |

#### Things the user can enter

| Field | Type and required | Default | Limits and validation | Enter |
|---|---|---|---|---|
| Username | Required text unless supplied by selection | Selected or blank | Choose your name. / Type your username. | Focus PIN |
| PIN | Required secret | Blank | Type your PIN. Wrong username or PIN reports remaining attempts. | Sign in |

#### States

- Invalid attempts show remaining tries. Five failed attempts lock that username for 30 seconds. Disabled account can produce “This account is switched off. Ask the owner.” Offline sign-in uses local accounts.

#### Keyboard

Digits and Backspace edit PIN; Enter submits; Esc clears a nonempty PIN; horizontal arrows switch account while PIN has focus. See [Keyboard and scanner](#keyboard-and-scanner).

#### Rules touched

See [Business rules](#business-rules) for the limits, default values and examples behind this behavior.

#### Edge cases

- No selected account prompts for one.
- Empty PIN prompts for a PIN.
- More than eight active accounts uses typed usernames.
- Failed attempts are remembered within the running app.
- Successful login records the sign-in time.

#### Open questions

None identified in the source review.

### Lock screen

| Detail | Description |
|---|---|
| Type | screen |
| Purpose | Suspend access while preserving the current till session. |
| Used by | Current signed-in Owner or Cashier |
| How to reach it | Use Lock screen or wait for the configured inactivity period. |
| Where the user goes next | See actions below. |
| Frequency and priority | Breaks and shift changes, critical. |

#### Information shown

| Item | Meaning and source | Type and format | Example | When absent |
|---|---|---|---|---|
| Account | Current session identity | Text | Nimal | No session means lock is not shown |
| PIN notice | Unlock hint or validation | Text | Wrong PIN. 4 tries left. | No failure notice before attempt |

#### Things the user can do

| Action | Key or pointer | Result | Confirmation and stored effect |
|---|---|---|---|
| Unlock | Type PIN and press Enter | Resumes the current account and cart | Successful verification required |
| Switch user | Sign in as someone else | Attempts to save draft and returns to Sign in | Former account’s draft stays separate |

#### Things the user can enter

| Field | Type and required | Default | Limits and validation | Enter |
|---|---|---|---|---|
| PIN | Required current user secret | Blank | Active account verification; 5 failures trigger 30-second wait. | Unlock |

#### States

- Wrong PIN reports tries remaining. Five failures cause a 30-second wait. Switching accounts stays available. No network is needed.

#### Keyboard

Enter submits PIN. Esc clears a nonempty PIN. Ctrl+L from signed-in screens except Billing. Ctrl+Shift+L in Billing. See [Keyboard and scanner](#keyboard-and-scanner).

#### Rules touched

See [Business rules](#business-rules) for the limits, default values and examples behind this behavior.

#### Edge cases

- Zero configured inactivity minutes disables auto-lock.
- Repeated requests while locked do nothing.
- Unlock does not replace the cart.
- Disabled account cannot unlock.
- Switching users does not transfer the former user’s draft.

#### Open questions

None identified in the source review.

### Home

| Detail | Description |
|---|---|
| Type | screen |
| Purpose | See today’s shop position and reach work that needs attention. |
| Used by | Owner and Cashier; destinations follow role visibility |
| How to reach it | Sign in, select Home or use its shortcut. |
| Where the user goes next | See actions below. |
| Frequency and priority | Each sign-in and throughout the day, important. |

#### Information shown

| Item | Meaning and source | Type and format | Example | When absent |
|---|---|---|---|---|
| Date | Shop’s current business date | Weekday and DD/MM/YYYY | Wednesday, 02/12/2026 | Available from the clock |
| Sales today | Today’s sale overview | Rs with two decimals | Rs 14,250.00 | A dash can appear while loading |
| Bills today | Today’s counted bills | Whole number | 21 | A dash can appear while loading |
| Low stock | Count across eligible low stock products | Whole number | 8 | A dash can appear while loading |
| Stock attention | Up to five low-stock results with name, stock and reorder point | List | Puppy feed, 2 units, reorder at 5 | No qualifying products |
| Expiry attention | Up to five upcoming expiry entries from the 30-day query | Product, date, time remaining | Example medicine, 22/12/2026 | No qualifying batches |
| Held bills | Up to five from held list with identifying label, time and amount | List | Courier pickup, Rs 8,700.00 | No held bills |
| Recent bills | Up to five from the past seven days through today, sorted by saved sale order | Bill number, tender, amount | 105, Cash, Rs 900.00 | No matching bills |

#### Things the user can do

| Action | Key or pointer | Result | Confirmation and stored effect |
|---|---|---|---|
| Start sale or open work destination | Ctrl+1 for Billing; choose or use destination key | Opens matching area | Owner-only destinations hidden for Cashier |
| See stock or expiry details | Choose alert or product | Opens filtered Products or Reports | No change to shop records |
| Recall held bill | Select held bill | Opens Billing and recalls as applicable | May require replacing active bill |
| See recent bill | Choose a recent bill | Opens Reports → Bills with matching number | No change to shop records |

#### Things the user can enter

- None.

#### States

- Loading can show a dash before values arrive. “Stock levels and expiry dates look healthy.” applies when no such entries are listed. “No bills yet. Start a sale.” is available for an empty bill list. Errors can offer Retry.

#### Keyboard

Ctrl+0; arrows move among destination choices; Tab and Enter navigate and activate. See [Keyboard and scanner](#keyboard-and-scanner).

#### Rules touched

See [Business rules](#business-rules) for the limits, default values and examples behind this behavior.

#### Edge cases

- A zero-sales day can show zero.
- Low stock count can exceed its five displayed entries.
- A held bill can need confirmation before replacing a current bill.
- Restricted destinations are omitted.
- Old bills outside the recent range may still be found elsewhere.

#### Open questions

None identified in the source review.

### Search

| Detail | Description |
|---|---|
| Type | popup menu |
| Purpose | Find destinations and common actions by typing words. |
| Used by | Owner and Cashier, with role-filtered actions |
| How to reach it | Select Search or use its shortcut outside Billing. |
| Where the user goes next | See actions below. |
| Frequency and priority | As needed, important. |

#### Information shown

| Item | Meaning and source | Type and format | Example | When absent |
|---|---|---|---|---|
| Command results | Available actions whose title or category contains all typed words | Ordered list of title, category and shortcut | New bill · Billing · Ctrl+N | Empty when no matches |
| Selected command | First match initially, or user’s current selection | Action choice | Backup now | Absent without matches or permission |

#### Things the user can do

| Action | Key or pointer | Result | Confirmation and stored effect |
|---|---|---|---|
| Find an action | Ctrl+K outside Billing or choose Search | Prompts for search | No change to records |
| Run action | Up/Down then Enter, or choose with pointer | Opens or runs selected action | Any side effect follows the selected action |
| Dismiss | Esc | Returns to current work | No change to records |

#### Things the user can enter

| Field | Type and required | Default | Limits and validation | Enter |
|---|---|---|---|---|
| Type a screen or an action… | Optional text | Blank | Terms ignore case. All terms must match. | Run selected match |

#### States

- Starts with available commands and first selected. A query with no matches leaves no selected action. Offline access depends on selected action.

#### Keyboard

Ctrl+K; Up or Down cycles results; Enter runs selected action; Esc closes. See [Keyboard and scanner](#keyboard-and-scanner).

#### Rules touched

See [Business rules](#business-rules) for the limits, default values and examples behind this behavior.

#### Edge cases

- An empty query lists all eligible commands.
- Searches ignore case.
- Repeating Home can produce duplicate results.
- Billing uses Ctrl+K for Add customer.
- No action runs when Enter is pressed with no match.

#### Open questions

None identified in the source review.

### Keyboard shortcuts

| Detail | Description |
|---|---|
| Type | dialog |
| Purpose | Look up common keyboard commands. |
| Used by | Owner and Cashier |
| How to reach it | Press F1, choose it under the user name, or find it through Search. |
| Where the user goes next | See actions below. |
| Frequency and priority | Occasional, important for onboarding. |

#### Information shown

- Command groups contain shortcut and action description, including billing, payment and general navigation.

#### Things the user can do

- Read the reference and choose “Close” to return to current work.

#### Things the user can enter

- None.

#### States

- Runs offline. Help content is shared across both roles.

#### Keyboard

F1 toggles; Esc closes; Tab reaches Close. See [Keyboard and scanner](#keyboard-and-scanner).

#### Rules touched

See [Business rules](#business-rules) for the limits, default values and examples behind this behavior.

#### Edge cases

- Owner-only keys can still be listed for Cashier.
- F1 can close existing help.
- Billing key overlaps are described in help.
- Local editor shortcuts go beyond the listed reference.
- Some help wording describes general rather than uniform Enter behavior.

#### Open questions

None identified in the source review.

### Notifications

| Detail | Description |
|---|---|
| Type | notification |
| Purpose | Find shop conditions requiring action. |
| Used by | Owner and Cashier; some notices are owner-only |
| How to reach it | Choose Notifications or run it from Search. |
| Where the user goes next | See actions below. |
| Frequency and priority | Daily and as issues arise, important. |

#### Information shown

| Item | Meaning and source | Type and format | Example | When absent |
|---|---|---|---|---|
| Attention count | Warning or danger notices currently available | Whole number | 2 | Absent at zero |
| Notice contents | Notice title and linked details from stock, held bill age, verified backup age or today’s activity | List | No backup for more than 2 days | Empty when no current notices |
| Clear state | No notices found | Text | All clear | Only when list is empty |

#### Things the user can do

| Action | Key or pointer | Result | Confirmation and stored effect |
|---|---|---|---|
| Open Notifications | Choose Notifications or find through Search | Refreshes current notices | No settings written |
| Follow notice | Tab and Enter or pointer | Opens Products, Billing, Settings or Reports | Owner required for backup destination |
| Close | Choose Close | Returns to prior work | Esc conflict described below |

#### Things the user can enter

- None.

#### States

- “All clear” and “Nothing needs attention: stock and backups are fine.” when there are no notices. Failed refresh is recorded internally.

#### Keyboard

Search via Ctrl+K outside Billing; “Close” is available with Tab/Enter. Esc advertised; see open question. See [Keyboard and scanner](#keyboard-and-scanner).

#### Rules touched

See [Business rules](#business-rules) for the limits, default values and examples behind this behavior.

#### Edge cases

- Held notice can exist with warning count zero.
- Low/zero stock are grouped separately.
- Descriptions list up to three distinct names plus remaining count.
- Missing backups matter for owner only.
- No expiry notice here, although Home and Reports show expiry.

#### Open questions

CONFLICT C01. Notifications advertises Esc, but the signed-in Esc handler checks Search, Help and the account menu and does not check Notifications alone.

### Signed-in account

| Detail | Description |
|---|---|
| Type | popup menu |
| Purpose | Find staff identity, PIN management and shift controls. |
| Used by | Owner and Cashier |
| How to reach it | Choose the signed-in user identity. |
| Where the user goes next | See actions below. |
| Frequency and priority | Daily, important. |

#### Information shown

- Full name and @username.

#### Things the user can do

- Choose Change my PIN, Keyboard shortcuts, Lock screen or Log out. Log out attempts to save current draft and returns to Sign in.

#### Things the user can enter

- None.

#### States

- Available while signed in, including offline.

#### Keyboard

F1 help; Ctrl+L lock outside Billing; Ctrl+Shift+L log out outside Billing; Esc dismisses the open menu. See [Keyboard and scanner](#keyboard-and-scanner).

#### Rules touched

See [Business rules](#business-rules) for the limits, default values and examples behind this behavior.

#### Edge cases

- Lock retains current session.
- Logout destroys signed-in session state after draft save attempt.
- Billing overrides the two lock-related shortcuts.
- PIN change is personal.
- Help is available without owner permission.

#### Open questions

None identified in the source review.

### Billing

- **Type** screen
- **Purpose** Make, hold, correct, or complete a sale.
- **Used by** Owner or cashier
- **How to reach it** Choose Billing or New sale. Recalled bills, replacement bills and new sales also return here.
- **Where the user goes next** Resolve a barcode or open search results. Add one unit unless a quantity was supplied.
- **How often used** Every sale (estimated).
- **Priority** Critical.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Amount due | Money after item and bill discounts | Rs 950.00 | Current sale totals |
| Current bill | Distinct item count and total quantity | 2 items · 3 units | Current entries |
| # / Item / Price / Qty / Total | Each item’s sequence, name, unit price, count and amount | 1 / Puppy food / Rs 500.00 / 2 / Rs 1,000.00 | Price and product from the sale, barcode and changes when present |
| Subtotal / Item discounts / Bill discount | Pre-discount gross and reductions | Rs 1,000.00 / Rs 20.00 / Rs 30.00 | Only nonzero discount categories appear |
| Held | Count of held bills | 2 | Held bills across users |
| Edit or return progress | Original bill number and whether editing or returning | Editing bill 1001. The customer already paid Rs 500.00. | Appears when an old bill is opened for replacement |
| Bill saved | Number, sale total and change | Bill #1001 saved | Appears after successful payment while the current sale is empty |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Scan or search | Pointer or keyboard | F2 / Enter | Resolve a barcode or open search results. Add one unit unless a quantity was supplied. | The current draft is saved shortly after the change. |
| Pay | Pointer or keyboard | F12 | Open Take payment. Save when fully paid, then return here and print if configured. | Requires items. Payment, stock and sale are saved together. |
| Qty / adjust quantity | Pointer or keyboard | F3 / + / − | Prompt for a whole quantity or add or subtract one. | Quantity is checked against available stock and discount. |
| Price | Pointer or keyboard | F4 | Change the unit price for the current sale. Direct price entry accepts on Enter or when focus leaves. | Owner only. Restoring the previous input with Esc avoids a change. |
| Discount | Pointer or keyboard | F5 / F6 | Set or remove an item discount or a bill discount. | Change is recorded. |
| Remove | Pointer or keyboard | Delete | Remove the selected item, with confirmation if configured. | Recalculates totals. |
| Hold / Held / New | Pointer or keyboard | F8 / F9 / Ctrl+H / Ctrl+N | Save for later, recall a held bill or start a new sale. | An existing sale must be resolved before recall. |
| Past bills / Reprint / Open last bill | Pointer or keyboard | F7 / F10 / Ctrl+L | Search history, print the latest own bill, or inspect it. | No sale change for viewing or reprinting. |
| Edit last bill | Pointer or keyboard | Ctrl+E | Open latest own bill in Past bills edit mode. | Owner only for this shortcut. |
| Add customer / Check product price | Pointer or keyboard | Ctrl+K / Ctrl+P | Enter optional customer details or look up prices without adding. | Customer details are written into the sale note on payment. |
| Open cash drawer / Lock screen / Clear bill | Pointer or keyboard | Ctrl+D / Ctrl+Shift+L / Ctrl+Delete | Request the drawer, lock or switch cashier, or confirm clearing. | Drawer requires owner. Manual drawer and clear actions are recorded. |
| Pick batch | Keyboard | Ctrl+B | Choose a batch price for the selected item. | Stores a price group for allocation. |
| All keys / Ask AI | Pointer or keyboard | F1 / Ctrl+J | Open keyboard help or the assistant. | AI depends on connection and configuration. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Barcode or product name | Optional text until committed | Blank. Enter a barcode or product terms. | Enter submits. F2 selects current search. |
| Quantity prefix | Optional positive whole number | 3*kitten adds 3 units. 3* changes the selected item to 3. | Enter with quantity only requires a selection. |

#### States

Empty state says “Scan a barcode or type a product name”. Loading product results runs locally. An unmatched value says “Nothing found for ‘{value}’. Check the name or scan again.” A changed discount or stock count may produce a warning. After save, “Scan the next item to start a new bill” and “Print again” are available. First use for the session can offer draft recovery. Payment and local printing work offline. Bills exceeding 300 entries are rejected at checkout.

#### Keyboard

Focus starts at scan input and usually returns there after actions. ↑ and ↓ choose a search suggestion if suggestions are open, otherwise select a bill item. With an empty scan input, + and − adjust quantity and Delete removes. Esc clears search or closes suggestions. Tab follows the available actions. Barcode scans use ordinary typed input and Enter. There is no verified timing discriminator.

#### Rules touched

See [business rules](#business-rules). Two units at Rs 500.00 minus Rs 20.00 item reduction and Rs 30.00 bill reduction produce Rs 950.00 due. Checkout rechecks sellable stock even when earlier entries passed.

#### Edge cases

- Repeated scans merge into an eligible entry for the same product and price group. An entry with a price override or discount is excluded from that merge.
- A batch expiring today is sellable. An already expired batch is excluded.
- Depending on settings, a stock shortage warns and continues or rejects the action.
- Removing an item that makes a fixed bill discount too large can remove the discount and show a warning.
- Printer failure after checkout keeps the sale and offers F10 to retry.
- The explicit hold action does not clear customer and note values from the active session, so a following bill can inherit them.

#### Open questions

UNKNOWN: Physical scanner handling, focus behavior with real devices, and the displayed state after an abrupt stop inside the draft-save delay were not exercised.

### Product suggestions

- **Type** popup list
- **Purpose** Find and add an active product without needing its full barcode.
- **Used by** Owner or cashier
- **How to reach it** Type in Billing and wait for matches, or press Enter on terms with multiple matches.
- **Where the user goes next** Add the chosen product and return to Billing.
- **How often used** Every sale (estimated).
- **Priority** Important.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Results | Product name, category, generic name, barcode, sellable quantity and price | Puppy Milk Replacer · Rs 900.00 | Generic name and barcode omitted when absent. Ranked, up to 30. |
| Result count | Number of matches shown | 3 found | Only while suggestions are open. |
| Availability | Current sellable quantity | Out of stock | Can show quantity in stock or scarcity. |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Add to bill | Pointer or keyboard | Enter | Add the chosen product and return to Billing. | Stock and price group checks apply. |
| Choose | Pointer or keyboard | ↑ / ↓ | Move through results. | No change is saved. |
| Close | Keyboard | Esc | Clear the query and return to Billing. | No change is saved. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Search | Text | Product name or barcode; optional quantity prefix. | An unmatched submission shows a search error. |

#### States

Search waits 140 ms after typing and stops outdated requests. Suggestions disappear for a new query or when leaving Billing. No matches are confirmed on submission. Available offline.

#### Keyboard

Scan input keeps focus. Arrow navigation begins with the first result selected. Enter submits; Esc clears.

#### Rules touched

See [business rules](#business-rules). An exact barcode is favored by catalog ranking. Enter uses the current selected suggestion if a suggestion is already open.

#### Edge cases

- Blank input closes suggestions.
- Multiple matches await selection.
- One match can be added directly by Enter.
- No matches give a clear search error.
- An item removed or switched off after selection fails validation.

#### Open questions

No unresolved behavior identified by source review.

### Billing actions menu

- **Type** popup menu
- **Purpose** Reach sale-history, customer, product-price, drawer, lock and clear actions.
- **Used by** Owner or cashier
- **How to reach it** Use the contextual menu for Billing outside a selected item, or invoke it while the scan input has focus.
- **Where the user goes next** Open Past bills.
- **How often used** Occasional (estimated).
- **Priority** Important.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Available actions | Eight Billing operations | Past bills; Edit last bill; Reprint last bill; Add customer; Check product price; Open cash drawer; Lock screen; Clear bill | Actions with role requirements indicate “Owner permission needed”. |

#### Things the user can do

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

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| None | — | — | — |

#### States

Available during Billing whether or not the bill has items. Restricted actions are disabled here. Available offline.

#### Keyboard

Use menu navigation, Enter and Esc. Open with Menu or Shift+F10.

#### Rules touched

See [business rules](#business-rules).

#### Edge cases

- An owner can request the drawer.
- A cashier sees the permission reason for the drawer.
- An empty bill gives “The bill is already empty.”
- A cashier with no own sale cannot reprint last.
- Price lookup does not add the product.

#### Open questions

No unresolved behavior identified by source review.

### Bill item actions menu

- **Type** popup menu
- **Purpose** Change or remove one selected sale item.
- **Used by** Owner or cashier
- **How to reach it** Use the contextual menu on a bill item, or invoke it with an item selected and focus outside the scan input.
- **Where the user goes next** Open Quantity.
- **How often used** Occasional (estimated).
- **Priority** Important.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Selected item actions | Actions for a single item | Change quantity, Change price, Item discount, Remove item | Change price has an owner permission reason where required. |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Change quantity | Pointer or keyboard | F3 | Open Quantity. | Signed-in user. |
| Change price | Pointer or keyboard | F4 | Open Price. | Owner. |
| Item discount | Pointer or keyboard | F5 | Open item discount. | Signed-in user. |
| Remove item | Pointer or keyboard | Delete | Remove or ask for confirmation, then return to Billing. | Setting determines confirmation. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| None | — | — | — |

#### States

Menu applies only when an item is selected. Owner-only pricing is disabled for cashiers. Available offline.

#### Keyboard

Menu keys navigate options. The operation shortcuts also work in Billing in their documented context.

#### Rules touched

See [business rules](#business-rules).

#### Edge cases

- No selected item opens the Billing actions menu.
- Pointer invocation identifies the item under it.
- Quantity may be constrained by stock.
- Removal may invalidate a bill discount.
- Cancelling a confirmation keeps the item.

#### Open questions

No unresolved behavior identified by source review.

### Take payment

- **Type** dialog
- **Purpose** Record cash or electronic payments and finish the current sale.
- **Used by** Owner or cashier
- **How to reach it** Choose Pay on a nonempty bill.
- **Where the user goes next** Confirm a fully paid amount or accept a part payment. Returns to Billing after full payment.
- **How often used** Every sale (estimated).
- **Priority** Critical.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Total to pay | Current amount due and item or unit counts | Rs 950.00, 2 items, 3 units | Current sale |
| Subtotal / Item discounts / Bill discount | Breakdown of charges and reductions | None for zero discount | Current sale totals |
| Paid by | Payment method | Cash / Card / Bank transfer | Defaults to cash |
| Payment entries | Committed method, amount, optional reference and removal action | Card (1234), Rs 450.00 | Visible after part payment |
| Still to pay / Change | Outstanding amount or change due | Rs 500.00 / Rs 50.00 | Updated from current entries and typed amount |
| Cash choices | Exact amount and next useful denominations | Rs 950.00, Rs 1,000.00 | Enabled for cash with outstanding total. |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Pay and print | Pointer or keyboard | Enter | Confirm a fully paid amount or accept a part payment. Returns to Billing after full payment. | Sale saves before any printing. Auto-print must be enabled. |
| Pay remainder as cash | Keyboard | F12 | Finish by recording exact cash for the outstanding balance. | Calculates remainder from already committed amounts. |
| Choose Cash, Card or Bank transfer | Pointer or keyboard | C / K / B | Choose a method. Card and bank fill in the outstanding value. | No connection to a bank or payment terminal is called. |
| Apply, choose or remove bill discount | Pointer or keyboard | Enter in Discount field | Recalculate the outstanding amount; successful application deletes accumulated payment entries. | Values are reflected in the underlying current bill immediately. |
| Back to bill | Pointer or keyboard | Esc | Return to Billing before sale commit. | Payment entries are discarded. Applied bill discount remains. |
| Remove part payment | Pointer | — | Remove the selected payment entry and update remaining amount. | No sale is saved yet. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Payment amount | Rs with up to two decimals | Cash initially blank; noncash starts at remainder. | “Type an amount like 5000 or 5000.50.” |
| Reference or last 4 digits (optional) | Optional text | Blank, used for card or bank. | Stored as a reference if payment is accepted. |
| Bill discount | Rs or percent | Starts with current discount. 5%, 10%, 15% and 20% are offered. Blank clears. | Enter applies; changed text also applies on loss of focus. |

#### States

If cash is short, the system tells the user what remains. Empty first payment can settle the exact amount. Empty after a part payment gives “Still to pay {amount}. Type the amount received, or press F12 to take the rest in cash.” Cash overpayment gives change. Card and bank cannot exceed the bill. Offline payment recording is supported.

#### Keyboard

Focus starts at the amount. C, K, B select methods unless focus is in reference or discount. Enter confirms payment except when applying a discount. Esc goes back. A scanner can type into the focused input.

#### Rules touched

See [business rules](#business-rules). Rs 450.00 by card on a Rs 950.00 sale leaves Rs 500.00; Rs 550.00 cash then returns Rs 50.00 change.

#### Edge cases

- A zero total can finish without a positive payment entry.
- Deleting a part payment can restore a balance.
- Applying discount after part payment resets the entries.
- First empty amount accepts exact payment; later empty amount with balance is blocked.
- F12 after partial payments takes the exact remainder in cash.
- A printer error does not roll back a completed sale.

#### Open questions

CONFLICT: “Pay and print” is the exact action label. Actual printing depends on Auto-print and a configured printer.

### Past bills

- **Type** dialog
- **Purpose** Find an old bill, inspect the saved details, print it again or request correction or return.
- **Used by** Owner or cashier
- **How to reach it** Choose Past bills in Billing. Ctrl+E as owner starts edit mode with latest own bill selected if there is one.
- **Where the user goes next** Print the selected bill and return to Billing.
- **How often used** Daily (estimated).
- **Priority** Important.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Matches | Bill number, date and time, cashier, payment methods, total and whether voided | Bill #1001 · Cash · Rs 950.00 | Newest first, up to 200. |
| Bill detail | Number, date/time, cashier, status, note and void reason | Paid or Voided | Shown on selection. Missing cashier may be blank. |
| Items and totals | Saved name, quantity, unit price, original price if overridden, discount, item amount, subtotal, total, payments and change | 2 × Rs 500.00 | Original sale facts; optional amounts shown when present. |
| Dates | Today, Yesterday, Last 7 days, Last 30 days | Today | Relative to shop date. |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Reprint | Pointer or keyboard | Enter | Print the selected bill and return to Billing. | Voided bills can also be printed. |
| Edit bill | Pointer or keyboard | F2 | Request an edit for a paid bill. Enter also does this in edit mode. | Owner or owner PIN. |
| Return items | Pointer or keyboard | F4 | Request reopening the sale for a return. | Owner or owner PIN. |
| Search and inspect | Pointer or keyboard | ↑ / ↓ | Filter and inspect a sale. | Read-only. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Search | Optional text | Blank; can enter number with optional #. | Only exact numeric bill number changes the search query. |
| Date range | Choice | Today | Owner and cashier can select; no dedicated keyboard binding found. |

#### States

No results gives “No bills match "{query}".” or “No bills for these days.” Errors use general error handling. A voided bill cannot be edited or returned here. Available offline.

#### Keyboard

Search initially gets focus. ↑ and ↓ choose a match. F2 edits, F4 requests a return, Enter selects the default action, Esc closes.

#### Rules touched

See [business rules](#business-rules). A lookup for #1001 can find that number outside the chosen date range. A text-only term does not apply an item or customer filter.

#### Edge cases

- A voided sale remains inspectable and printable.
- A missing cashier does not remove the bill.
- Existing current bill blocks editing or return after selection.
- An owner PIN is requested when a cashier confirms change or return.
- An initial older bill can show its details even if Today’s matches exclude it.
- Past-bill printing can report “sent to the printer” even when a failure warning was already shown.

#### Open questions

CONFLICT: The dialog promises a search by bill number, customer or item. Only exact bill number search is implemented. The owner approval tooltip accompanies actions that can open the approval step for cashiers.

### Restore the unfinished bill?

- **Type** dialog
- **Purpose** Recover a draft after the app closes or power goes off.
- **Used by** Owner or cashier
- **How to reach it** Open Billing for the first time in a signed-in session with a saved nonempty draft and no current items.
- **Where the user goes next** Load the saved draft into Billing.
- **How often used** Occasional (estimated).
- **Priority** Important.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Draft summary | Unit count and total | A bill with 2 item(s), Rs 950.00, was not finished (the app closed or the power went off). | Most recent saved draft for this user |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Restore bill | Pointer or keyboard | Enter | Load the saved draft into Billing. | The saved items and discounts return. |
| Start new | Pointer or keyboard | — | Decline restoration and clear the saved draft. | Removes the saved draft for this user. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| None | — | — | — |

#### States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. The question is omitted when no saved draft exists. Esc declines the recovery and therefore also clears the saved draft.

#### Keyboard

Enter restores. Esc declines and clears the saved draft. The dialog accepts no scanner input.

#### Rules touched

See [business rules](#business-rules).

#### Edge cases

- Another user’s draft is not offered.
- An empty saved draft is ignored.
- An in-progress bill prevents the offer.
- Recent edits inside the save interval may be missing.
- Customer and note metadata are outside the saved cart.

#### Open questions

UNKNOWN: Whether a particular crash falls before or after the queued write depends on timing.

### Which price? — {product}

- **Type** dialog
- **Purpose** Select a selling price for an item stocked at more than one price.
- **Used by** Owner or cashier
- **How to reach it** Add a product configured to ask for the price during Billing and with multiple sellable price groups.
- **Where the user goes next** Add the requested quantity using the selected price and return to Billing.
- **How often used** Occasional (estimated).
- **Priority** Important.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Price choices | Selling price and available units for each group | Rs 500.00 · 4 in stock | First group follows the batch sell order. |
| Explanation | Reason to ask | This item is in stock at more than one price. The first one is the older stock. | Multiple sellable price groups |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Add at this price | Pointer or keyboard | Enter | Add the requested quantity using the selected price and return to Billing. | Selected price group constrains checkout allocation. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Price | Required choice | First group selected initially. | Select a group or cancel. |

#### States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. If only one price is available, there is no question. Stock validation continues after selection.

#### Keyboard

First choice selected. ↑ and ↓ change it. Enter confirms; Esc cancels.

#### Rules touched

See [business rules](#business-rules).

#### Edge cases

- Cancel leaves the product unadded.
- The selected group can be too low in stock for the requested quantity.
- Expired batches are excluded when building choices.
- Batches with the same price use a shared group.
- The automatic price mode can divide one request across different prices.

#### Open questions

No unresolved behavior identified by source review.

### Quantity — {product}

- **Type** dialog
- **Purpose** Change the number of units for a selected item.
- **Used by** Owner or cashier
- **How to reach it** Choose Qty or Change quantity or double-click a selected Billing item.
- **Where the user goes next** Return to Billing and update the quantity if valid.
- **How often used** Occasional (estimated).
- **Priority** Important.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Item and current quantity | Name and quantity | Quantity — Puppy food · 2 | Selected current item |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Set quantity | Pointer or keyboard | Enter | Return to Billing and update the quantity if valid. | Stock and discount checks still apply. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Quantity | Required whole number | Current quantity; 1 through 100,000. | “Type a whole number, 1 or more.” Too high is rejected after the dialog. |

#### States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. The dialog requires a selected item. Successful change recalculates totals. An unavailable amount reports stock status.

#### Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

#### Rules touched

See [business rules](#business-rules).

#### Edge cases

- Zero is rejected.
- Fractional quantity is rejected.
- Above 100,000 is rejected.
- Quantity above stock warns or blocks depending on settings.
- Reducing quantity below a fixed item discount requires changing that discount first.

#### Open questions

No unresolved behavior identified by source review.

### Price — {product}

- **Type** dialog
- **Purpose** Override the selected item price on the current bill.
- **Used by** Owner
- **How to reach it** Choose Price or Change price in Billing with a selection.
- **Where the user goes next** Apply to the current item and return to Billing.
- **How often used** Occasional (estimated).
- **Priority** Important.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Shelf price | Original sale item price | Shelf price Rs 500.00. This changes the price on this bill only; it is saved with your name. | Selected item’s price at addition |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Change price | Pointer or keyboard | Enter | Apply to the current item and return to Billing. | Owner only. A difference is recorded. Catalog price is unchanged. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Price for this bill (Rs) | Required money | Current selling price; up to Rs 100,000,000.00 and two decimals. | “Type a price like 450 or 450.50.” Invalid discount instructs “Remove the discount first.” |

#### States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. A cashier invoking the shortcut sees “Changing prices needs owner permission.” A changed item price may show a confirmation message.

#### Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

#### Rules touched

See [business rules](#business-rules).

#### Edge cases

- Zero is accepted.
- Negative and excessive values are rejected.
- More than two meaningful decimal places is rejected.
- A discount above the new total prevents the change.
- Returning to the shelf price clears the changed state and, where applicable, is logged.

#### Open questions

No unresolved behavior identified by source review.

### Discount — {product}

- **Type** dialog
- **Purpose** Set, preview or remove a discount.
- **Used by** Owner or cashier
- **How to reach it** Choose Discount for a selected item.
- **Where the user goes next** Recalculate the current sale and return to Billing.
- **How often used** Occasional (estimated).
- **Priority** Important.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Gross for selected item | Quantity multiplied by price | 2 × Rs 500.00 = Rs 1,000.00 | Selected sale item |
| Discount type | Available ways to discount | Rs off each; Rs off the line; % off | Current or first option |
| Preview | Calculated discount and resulting amount | No discount. | Updates as the input changes. |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Apply | Pointer or keyboard | Enter | Recalculate the current sale and return to Billing. | Discount change is recorded. |
| Remove discount | Pointer | — | Clear the discount and return to Billing. | Available when a discount exists. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Discount | Optional money or percentage | Existing amount or empty. Blank and zero remove. Rs off each; Rs off the line; % off. | A valid amount has at most two decimal places and cannot exceed the applicable total. |

#### States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. The preview shows the error until the value is valid. Rs 10.00 off each of 2 units is Rs 20.00 off.

#### Keyboard

Focus begins in Discount. Tab selects the next discount type, Shift+Tab goes back, and typing % selects percent. Enter applies; Esc cancels.

#### Rules touched

See [business rules](#business-rules).

#### Edge cases

- Empty or zero removes the discount.
- A negative value is invalid.
- More than 100% is invalid.
- A fixed amount that exceeds the applicable total is invalid.
- A 100% discount is valid and can reduce the applicable amount to zero.

#### Open questions

No unresolved behavior identified by source review.

### Bill discount

- **Type** dialog
- **Purpose** Set, preview or remove a discount.
- **Used by** Owner or cashier
- **How to reach it** Choose Discount for the current nonempty bill.
- **Where the user goes next** Recalculate the current sale and return to Billing.
- **How often used** Occasional (estimated).
- **Priority** Important.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Bill after item discounts | Base for bill discount | The bill after item discounts is Rs 980.00. | Current sale totals |
| Discount type | Available ways to discount | Rs off the bill; % off | Current or first option |
| Preview | Calculated discount and resulting amount | No discount. | Updates as the input changes. |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Apply | Pointer or keyboard | Enter | Recalculate the current sale and return to Billing. | Discount change is recorded. |
| Remove discount | Pointer | — | Clear the discount and return to Billing. | Available when a discount exists. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Discount | Optional money or percentage | Existing amount or empty. Blank and zero remove. Rs off the bill; % off. | A valid amount has at most two decimal places and cannot exceed the applicable total. |

#### States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. The preview shows the error until the value is valid. 5% of Rs 980.00 is Rs 49.00.

#### Keyboard

Focus begins in Discount. Tab selects the next discount type, Shift+Tab goes back, and typing % selects percent. Enter applies; Esc cancels.

#### Rules touched

See [business rules](#business-rules).

#### Edge cases

- Empty or zero removes the discount.
- A negative value is invalid.
- More than 100% is invalid.
- A fixed amount that exceeds the applicable total is invalid.
- A 100% discount is valid and can reduce the applicable amount to zero.

#### Open questions

No unresolved behavior identified by source review.

### Remove this item?

- **Type** dialog
- **Purpose** Confirm removal of one selected sale item.
- **Used by** Owner or cashier
- **How to reach it** Choose Remove with an item selected and Confirm remove enabled.
- **Where the user goes next** Remove the item and return to Billing.
- **How often used** Occasional (estimated).
- **Priority** Important.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Item | Quantity and name | 2 × Puppy food | Selected sale item |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Remove | Pointer or keyboard | Enter | Remove the item and return to Billing. | Updates totals and the unfinished cart. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| None | — | — | — |

#### States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. The question is skipped when confirmation is disabled.

#### Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

#### Rules touched

See [business rules](#business-rules).

#### Edge cases

- With no selection nothing is removed.
- Cancel keeps the item.
- Removing the only item empties the bill.
- Next selection is the nearest remaining item.
- An excessive bill discount can be cleared after removal.

#### Open questions

No unresolved behavior identified by source review.

### Start a new bill?

- **Type** dialog
- **Purpose** Decide whether to hold the current items before starting a new bill.
- **Used by** Owner or cashier
- **How to reach it** Choose New in Billing or invoke New sale when there are items.
- **Where the user goes next** Start a new bill after holding or discarding the current bill according to the choice.
- **How often used** Occasional (estimated).
- **Priority** Important.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Bill message | Prompt for current items | The current bill has items on it. | Current sale |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Continue | Pointer or keyboard | Enter | Start a new bill after holding or discarding the current bill according to the choice. | Holding creates a held bill; discarding is recorded. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Hold the current bill first (so you can recall it later) | Yes or no | Yes | Enter continues with the chosen setting. |

#### States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. If there are no items, New opens a clean bill immediately. Held success says “Previous bill put on hold.”

#### Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

#### Rules touched

See [business rules](#business-rules).

#### Edge cases

- Cancel keeps the sale and customer details.
- If checked, customer name is used as the held label when present.
- Hold does not store the customer phone.
- An unchecked choice discards current entries and logs the clear.
- The new bill clears associated customer and note values.

#### Open questions

No unresolved behavior identified by source review.

### Clear the current bill?

- **Type** dialog
- **Purpose** Confirm discarding all current bill entries.
- **Used by** Owner or cashier
- **How to reach it** Choose Clear bill in Billing with items.
- **Where the user goes next** Return to Billing with the sale cleared.
- **How often used** Occasional (estimated).
- **Priority** Important.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Item count | Number of entries to remove | All 2 item(s) will be removed from this bill. | Uses entry count rather than total unit count. |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Clear bill | Pointer or keyboard | Enter | Return to Billing with the sale cleared. | Records a clear action and removes current customer and note data. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| None | — | — | — |

#### States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. An empty sale instead says “The bill is already empty.”

#### Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

#### Rules touched

See [business rules](#business-rules).

#### Edge cases

- An empty bill skips the question.
- Cancel preserves the sale.
- A held bill elsewhere remains separate.
- This action clears replacement context if editing old items.
- A previous paid bill remains in history.

#### Open questions

No unresolved behavior identified by source review.

### Hold this bill

- **Type** dialog
- **Purpose** Save the current bill temporarily for recall.
- **Used by** Owner or cashier
- **How to reach it** Choose Hold with a current nonempty bill.
- **Where the user goes next** Save a held bill, clear cart and return to Billing.
- **How often used** Occasional (estimated).
- **Priority** Important.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Recall guidance | How to retrieve held work | The customer can come back; press F9 to bring the bill back. | Available while accepting a label. |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Hold bill | Pointer or keyboard | Enter | Save a held bill, clear cart and return to Billing. | Stores the cart and optional label; increases held count. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Name or note (optional) | Optional text | Blank; leading and trailing spaces are removed. | Enter accepts the label. |

#### States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Success says “Bill held. Press F9 to bring it back.” Empty current sale says “There is nothing to hold.”

#### Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

#### Rules touched

See [business rules](#business-rules).

#### Edge cases

- An unlabeled held bill is displayed as Bill.
- Spaces alone produce no label.
- The original draft is cleared after successful hold.
- Holding does not reduce stock.
- Customer name, phone and note are not part of the stored cart; explicit Hold can leave them attached to the next in-memory sale.

#### Open questions

No unresolved behavior identified by source review.

### Held bills

- **Type** dialog
- **Purpose** Restore a bill saved temporarily by a cashier.
- **Used by** Owner or cashier
- **How to reach it** Choose Held in Billing, or open the held-bill notification.
- **Where the user goes next** Load into Billing and remove from the held list.
- **How often used** Occasional (estimated).
- **Priority** Important.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Held bills | Label, total, unit count, time and cashier | Counter pickup · Rs 950.00, 3 item(s) · held 14:35 by Kavi | From oldest held entry to newest |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Recall bill | Pointer or keyboard | Enter | Load into Billing and remove from the held list. | The held count updates. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Held bill | Required choice | First entry selected. | Choose by arrow keys or pointer. |

#### States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. “There are no held bills.” appears instead when empty. A nonempty cart must be cleared, paid or held first.

#### Keyboard

First held bill is selected. ↑ and ↓ select another. Enter recalls and Esc cancels.

#### Rules touched

See [business rules](#business-rules).

#### Edge cases

- The creator of a held bill can be missing and name appears empty.
- An unlabeled bill is shown as Bill.
- A bill recalled meanwhile gives “That held bill is gone (someone recalled it).”
- Unreadable data can give “That held bill could not be read.”
- Payment still checks current stock after recall.

#### Open questions

No unresolved behavior identified by source review.

### Last bill #{number}

- **Type** dialog
- **Purpose** Inspect the latest saved bill of the signed-in user and reprint it.
- **Used by** Owner or cashier
- **How to reach it** Invoke Open last bill from Billing.
- **Where the user goes next** Return to Billing and send a reprint.
- **How often used** Occasional (estimated).
- **Priority** Important.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Bill identity | Number, date and time, cashier and status | Last bill #1001 · 02/12/2026 14:35 · Cashier: Kavi | Latest saved sale of the current user |
| Items | Quantity, name and saved total | 2 × Puppy food — Rs 950.00 | Historical sale items |
| Total / Paid / Change | Saved monetary values | Total: Rs 950.00 · Paid: Rs 950.00 · Change: Rs 50.00 | Original sale data |
| Note | Optional saved free text | Note: Customer: Nila | Shown when present. |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Reprint (COPY) | Pointer or keyboard | Enter | Return to Billing and send a reprint. | No change to original sale. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| None | — | — | — |

#### States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. If none, “There is no saved bill yet.” If data disappeared, “That bill could not be found.” Voided bills are labeled “VOIDED”.

#### Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

#### Rules touched

See [business rules](#business-rules).

#### Edge cases

- A signed-in user with no sales gets no dialog.
- A voided latest sale can be inspected and reprinted.
- There is no note if it was blank.
- The cashier record can be absent.
- Printer failure preserves the original sale.

#### Open questions

No unresolved behavior identified by source review.

### Add customer

- **Type** dialog
- **Purpose** Associate optional customer details with the current bill.
- **Used by** Owner or cashier
- **How to reach it** Choose Add customer in Billing.
- **Where the user goes next** Return to Billing and show customer set or cleared.
- **How often used** Occasional (estimated).
- **Priority** Important.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Guidance | Purpose of inputs | Optional customer name or phone for this bill. | Billing workflow |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Save | Pointer or keyboard | Enter | Return to Billing and show customer set or cleared. | At checkout the details are written into the sale note. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Customer name | Optional text | Current name or blank. | No required format. |
| Phone number | Optional text | Current phone or blank. | No phone format check. |

#### States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. “Customer set: {name or phone}” follows a save with details. “Customer cleared.” follows clearing both fields.

#### Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

#### Rules touched

See [business rules](#business-rules).

#### Edge cases

- A name alone is accepted.
- A phone alone is accepted.
- Spaces are stripped and blank values clear.
- The information does not create or match a customer record.
- The data is not in draft recovery or in the held cart.

#### Open questions

No unresolved behavior identified by source review.

### Check product price

- **Type** dialog
- **Purpose** Look up a price and stock without adding the item to the bill.
- **Used by** Owner or cashier
- **How to reach it** Choose Check product price in Billing.
- **Where the user goes next** Open Price lookup if there is a match.
- **How often used** Occasional (estimated).
- **Priority** Important.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Guidance | Reason for lookup | Checks price and stock without adding the item to the bill. | Billing workflow |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Look up | Pointer or keyboard | Enter | Open Price lookup if there is a match. | Current bill is unchanged. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Barcode or product name | Optional text | Blank | No lookup is run for blank values. |

#### States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Unknown input says “No product found for "{query}".”

#### Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

#### Rules touched

See [business rules](#business-rules).

#### Edge cases

- Whitespace is ignored.
- A blank query returns to Billing.
- One product can still open the results dialog.
- Up to five ranked matches are passed to results.
- A scanner can submit a barcode while the lookup input has focus.

#### Open questions

No unresolved behavior identified by source review.

### Price lookup

- **Type** dialog
- **Purpose** Read a product’s current selling price and available unit count.
- **Used by** Owner or cashier
- **How to reach it** Submit Check product price and obtain one or more matches.
- **Where the user goes next** Return to Billing.
- **How often used** Occasional (estimated).
- **Priority** Important.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Matches | Name, price and sellable quantity | Matches for "Puppy" · Puppy food — Rs 500.00 (4 in stock) | Up to five search matches |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| OK / Close | Pointer or keyboard | Enter | Return to Billing. | No product is added. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| None | — | — | — |

#### States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Only shown when matches exist. Available offline.

#### Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

#### Rules touched

See [business rules](#business-rules).

#### Edge cases

- Multiple matches are listed.
- A zero sellable quantity can appear.
- Only the selling price is shown for a product with multiple prices.
- Cancelling returns without changing the bill.
- A matched product excluded during a later sale may still have appeared here earlier.

#### Open questions

No unresolved behavior identified by source review.

### Pick batch — {product}

- **Type** dialog
- **Purpose** Choose the batch price group for a selected item.
- **Used by** Owner or cashier
- **How to reach it** Select a Billing item and invoke Pick batch.
- **Where the user goes next** Apply the chosen selling price and return to Billing.
- **How often used** Occasional (estimated).
- **Priority** Important.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Choices | Selling price, on-hand units and expiry | Rs 500.00 · 4 left; Expires 02/12/2026 | Sellable batches sorted by expiry; undated after dated. |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Use batch | Pointer or keyboard | Enter | Apply the chosen selling price and return to Billing. | Uses a price group so several equally priced batches may fill the request. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Batch | Required choice | First sellable batch selected. | Expired batches and zero quantity are excluded. |

#### States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. No batches gives “No batches available for this item.” No sellable ones gives “No sellable batches on hand.”

#### Keyboard

First choice selected. ↑ and ↓ select another. Enter accepts; Esc cancels.

#### Rules touched

See [business rules](#business-rules).

#### Edge cases

- Same-price batches can share the selection result.
- A batch expiring today is included.
- No expiry sorts after dated choices.
- Stock can change between choosing and paying.
- Selected selling price is applied even though the exact physical batch is not reserved.

#### Open questions

CONFLICT: The wording offers an exact batch. Only the chosen selling price group is carried to checkout.

### Finish this bill first

- **Type** dialog
- **Purpose** Protect active items when an old bill is requested for change or return.
- **Used by** Owner or cashier
- **How to reach it** Request an old-bill edit or return while a current bill already contains items.
- **Where the user goes next** Return to Billing to pay or hold the current sale.
- **How often used** Occasional (estimated).
- **Priority** Important.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Reason | What the user must do | Pay or hold (F8) the bill on screen, then open the old bill again. | Current sale is nonempty. |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| OK | Pointer or keyboard | Enter | Return to Billing to pay or hold the current sale. | No old sale is changed. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| None | — | — | — |

#### States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Skipped when there are no current items.

#### Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

#### Rules touched

See [business rules](#business-rules).

#### Edge cases

- Cancel or OK has no effect on the past bill.
- Paying can clear the way for a second attempt.
- Holding can clear the way for a second attempt.
- Printable history remains available during the active bill.
- No owner approval is requested until the current bill is resolved.

#### Open questions

No unresolved behavior identified by source review.

### Change bill {number}?

- **Type** dialog
- **Purpose** Confirm cancellation and replacement of a paid bill.
- **Used by** Owner or cashier
- **How to reach it** Choose the corresponding action for a paid sale in Past bills with no current items.
- **Where the user goes next** Continue to owner approval if needed, then reopen the remaining items in Billing.
- **How often used** Occasional (estimated).
- **Priority** Important.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Original bill | Number, previous total and explanation | Bill 1001 (Rs 950.00). Its items open as a new bill so you can fix them and take payment again. | Saved sale |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Edit bill | Pointer or keyboard | Enter | Continue to owner approval if needed, then reopen the remaining items in Billing. | Immediately voids the original and returns recorded stock once approved. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| None | — | — | — |

#### States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Voided and missing sales are blocked before this confirmation. The user continues in Billing after approval.

#### Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

#### Rules touched

See [business rules](#business-rules).

#### Edge cases

- Cancel leaves the original bill paid.
- A cashier must supply the owner PIN.
- An existing current bill stops the operation before this step.
- The original stays in history with a void reason.
- Abandoning the adjusted bill does not reinstate the original.
- Items with no linked product identifier are skipped when recreating the bill.

#### Open questions

CONFLICT: Guidance refers to settling only the difference or refunding. No dedicated refund or computed difference is recorded here; checkout takes payment for the adjusted bill.

### Return items from bill {number}?

- **Type** dialog
- **Purpose** Open a paid bill as an adjusted sale for an item return.
- **Used by** Owner or cashier
- **How to reach it** Choose the corresponding action for a paid sale in Past bills with no current items.
- **Where the user goes next** Continue to owner approval if needed, then reopen the remaining items in Billing.
- **How often used** Occasional (estimated).
- **Priority** Important.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Original bill | Number, previous total and explanation | Bill 1001 (Rs 950.00). Stock goes back automatically and the edit is logged. | Saved sale |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Open for return | Pointer or keyboard | Enter | Continue to owner approval if needed, then reopen the remaining items in Billing. | Immediately voids the original and returns recorded stock once approved. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| None | — | — | — |

#### States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Voided and missing sales are blocked before this confirmation. The user continues in Billing after approval.

#### Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

#### Rules touched

See [business rules](#business-rules).

#### Edge cases

- Cancel leaves the original bill paid.
- A cashier must supply the owner PIN.
- An existing current bill stops the operation before this step.
- The original stays in history with a void reason.
- Abandoning the adjusted bill does not reinstate the original.
- Items with no linked product identifier are skipped when recreating the bill.

#### Open questions

CONFLICT: Guidance refers to settling only the difference or refunding. No dedicated refund or computed difference is recorded here; checkout takes payment for the adjusted bill.

### Owner approval

- **Type** dialog
- **Purpose** Authorize a cashier to change or reopen a paid sale.
- **Used by** Cashier with approval from an active owner
- **How to reach it** A cashier confirms Edit bill or Open for return on a paid sale.
- **Where the user goes next** Validate the PIN; return to Billing with an adjusted sale when approved.
- **How often used** Occasional (estimated).
- **Priority** Important.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Reason | Approval prompt | Changing a saved bill needs the owner’s PIN. | Cashier confirmed the action. |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Approve | Pointer or keyboard | Enter | Validate the PIN; return to Billing with an adjusted sale when approved. | A matching active owner authorizes the void. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Owner PIN | Required masked text | Blank; the prompt asks for 4–8 digits. | Too short says “Type the 4–8 digit PIN.” An unrecognized PIN says “Wrong owner PIN.” |

#### States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Only displayed when the signed-in user is not an owner. Cancel leaves the original bill untouched.

#### Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

#### Rules touched

See [business rules](#business-rules).

#### Edge cases

- A PIN shorter than four is refused before lookup.
- A cashier PIN is not owner approval.
- A wrong owner PIN leaves the sale unchanged.
- Owners skip the approval step.
- Esc returns without any void.

#### Open questions

The prompt applies only a minimum-length check before lookup. The verified owner acceptance depends on stored account rules.

### Add note to bill

- **Type** dialog
- **Purpose** Enter optional information that can be printed with the sale.
- **Used by** Owner or cashier
- **How to reach it** Inactive. The operation is defined with no reachable action in Billing.
- **Where the user goes next** Keep a trimmed note and return to Billing.
- **How often used** Occasional (estimated).
- **Priority** Important.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Current note | Optional text | Customer will collect tomorrow | Current sale note |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Save note | Pointer or keyboard | Enter | Keep a trimmed note and return to Billing. | Records a note action. Printing requires the note field in the receipt design. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Bill note (prints if receipt has {note}) | Optional text | Current note or blank | Blank clears. |

#### States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Defined success text is “Bill note saved.” or “Bill note removed.”

#### Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

#### Rules touched

See [business rules](#business-rules).

#### Edge cases

- Blank clears the note.
- A note is trimmed.
- The note is outside the saved cart.
- Notes print only where configured.
- The command has no supported visible entry.

#### Open questions

No unresolved behavior identified by source review.

### {Product name}

- **Type** dialog
- **Purpose** Inspect a selected product and its batch details.
- **Used by** Owner or cashier
- **How to reach it** Inactive. The operation is defined with no reachable action in Billing.
- **Where the user goes next** Return to Billing.
- **How often used** Occasional (estimated).
- **Priority** Important.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Stock summary | Shelf price and on-hand units | Shelf price: Rs 500.00 · Stock: 4 | Current product |
| Batches | Batch identification, expiry, units and price | Batch P25 · Exp 02/12/2026 · 4 units · Rs 500.00 | Shows positive quantities when batch records exist. |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Close / Done | Pointer or keyboard | Enter | Return to Billing. | Read-only. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| None | — | — | — |

#### States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. If missing, “Product details not found.” With no batch records, “No batch records on hand.”

#### Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

#### Rules touched

See [business rules](#business-rules).

#### Edge cases

- Missing product exits before showing details.
- Zero-quantity batches are omitted.
- Undated batches say “No expiry”.
- Missing batch identifier uses a dash.
- The command has no supported visible entry.

#### Open questions

No unresolved behavior identified by source review.

### Sale receipt

- **Type** print output
- **Purpose** Provide evidence of a completed or voided sale and its return of change.
- **Used by** Owner or cashier
- **How to reach it** Pay with automatic printing enabled, reprint the last bill, print from Past bills, or run a test from Printer settings or the receipt editor.
- **Where the user goes next** Print after the sale is saved.
- **How often used** Every sale when automatic printing is enabled (estimated).
- **Priority** Critical.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Sale and totals | Bill number, date or time, subtotal, discounts, final total, configured tax and rounding presentation | Bill 1001 and TOTAL Rs 950.00 | Saved sale plus current receipt settings. |
| Sale items | Item name, quantity, price, gross amount, barcode, previous price and discount | 2 × Rs 500.00 | Uses saved sale data. Actual batch and expiry values are unavailable to this printout. |
| Payments and change | Method, reference, tendered cash or applied electronic amount, change and possible balance | Cash Rs 1,000.00 and Change Rs 50.00 | Optional receipt information. |
| Shop information | Shop name, address, phone and email | Sample Vet Pharmacy | Uses current settings on original and reprint. |
| Sale context | Cashier, note, customer placeholder, items or units, savings, optional barcode, QR and signature | You saved Rs 50.00 today! | Receipt configuration controls inclusion. Customer placeholder says Walk-in. |
| Copy or void status | Special marking | COPY or *** VOIDED *** | Voided status takes precedence over the automatic copy marker. |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Automatic print | Via checkout | — | Print after the sale is saved. | Auto-print and a configured printer are required. |
| Reprint | Pointer or keyboard | F10 | Send one copy with the applicable copy or void marking. | Does not open the drawer. |
| Test print | Pointer or keyboard | — | Send sample receipt values. | Printer configuration and permissions apply. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| None | — | — | — |

#### States

Saved sales can print locally. Printer settings offer 58 mm and 80 mm paper. The printer may be absent, unresponsive or configured to save a text proof. An automatic print can be silently skipped if printing is off or no printer is selected.

#### Keyboard

The originating workflow provides keyboard access. The receipt itself expects no input.

#### Rules touched

See [business rules](#business-rules). The applied receipt design affects the receipt. Its optional tax is calculated as the inclusive share of the paid total. Its optional rounding can change only the displayed amount.

#### Edge cases

- Original printing uses the configured 1–3 copies. A reprint always sends one.
- A voided bill can be reprinted.
- A changed receipt design or shop details can affect a reprint of an old sale.
- Automatic drawer opening is possible for cash if enabled, only on the first original copy.
- The print attempt follows sale commit, so failure cannot lose the bill.
- A generic copy marker can be suppressed by the design or replaced by a configured reprint-specific item.

#### Open questions

UNKNOWN: Actual output with a physical printer, drawer and special scripts was not checked. CONFLICT: The receipt supports batch and expiry information for items, while real sale receipts do not receive those values.

### Bill draft autosave

- **Type** background process
- **Purpose** Keep the current unpaid cart recoverable for the signed-in user.
- **Used by** Owner or cashier
- **How to reach it** Runs after current bill totals change, or when an action explicitly saves the draft.
- **Where the user goes next** Restore the unfinished bill when offered after opening Billing.
- **How often used** Every sale (estimated).
- **Priority** Critical.

#### Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Recovery data | Items, prices, quantities and discounts | 2 units and a whole-bill discount | Stored per user as an unfinished cart. |

#### Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Recover | Via Billing | — | Restore the unfinished bill when offered after opening Billing. | The user can also choose to start new. |

#### Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| None | — | — | — |

#### States

Save is queued 400 ms after the most recent bill recalculation. Empty cart removes the draft. Periodic save errors are logged. The background process itself has no direct user interaction.

#### Keyboard

The process has no keyboard inputs. Use Billing to recover an unfinished bill.

#### Rules touched

See [business rules](#business-rules).

#### Edge cases

- Frequent edits reschedule the save.
- Empty cart clears the persisted draft.
- Each signed-in user can have a distinct draft.
- Customer details, notes and replacement context are outside the cart payload.
- An interruption before the deferred write can lose the latest changes.

#### Open questions

UNKNOWN: The exact last successfully persisted cart after a real interruption was not tested.

### Products

- Type: screen
- Purpose: Find, review and maintain products and stock status.
- Used by: Owner and Cashier.
- How to reach it: Products navigation, Ctrl+3, Low stock list in Search, a low-stock notification, or a Home product shortcut.
- Where the user goes next: Select a product or choose Add product for the editor. Add with AI opens the assistant. Ctrl+2 opens Stock in.
- How often used: daily (workflow estimate).
- Priority for the user: important.

#### Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Product | Name and primary barcode | Text | Kitten Food 2 kg; 2000000000015 | Product record | Barcode can be blank |
| Category | Product grouping | Text | Pet food | Product category | Can be empty for incomplete historical records |
| Price | Current catalogue selling price | Rs | 5,450.00 | Product record | No matching entry |
| Stock | Units on hand | Whole number | 12 | Product stock | No matching entry |
| Status | Availability and expiry | Text | Out of stock, Low stock, In stock, Expired stock, Expires soon | Reorder point, units and batch dates | Expiry indicators only apply to qualifying stock |
| Low stock (n) | Number of qualifying products | Whole number | 8 | Active catalogue, reorder and units | Count can be zero |

#### Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Filter | Tab or pointer, choose All products, Low stock or Switched off | Reloads matching products | None / both | Only updates the view |
| Search | Type into search field | Refreshes results as input changes | None / both | Nothing |
| Open product | Choose a result | Shows product and stock batches | None / both | Nothing |
| Add product | Ctrl+N or Add product | Opens New product | None / both | Nothing until save |
| Add with AI | Choose action | Opens assistant with a product-entry prompt | AI availability applies | Requires later AI confirmation to save |

#### Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Search | Text, optional | Blank | Catalogue search uses name and barcode. Low stock search uses the product name | No direct submission needed |
| Filter | Choice | All products | All products, Low stock, Switched off | Select to apply |

#### States

Loading products… appears while loading. “Nothing here” shows “No products match. Change the search or the filter, or add a product.” The load error says “Products could not be loaded. Try refreshing the list.” Offline product work uses shop records. All products is active-only. The standard catalogue query fetches at most 1,000 per search. There is no page-selection action. Successful searches return ranked matches, or alphabetical entries without a search. Low-stock results sort by quantity then name. Editor permissions apply per action.

#### Keyboard

Tab and Shift+Tab traverse available actions. No special Delete binding was found. Typing into Product search filters the list. Ctrl+N opens New product. Ctrl+S saves with an editor open. Esc closes the editor. Search has no dedicated scanner timing detection.

#### Rules touched

An item with a positive reorder point may be flagged when stock is at or below that point. For example, 2 units at a reorder point of 3 qualifies as low. See [Business rules](#business-rules).

#### Edge cases

1. Zero stock shows “Out of stock”.
2. An inactive product is found through “Switched off”.
3. A product without a barcode can be found by its name.
4. Products can have availability and expiry warnings together.
5. A catalogue with above 1,000 matching results requires more specific searches; there is no paging action.

#### Open questions

None identified in source.

### New product / product name

- Type: screen
- Purpose: Create or change a product, review its stock, and correct batches as permitted.
- Used by: Owner and Cashier.
- How to reach it: Add product, Ctrl+N, the Add a product search action, select a product, or open a Home low-stock product.
- Where the user goes next: Return to Products by closing, add another product through the keyboard confirmation flow, or open category, barcode and batch actions.
- How often used: daily (workflow estimate).
- Priority for the user: important.

#### Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Name or New product | Identity of the edited product | Text | New product | Product name or creation state | Never |
| Stock on hand | Product stock across batches | Integer units | 8 | Product record | New product |
| Batch entries | Quantity, expiry status and date, price status, received date, selling price, batch identifier | Integer, text, date, Rs | 8 units; Current price; received 01 Dec 2026 | Positive remaining batches, dated batches first by expiry, then receipt | New product or no remaining batch |
| Price policy | Two prices still in stock | Text | “Two prices on hand: old price sells first” | Current product stock pricing policy | Single price policy |
| Medicine details | Generic name, strength, form and applicable animals | Text | Ivermectin; 1% w/v; Injection; Cattle | Medicine information | “This is a medicine” off |

#### Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Save product | Ctrl+S or choose action | Shows “Saved: [name]” or “Saved: [name] with [quantity] in stock” and opens saved product | No prompt from these two entry points / both | Product and optional opening delivery |
| Save through last field | Enter | Opens confirmation and, for a new product, opens the next form after success | Explicit confirmation / both | Same product and opening delivery data |
| Generate | Choose barcode action | Fills primary barcode with the next in-store value | Existing primary barcode requires confirmation / both | The draft gets an unused in-store number. It links to this product on save |
| New category | Choose New beside Category | Opens New category | Both | A successful category save is immediate |
| Remove | Choose Remove for existing product | Opens confirmation | Owner only | Deletes unused product or switches off a product with history |
| Correct a batch | Change expiry date or Change count | Opens the corresponding dialog | Expiry correction for both; count correction owner only | Writes changed batch value and audit history if applicable |
| Close | Esc or Close | Closes editor and clears selection | No discard prompt / both | Unsaved edits do not apply |

#### Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Name (with pack size) | Text, required | Blank | 120 characters after trimming. “Enter the product name (with the pack size, e.g. "Whiskas Adult 1.2 kg").” “The name is too long (120 letters at most).” A duplicate fails | Next field |
| Barcode | Text, optional | Blank | Primary value max 40 characters; unique across products. “The barcode is too long.” | Next field |
| More barcodes (comma between) | Text list, optional | Blank | Comma-separated; trimmed, deduplicated; unique across products | Next field |
| Category | Existing category, required | Previous editor category or first available | “Choose a category.” | Field navigation |
| Unit | Choice, required | Piece; can carry over from an unsaved new product | Piece, Pack, Bag, Kg, Bottle, Box, Tin, Sachet, Tube, Strip | Field navigation |
| Reorder level | Whole number, required | 0 | “The reorder level is a whole number (0 = no warning).” | Next field |
| Cost price (Rs); Selling price (Rs) | Money, required | 0 and 0 | Nonnegative with up to two decimal places and no more than Rs 100,000,000 each. “Type the prices like 450 or 450.50.” | Next field |
| How many; Expiry date | Whole number; date, both optional for new product | Empty | A date requires positive opening stock. Already-passed dates are rejected. Blank date means no expiry for this delivery | Field navigation |
| This is a medicine; medicine details | Choice and optional text | Off, except carry-over from an unsaved new product | Generic name 120 characters, strength 60, form 60, animals 120; extra characters are cut off on save. Suggested forms include Tablet, Chewable tablet, Capsule, Injection, Oral liquid, Oral powder, Spot-on, Spray, Ointment / cream, Shampoo, Drops, Vaccine, Bolus and Premix (feed) | Field navigation |
| For sale (switch off to hide it from billing) | Choice | On | On or off | Enter on last applicable field triggers save confirmation |

#### States

Existing products without batches show “No stock yet. Add it in Stock in (Ctrl+2).” Validation messages include “Stock now is a whole number, like 12.”, “This expiry date has already passed. Pick the date printed on the pack.”, “Type how many you have now, so the expiry date is saved with them.”, “That barcode is already used by "[product]".” and “A product called "[name]" already exists.” Missing products return “That product no longer exists.” Offline editing uses shop records. A Cashier can choose Remove but sees “Only the owner can remove products.” Batch count is unavailable to Cashiers. Stock actions only apply to batches with positive remaining units.

#### Keyboard

New product requests focus in Name. Ctrl+S saves. Esc closes the editor. Enter advances through editor fields and the intended last-field flow asks to save. Generate is skipped by Tab. A scanner can type its value into Barcode; its Enter suffix can advance the form.

#### Rules touched

A new product with opening stock produces both a product and a delivery. For example, 8 units at Rs 100 cost records Rs 800 in opening stock. Stock and expiry are maintained per batch. See [Business rules](#business-rules).

#### Edge cases

1. An expiry entered with zero opening stock is rejected.
2. An existing active product blocks the same name. An existing barcode blocks reuse across products even if a product is switched off.
3. A product can be saved without a barcode and later given one in Labels.
4. Zero-remaining batches do not appear, including an adjusted batch reduced to zero.
5. Opening stock is saved after the product itself. If the stock save fails, the product can already exist while the editor reports an error.
6. Expiry details for existing stock are changed per batch instead of using the optional opening expiry.
7. Changing the catalogue selling price on this form does not rewrite the stored prices of existing batches.

#### Open questions

UNKNOWN: Actual focus and last-field Enter sequence with every conditional medicine and expiry field has not been exercised on Windows.

### Add this product? / Save the changes?

- Type: dialog
- Purpose: Confirm the product name and selling price before saving through the Enter workflow.
- Used by: Owner and Cashier.
- How to reach it: Press Enter at the final Product editor field.
- Where the user goes next: Return to the editor on cancellation or validation error. A newly added product opens the next New product form.
- How often used: daily (workflow estimate).
- Priority for the user: important.

#### Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Preview | Trimmed product name and entered selling price | Text and Rs | Kitten Food 2 kg · Rs 5,450.00 | Unsaved product information | Never |

#### Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Add product / Save | Enter or choose action | Saves through product validation | This is the confirmation / both | Product and opening stock if entered |
| Cancel | Esc or Cancel | Returns to draft | Both | Nothing |

#### Things the user can enter

No fields. The values come from the editor.

#### States

The prompt is immediate. Validation follows confirmation and appears in the editor. After a successful new-product save the app shows “Saved. Type the next product.” This works offline.

#### Keyboard

Tab and Shift+Tab stay within the dialog. Enter submits from an input; Esc cancels. Space can activate a focused action. No separate scanner routing was found.

#### Rules touched

The dialog does not validate prices itself. A saved new product can lead directly to another blank form. See [Business rules](#business-rules).

#### Edge cases

1. An invalid price stays as entered in the prompt.
2. Cancel preserves the unsaved draft.
3. Missing category is caught on save.
4. Successful edit keeps the saved product open.
5. Duplicate barcode is caught only after submitting.

#### Open questions

None identified in source.

### Replace the barcode?

- Type: dialog
- Purpose: Confirm replacing an existing primary barcode in the current product draft.
- Used by: Owner and Cashier.
- How to reach it: Choose Generate on a product form that already has a primary barcode.
- Where the user goes next: Return to the editor with the previous value on cancel or a generated value on approval.
- How often used: occasional (workflow estimate).
- Priority for the user: occasional.

#### Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Existing barcode | Value currently entered | Text | 2000000000015 | Product draft | Never |
| Message | “This product already has [barcode].” | Text | This product already has 2000000000015. | Existing value | Never |

#### Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Make a new one | Enter or choose action | Puts generated value in draft | This is the confirmation / both | Changes become effective for the product on save |
| Cancel | Esc or Cancel | Keeps previous value | Both | Nothing |

#### Things the user can enter

No fields.

#### States

The prompt is immediate and works offline. The generation step can fail through general application error handling.

#### Keyboard

Tab and Shift+Tab stay within the dialog. Enter submits from an input; Esc cancels. Space can activate a focused action. No separate scanner routing was found.

#### Rules touched

With a blank barcode, Generate skips this question. The generated value creates no product association until save. See [Business rules](#business-rules).

#### Edge cases

1. Blank values bypass the prompt.
2. Cancel keeps the prior barcode.
3. A generated value can be edited before save.
4. Closing the product editor discards the pending association.
5. Additional barcodes are separate from the primary value.

#### Open questions

None identified in source.

### New category

- Type: dialog
- Purpose: Create and select a category for the current product.
- Used by: Owner and Cashier.
- How to reach it: Choose New for Category in the Product editor.
- Where the user goes next: On Add, return to the editor and select the new category. Cancel returns without creating it.
- How often used: occasional (workflow estimate).
- Priority for the user: important.

#### Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Name | Proposed category | Text | Pet food | User input | Blank before entry |

#### Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Add | Enter or choose action | Creates category, refreshes category options and selects it | Both | Category record |
| Cancel | Esc or Cancel | Returns to editor | Both | Nothing |

#### Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Name | Text, required | Blank | Trimmed, 1–60 characters. “Enter a name (60 letters at most).” | Add |

#### States

Works offline. A duplicate yields “"[name]" already exists.” The category save error is presented by the app after the initial prompt has closed.

#### Keyboard

Tab and Shift+Tab stay within the dialog. Enter submits from an input; Esc cancels. Space can activate a focused action. No separate scanner routing was found. Focus starts on Name.

#### Rules touched

Saved categories are available immediately and are not tied to the later product save. Category options follow configured order then name. See [Business rules](#business-rules).

#### Edge cases

1. A blank name is rejected.
2. Whitespace is stripped.
3. More than 60 characters are rejected.
4. A duplicate cannot be created.
5. Closing the product draft after creating a category leaves the saved category available.

#### Open questions

None identified in source.

### Remove [product name]?

- Type: dialog
- Purpose: Review the effect of removing a product before confirming.
- Used by: Owner.
- How to reach it: Choose Remove for an existing Product as Owner.
- Where the user goes next: On success, returns to Products. A switched-off product can be opened again under Switched off.
- How often used: rare (workflow estimate).
- Priority for the user: critical.

#### Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Name | Product considered for removal | Text | Kitten Food 2 kg | Open product | Never |
| Consequences | Unused products can be deleted; product history is retained by switching products off | Text | Find it under Switched off after removal | Product history rule | Never |

#### Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Remove product | Enter or choose action | Deletes unused product or switches an existing historical product off | This is the confirmation / Owner | Catalogue change and audit |
| Cancel | Esc or Cancel | Keeps product and editor | Owner | Nothing |

#### Things the user can enter

No fields.

#### States

Works offline. Cashiers get “Only the owner can remove products.” Success says “[name] deleted.” or “[name] taken off sale (it has history). Find it under Switched off.” A missing product says “That product no longer exists.”

#### Keyboard

Tab and Shift+Tab stay within the dialog. Enter submits from an input; Esc cancels. Space can activate a focused action. No separate scanner routing was found.

#### Rules touched

A bill or stock history prevents deletion. An inactive historical product can be enabled again via For sale. See [Business rules](#business-rules).

#### Edge cases

1. Product never stocked or sold is removed permanently.
2. Products with sale history remain identifiable in old bills.
3. A stock movement alone can preserve the product.
4. An already inactive historical product reports that it is already removed from sale.
5. A Cashier sees the Owner restriction before the prompt.

#### Open questions

None identified in source.

### Change expiry date

- Type: dialog
- Purpose: Correct the expiry date of one batch or clear it for stock that does not expire.
- Used by: Owner and Cashier.
- How to reach it: Choose Change expiry date for a Product batch with units on hand.
- Where the user goes next: Returns to refreshed Product details after saving or back to the existing form on cancellation.
- How often used: occasional (workflow estimate).
- Priority for the user: important.

#### Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Batch note | Remaining units and receipt date | Whole number and date | 8 units · received 01 Dec 2026 | Selected batch | Never |
| Expiry date | Current or proposed expiry | Date | 30 Jun 2027 | Selected batch, then user input | Empty when no date exists |

#### Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Save date | Enter or choose action | Shows “Expiry date changed.” and reloads the product | Both | Batch and audit when date changes |
| Cancel | Esc or Cancel | Returns to the product | Both | Nothing |

#### Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Expiry date | Date, optional | Existing date | “Leave it empty if this stock does not expire.” A historical date can be entered here | Save date from an input |

#### States

Works offline. A stale batch returns “That batch no longer exists.” The form stays available to cancel. Saving the same date succeeds without a data change.

#### Keyboard

Tab and Shift+Tab stay within the dialog. Enter submits from an input; Esc cancels. Space can activate a focused action. No separate scanner routing was found.

#### Rules touched

Choosing a date enables expiry tracking on the product. A previous date is allowed here even though an already-expired date is rejected on a new delivery. See [Business rules](#business-rules).

#### Edge cases

1. Blank clears expiry.
2. Same date leaves data unchanged.
3. An older date can mark stock expired.
4. A deleted batch cannot be updated.
5. Other batches of the product retain their dates.

#### Open questions

None identified in source.

### Change stock of this batch

- Type: dialog
- Purpose: Correct a batch count and record why stock changed.
- Used by: Owner.
- How to reach it: Choose Change count on an existing Product batch with units on hand.
- Where the user goes next: Returning after a successful correction reloads the Product and batches.
- How often used: occasional (workflow estimate).
- Priority for the user: critical.

#### Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Batch reference | Batch number, receipt date and units on hand | Text, date and whole number | LOT-92 · received 01 Dec 2026 · 8 on hand | Selected batch | Identifier falls back to a dash |

#### Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Save change | Enter or choose action | Shows “Stock changed and logged.” | Owner | Batch, product stock, movement and audit |
| Cancel | Esc or Cancel | Returns to the Product editor | Owner | Nothing |

#### Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Change (e.g. -2) | Nonzero signed whole number, required | Blank | “Type a number like -2 or 5.” A negative result for remaining stock is blocked | Save change |
| Reason | Text, required | Blank | “Write why the stock is changed (e.g. "expired, thrown away").” | Save change |

#### States

Works offline. A failed correction says “That batch no longer exists.” or states how many units remain available to subtract. Cashiers have no Change count action.

#### Keyboard

Tab and Shift+Tab stay within the dialog. Enter submits from an input; Esc cancels. Space can activate a focused action. No separate scanner routing was found. Focus starts in Change.

#### Rules touched

For example, 8 with a change of −2 becomes 6. An upward correction beyond the stored received quantity also raises that quantity to the new remaining count. See [Business rules](#business-rules).

#### Edge cases

1. Zero change is rejected.
2. A positive correction is accepted.
3. A reduction past current stock is blocked.
4. A correction to zero removes the batch from the editor's active batch list.
5. An empty reason is blocked.
6. A Cashier has no count correction action.

#### Open questions

None identified in source.

### Stock in

- Type: screen
- Purpose: Record incoming products, quantities, prices and batch expiry as one delivery.
- Used by: Owner and Cashier.
- How to reach it: Stock in navigation, Ctrl+2, or an assistant link to Stock in.
- Where the user goes next: New supplier creates a supplier. Save delivery can open New price for [product name]. Otherwise it saves and returns to product search.
- How often used: daily (workflow estimate).
- Priority for the user: critical.

#### Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Product search matches | Active name and units available | Text and integer | Kitten Food 2 kg · 12 in stock | Catalogue | Empty search or no match |
| Delivery items | Name, quantity, cost, selling price, batch reference, expiry, cost total, margin and validation | Text, integer, date and Rs | 5 units at Rs 400.00 cost, Rs 500.00 selling, 20% margin | Draft and catalogue defaults | None before adding product; margin absent if sale price is zero or cannot be read |
| Delivery totals | Number of entries, combined units and total cost | Integer and Rs | 2 line(s) · 10 units · Rs 4,000.00 | Current draft | Never |
| Recent deliveries | Delivery number, supplier, invoice date and total cost | Text, date and Rs | GRN-00001 · No supplier · 02/12/2026 | Latest 30 by saved record sequence | Before first delivery |

#### Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Find and add product | Type or scan, pick suggestion or Enter | Adds a new delivery entry, refocuses quantity | Both | Draft only |
| New supplier | Choose action | Opens New supplier | Both | Supplier saved separately on approval |
| Remove line | Choose action for the item | Removes entry and returns to search | Both / no confirmation | Draft only |
| Save delivery | Ctrl+S or choose action | Checks all entries, asks about price differences where needed, saves and refreshes Recent deliveries | Both / conditional new-price question | Delivery, batches, product stock and prices, stock movements and audit |

#### Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Supplier (optional) | Existing active supplier | None at first; previous selection can persist after delivery | Active suppliers in name order | Standard choice navigation |
| Invoice no. (optional) | Text | Blank | Duplicate for same supplier is blocked | Advances field |
| Invoice date | Date | Today | Dates beyond tomorrow are blocked | Standard date entry |
| Scan or type a product to add it | Text | Blank | Existing active product by name or barcode | Submit matching product |
| Qty | Whole number, required | 1 | 1–1,000,000. “Quantity must be a whole number, 1 or more.” | Advance |
| Cost; Selling | Money, required | Product's current prices | Nonnegative. “Type the cost price.” / “Type the selling price.” | Advance |
| Batch no. (optional) | Text | Blank | Up to 60 characters; stored trimmed | Advance |
| Expiry date | Date, optional | Most recent dated batch when that date has not passed | Older than today is blocked. “This expiry date has already passed. Pick the date printed on the pack.” | Date entry or next field |

#### States

Empty delivery: “No items yet” and instructions to search or scan. Empty history: “No deliveries yet” and “Saved deliveries appear here.” Search miss: “No product matches “[search]”. Add it in Products first.” Validation can say “Add at least one item.”, “The invoice date is in the future.” or “Invoice [number] from [supplier] is already entered.” A valid save says “[number] saved: [units] units in stock, [amount].” Works offline for both roles. No pagination of the 30 recent deliveries or on-screen note field. The shared error handling covers load and save failures. After success, entries and invoice number are cleared and invoice date resets to today.

#### Keyboard

Focus starts at product search. Enter adds the highlighted match, exact barcode, or sole name match. Up/Down choose a suggestion. Esc clears the search. Adding a product moves focus to Qty. Enter in a delivery text field advances to the next focusable field. Ctrl+S starts saving. Remove line is skipped by Tab. No special Delete shortcut was found.

#### Rules touched

Each saved delivery item becomes a separate batch. For example, 5 at Rs 400.00 plus 3 at Rs 250.00 yields a delivery total of Rs 2,750.00. Margin is (selling − cost) ÷ selling. Prices under cost produce “below cost!” and can still be saved. See [Business rules](#business-rules).

#### Edge cases

1. Missing supplier is allowed and shows as “No supplier” in history.
2. A duplicate scan makes a separate batch entry.
3. For a new delivery with a different price, cancelling the price question preserves the draft.
4. A prior expiry that has passed appears as a hint but is not chosen automatically.
5. An existing number entered without supplier is outside the supplier duplicate check.
6. A switched-off or deleted product is rejected when the delivery is saved.

#### Open questions

UNKNOWN: Keyboard-only access to Remove line was not found in authored actions. Actual keyboard navigation among date inputs was not run.

### Stock in product matches

- Type: popup menu
- Purpose: Choose a matching product for Stock in.
- Used by: Owner and Cashier.
- How to reach it: Type or scan in Scan or type a product to add it on Stock in.
- Where the user goes next: Choosing a product returns to the Stock in workflow.
- How often used: daily (workflow estimate).
- Priority for the user: important.

#### Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Suggestions | Matching products | List, at most 20 | Kitten Food 2 kg | Catalogue name or barcode search | Empty field or no matches |
| Match facts | units on hand | Product data | Kitten Food 2 kg | Catalogue | No matching entries |

#### Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Pick result | Up/Down choose a match, Enter adds it, and Esc clears search. Pointer selection adds the chosen product. | Uses the product in Stock in | Both | Does not itself save a bill or delivery |

#### Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Scan or type a product to add it | Text, optional | Blank | Name or barcode | Submit search or pick result depending on screen |

#### States

No list for a blank search. Unknown submission shows the no-match error on Stock in. Works offline using shop records.

#### Keyboard

Up/Down choose a match, Enter adds it, and Esc clears search. Pointer selection adds the chosen product.

#### Rules touched

An exact barcode and better name matches rank ahead of weaker matches. Suggestion limits are per search. See [Business rules](#business-rules).

#### Edge cases

1. Blank search dismisses matches.
2. More than 20 matches are capped.
3. Exact code can be used before suggestions settle.
4. A sole loose result can be added on Enter without a selected suggestion.
5. Repeat scans create separate entries.

#### Open questions

None identified in source.

### New supplier

- Type: dialog
- Purpose: Create an active supplier for this and later deliveries.
- Used by: Owner and Cashier.
- How to reach it: Choose New supplier in Stock in.
- Where the user goes next: On success Stock in refreshes suppliers, selects the new supplier and shows “Supplier added.”
- How often used: occasional (workflow estimate).
- Priority for the user: important.

#### Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Proposed supplier | Name, phone and address | Text | City Pet Supplies | Current input | Blank at start |

#### Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Add supplier | Enter or choose action | Creates and selects the supplier | Both | Supplier record |
| Cancel | Esc or Cancel | Returns to delivery | Both | Nothing |

#### Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Name | Text, required | Blank | Up to 120 trimmed characters. “Enter the supplier's name.” | Submit |
| Phone; Address | Text, optional | Blank | Trimmed if present; stored empty if blank | Submit |

#### States

Works offline. Duplicate: “The supplier "[name]" already exists.” Validation keeps the dialog available.

#### Keyboard

Tab and Shift+Tab stay within the dialog. Enter submits from an input; Esc cancels. Space can activate a focused action. No separate scanner routing was found. Focus starts on Name.

#### Rules touched

Net new suppliers are active and available immediately. Later cancellation of the delivery does not undo supplier creation. See [Business rules](#business-rules).

#### Edge cases

1. Blank name is rejected.
2. Existing name is rejected.
3. Phone may be blank.
4. Address may be blank.
5. The supplier stays saved if the delivery is later abandoned.

#### Open questions

None identified in source.

### New price for [product name]

- Type: dialog
- Purpose: Set how the current and incoming stock will price at billing.
- Used by: Owner and Cashier.
- How to reach it: Save delivery when a product's incoming price differs from sellable stock already on hand.
- Where the user goes next: Confirm each question in turn and save the delivery when all required decisions exist. Cancel to return to Stock in without saving.
- How often used: occasional (workflow estimate).
- Priority for the user: critical.

#### Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| On-hand stock count | Unexpired, sellable quantity | Integer | 6 | Current batches | Never |
| Existing prices and new price | Comparison needed to choose a policy | Rs | Rs 400.00 / Rs 450.00 vs Rs 500.00 | Current batches and incoming entry | Never |

#### Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Change all stock to [amount] | Choose first option then Use this / Enter | Old and new stock sells at new price | Explicit choice / both | Delivery, stock prices and audit on successful final save |
| Keep the old price until the old stock is sold | Choose then Use this / Enter | Billing sells old stock at its price before new stock | Explicit choice / both | Delivery and price policy on successful final save |
| Ask at billing | Choose then Use this / Enter | Cashier selects price when billing the product | Explicit choice / both | Delivery and price policy on successful final save |
| Cancel | Esc or Cancel | Aborts current save attempt | Both | Nothing from the draft |

#### Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Price policy | One of three required choices | First option | Change all, keep old until sold, ask at billing | Use this |

#### States

Appears only after draft fields validate and only if existing sellable units have a different price. Works offline. The delivery can still fail validation after choosing a policy. The draft is retained on cancel.

#### Keyboard

Focus starts on the options. Up/Down changes the choice. Enter or Use this confirms. Esc cancels.

#### Rules touched

For example, if 6 units sell at Rs 400.00 and new stock sells at Rs 500.00, keeping the old price lets the 6 sell at Rs 400.00 before the new price applies. See [Business rules](#business-rules).

#### Edge cases

1. Zero sellable stock skips the dialogue.
2. Expired stock alone cannot trigger the question.
3. Unchanged price skips the question.
4. Several affected products yield separate choices.
5. Repeated product entries use the last incoming price for the question.
6. Cancelling any question prevents the entire attempt from being saved.

#### Open questions

None identified in source.

### Labels

- Type: screen
- Purpose: Prepare shelf and product labels and send them to a selected printer.
- Used by: Owner and Cashier.
- How to reach it: Labels navigation, Ctrl+8, Print barcode labels in Search, or an assistant link.
- Where the user goes next: Print labels opens a system printer chooser; cancel returns to Labels.
- How often used: occasional (workflow estimate).
- Priority for the user: important.

#### Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Items to label | Product name, barcode, selling price and label count | Text, Rs and integer | Kitten Food 2 kg · 2000000000015 · Rs 5,450.00 · 12 | Catalogue, billing price and draft | No chosen product |
| Print quantity summary | Label count and sheet count if applicable | Integer | 25 labels · 2 sheet(s) | Copies and paper option | Never |
| Preview (first page) | Result with selected sheet or roll and enabled fields | Print preview | Four product facts per label with all options enabled | Current draft and shop settings | Uses a sample product if print count is zero |
| Search results | Product name and current catalogue price | Text and Rs | Kitten Food 2 kg · Rs 5,450.00 | Catalogue | No matches |

#### Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Add product | Enter or select a product | Adds stock-based copies or increases existing product by one | Both | Draft only |
| Give barcode | Choose when product has none | Assigns scannable in-store barcode; “[product] now has barcode [barcode]. It scans at billing.” | Both | Product barcode |
| Remove; Clear the list | Choose action | Discards selected product or all planned labels | Both / no confirmation | Draft only |
| Change options | Select paper and content choices | Refreshes quantity and preview | Both | Draft only |
| Print labels | Ctrl+P or choose action | Opens printer chooser after checking number of copies | Both | Sends label output after printer confirmation |

#### Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Scan or type a product to add its labels | Text | Blank | Product name or barcode | Add selected result or exact barcode |
| Labels | Nonnegative whole number per product | Stock quantity, minimum 1 on first add | Effective values 0–500. Invalid input gives zero. Values greater than 500 are limited to 500 | Ordinary field navigation |
| Paper | Choice | A4 sheet · 24 labels (70 × 37 mm) | A4 sheets for 24, 40, 65 labels; 50 × 25 mm and 38 × 25 mm roll | Standard choice navigation |
| Shop name, Product name, Price, Barcode | Independent choices | All on | Any can be disabled | Standard choice activation |

#### States

“No labels yet” explains scanning or searching and stock-based quantity. Empty or all-zero quantities can show “Add products and the number of labels first.” Missing barcode warns “Some products have no barcode; their labels print without one (use “Give barcode”).” Unknown product shows “No product matches “[search]”.” Works offline. Successful print submission shows “[count] label(s) sent to [printer].”

#### Keyboard

Focus starts in the search field. Enter adds the highlighted product or exact barcode. Up/Down choose suggestions. Esc clears search. Ctrl+P starts printing. Tab moves through available actions. No special Delete binding was found.

#### Rules touched

An initial selection with 12 units suggests 12 copies; adding the same product again gives 13. Quantities above 500 per product count as 500. See [Business rules](#business-rules).

#### Edge cases

1. A zero-stock product starts at one label.
2. Missing barcode can be assigned and printed in the same session.
3. A missing barcode can also be intentionally omitted.
4. Repeated add increments copies by one.
5. All-zero copies still leave products in the draft but block Print.
6. When no planned copies exist the preview uses “Royal Canin Kitten 2 kg” as sample data.

#### Open questions

UNKNOWN: Printer behavior, barcode readability across media, and timing with consecutive scans were not tested.

### Labels product matches

- Type: popup menu
- Purpose: Choose a matching product for Labels.
- Used by: Owner and Cashier.
- How to reach it: Type or scan in Scan or type a product to add its labels on Labels.
- Where the user goes next: Choosing a product returns to the Labels workflow.
- How often used: daily (workflow estimate).
- Priority for the user: important.

#### Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Suggestions | Matching products | List, at most 20 | Kitten Food 2 kg | Catalogue name or barcode search | Empty field or no matches |
| Match facts | current catalogue price | Product data | Kitten Food 2 kg | Catalogue | No matching entries |

#### Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Pick result | Up/Down choose a match, Enter adds it, and Esc clears search. Pointer selection adds the chosen product. | Uses the product in Labels | Both | Does not itself save a bill or delivery |

#### Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Scan or type a product to add its labels | Text, optional | Blank | Name or barcode | Submit search or pick result depending on screen |

#### States

No list for a blank search. Unknown submission shows “No product matches “[search]”.” Works offline using shop records.

#### Keyboard

Up/Down choose a match, Enter adds it, and Esc clears search. Pointer selection adds the chosen product.

#### Rules touched

An exact barcode and better name matches rank ahead of weaker matches. Suggestion limits are per search. See [Business rules](#business-rules).

#### Edge cases

1. Blank search hides suggestions.
2. Exact barcode can resolve even if no suggestion is ready.
3. Results exclude switched-off products in the standard catalogue search.
4. Repeat selection increases label copies.
5. The eventual label price uses the billing default when available.

#### Open questions

None identified in source.

### Print labels — choose printer

- Type: dialog
- Purpose: Choose the printer and submit the prepared label job.
- Used by: Owner and Cashier.
- How to reach it: Choose Print labels or Ctrl+P in Labels when the effective copy count is above zero.
- Where the user goes next: Confirm to produce Labels print output, or cancel back to Labels.
- How often used: occasional (workflow estimate).
- Priority for the user: critical.

#### Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Printer | System printer choices and preferences | System-provided | Sticker printer | Printers available to the operating system | No installed device |

#### Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Print | System action | Sends prepared labels | This is the confirmation / both | Label print job |
| Cancel | System action | Returns to Labels | Both | Nothing |

#### Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Printer and preferences | System choices | System default | Labels sends all prepared pages; page range selection is disabled | System behavior |

#### States

The chooser requires no internet for a local printer. Success text identifies the number of labels and the chosen printer. A print error is handled by the app. An app success message reports submission only.

#### Keyboard

The operating system supplies keyboard behavior. Actual printer preferences and keyboard traversal were not exercised.

#### Rules touched

Paper type comes from Labels and the selected device needs the corresponding media. This action prints all effective copies. See [Business rules](#business-rules).

#### Edge cases

1. Zero copies prevent opening the chooser.
2. Cancel leaves the draft available.
3. System choices depend on installed devices.
4. Missing barcode can yield a warning without preventing the chooser.
5. Multiple sheets or roll labels are submitted as one job.

#### Open questions

UNKNOWN: System chooser wording, initial focus, default printer and behavior without installed printers depend on equipment and were not run.

### VetPOS labels

- Type: print output
- Purpose: Produce label copies for stock and scanning.
- Used by: Owner and Cashier.
- How to reach it: Confirm printing in the system printer chooser opened from Labels.
- Where the user goes next: Use the printed labels on products. Return to Labels to change the next print job.
- How often used: occasional (workflow estimate).
- Priority for the user: important.

#### Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Shop name | Optional business name | Text | City Vet Shop | Shop settings | Field disabled or value blank |
| Product name | Optional catalogue name | Text | Kitten Food 2 kg | Selected product | Field disabled |
| Price | Optional selling price | Rs | Rs 5,450.00 | Current default price from billing or catalogue fallback | Field disabled |
| Barcode | Optional barcode and its human-readable value | Code and text | 2000000000015 | Product primary barcode | Disabled or blank; plain text fallback where encoding fails |
| Media | Format and capacity | Dimensions and copy count | A4 and 24 stickers | Chosen Paper value | Never |

#### Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Review and print | Labels, then confirm printer | Produces the prepared labels | Both | Printed label job |

#### Things the user can enter

Inputs are chosen in Labels. No additional entry on the output.

#### States

A4 offers 24 labels at 70 × 37 mm each, 40 at 52.5 × 29.7 mm, or 65 at 38.1 × 21.2 mm. Roll media carries one 50 × 25 mm or 38 × 25 mm label per page. Barcode may be missing while the other enabled fields still print. If all content fields are disabled, configured copies can still be sent.

#### Keyboard

None on the output. Ctrl+P opens its printer step from Labels.

#### Rules touched

For 25 labels using 24-per-sheet media, two sheets are sent. Products are emitted in draft order with their requested copies. See [Business rules](#business-rules).

#### Edge cases

1. Blank shop name is omitted.
2. Product without barcode can still have a price label.
3. Unencodable barcode can fall back to its text.
4. Long product names may appear abbreviated in the output.
5. Copy counts above one page use more pages.

#### Open questions

UNKNOWN: Physical alignment and readability for specific printer and stock combinations were not tested.

### Reports

- Type: screen
- Purpose: Review sales, stock, changes and saved bills, and export current report data.
- Used by: Owner and Cashier.
- How to reach it: Reports navigation or Ctrl+4. Home, notifications, app search and assistant links can open particular report choices. Open a past bill from Billing to reach Bills.
- Where the user goes next: Search products in Today or Sales, select a bill to review or reprint, request a void, or export to a file.
- How often used: daily (workflow estimate).
- Priority for the user: important.

#### Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Today: Today's sales | Sales, bill count, average bill, discounts, void count, payment and cashier subtotals, best-selling products | Rs, counts | Rs 5,450.00 from 3 bills | Completed bills for current shop date, up to 10 products by sales, voids counted separately | Product filter replaces average and breakdowns with units and periods; profit and margin are Owner-only |
| Sales | Sales total, bills, average bill or units and stock for the selected product, discounts, void count, comparative percentage and previous sales when available | Rs, count, percentage | 20% higher than previous day | Selected period, optional product, comparable prior range | Profit Owner-only; trend absent when both periods have zero sales |
| Sales by period | Hour, day, or month with value and details of bills, units, sales, discounts and profit when allowed | Period, count, Rs | 2 bills, 3 units, Rs 2,300.00 | Saved completed sales for selected dates and product | In an hourly detail list, periods with no bills are omitted; profit Owner-only |
| Profit | Sales, average bill, discounts, profit, margin, void count, payment and cashier breakdown, product units, sales, profit and margin | Rs, integer, percentage | Rs 500.00 profit, 25% margin | Sales, attributed cost and discounts | Owner only |
| Stock value | Number of active products, total units, total value at selling price and Owner's value at cost; active product name, category, qty, values | Text, count, Rs | 12 units at Rs 800.00 each | Catalogue and stock | Cost is Owner-only |
| Low stock & expiry | Counts of low and out-of-stock products; quantities already expired and expiring within 60 days; low records by product, category, quantity and reorder threshold; expiry records by product, batch, units and expiry date | Count and date | 4 units, batch LOT-92, expiry 30 Jun 2027 | Active-product inventory and dated batches | Each list has a separate empty state |
| Discounts & prices | Counts of changes, discounts and voids; event time, action, operator and details | Count and text | Item discount requested by cashier | Logged price changes, discounts, voids and related changes | No matching events |
| Activity log | Event, sign-in and wrong-PIN counts, and time, action, operator and details per entry | Count and text | Signed in · Kasun | Activity records | Owner only |
| Bills list | Number, date/time, cashier, payment methods, total and any Voided status | Number, date/time, text, Rs | #112 · Cash + Bank | Historical bill snapshot and payment records | No bills match the active date or number |
| Selected bill | Number, time, cashier, void status and reason; product, quantity, unit price, gross, prior price if changed, item discount if positive; subtotal, discounts, total, payment methods, references and tendered amounts, change if positive | Number, date/time, text, Rs | 2 × Rs 500.00, total Rs 1,000.00 | Selected saved bill and historical line and payment snapshots | No bill chosen |

#### Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Switch report | Choose Today, Sales, Profit, Bills, Stock value, Low stock & expiry, Discounts & prices or Activity log | Reloads requested report | Profit and Activity log Owner-only | Nothing |
| Set dates | Choose period, Before/After, or From/to dates and presets as offered | Recalculates values and shown records | Both where report available | Nothing |
| Find product sales | Type name or scan, choose suggestion or Enter for first lookup | Applies one product in Today or Sales; All products clears it | Both | Nothing |
| Open a product from a sales overview | Select product in overview | Opens that product's sales breakdown in Today or Sales | Both where report available | Nothing |
| Find and view a bill | Enter a number or date range; select a match | Shows bill information and available actions | Both | Nothing |
| Reprint | Choose Reprint on selected bill | “Bill #[number] sent to the printer.” or “No receipt printer is set up (Settings → Printer).” | Both | Receipt print job when configured |
| Void bill | Choose on a completed bill | Opens reason then Owner approval for Cashier | Owner or Owner PIN | Sale status and restored stock after confirmation |
| Export PDF or Export Excel | Choose action, then system file dialog | Saves and attempts to open output | Unavailable while the report is loading | Exported file |
| Try again | Choose after report load error | Refreshes report | Both where report available | Nothing |

#### Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Report choice | Choice | Today at session/view creation | Eight choices; role restrictions above | Standard choice navigation |
| Sales period | Choice | Day | Day, Week, Month, Year, Pick dates | Standard choice activation |
| From / to | Date | Today at view creation | Date-enabled reports; changing one date beyond the other moves its counterpart. Presets include Today, Yesterday, This week, This month, Last month | Standard date entry |
| Find product sales | Text, optional | Blank | Product name or barcode; includes switched-off products | Enter picks first result |
| Find bill | Text, optional | Blank | Exact bill number, optional #; numeric search ignores date range | Live updates |
| Activity search | Text, optional | Blank at first | Free text in activity report | Live updates |

#### States

Loading uses “Working out the report…”. Failure says “The report could not load” with “The report could not be loaded. Try refreshing.” and “Try again”. No sales says “No sales in this period” and gives period- or product-specific guidance. “Nothing is low”, “Nothing expires soon”, “No changes in this period”, “No bills” and “Choose a bill” cover other empty states. Stock value has no dedicated empty-state message. Profit, cost values and Activity log are restricted as indicated. Reports work offline; saving a file requires a writable location and opening it requires an associated app. Bills normally show newest records first with a limit of 200, and the list has no paging action. Changes and Activity show up to 5,000 newest events. Stock sorts by name. Expiry entries sort by date and product name.

#### Keyboard

Ctrl+4 opens Reports. Enter in Find product sales chooses the first match. Tab enters the available choices and controls. Standard list selection applies to bills and product overview. No dedicated export or Delete shortcut was found. A scanner feeds the focused search field.

#### Rules touched

Today uses the shop date. Monday begins a week. For preset periods, the end of the current period is limited to today. An exact numeric bill search ignores dates. Voided bills are excluded from sales totals. For example Rs 2,000 minus Rs 1,200 attributable cost is Rs 800 profit before other applicable sales adjustments. See [Business rules](#business-rules).

#### Edge cases

1. Zero completed bills results in zero sales and empty breakdowns.
2. Typing #112 can find an older bill outside the chosen period.
3. A voided bill stays visible and can be reprinted; Void is unavailable.
4. Previously sold, switched-off products can still be selected for sales reporting.
5. A Cashier cannot open Owner report choices through normal navigation.
6. A report can be exported when it has no records.
7. Opening an export can fail after the file was already saved.

#### Open questions

CONFLICT: The stock report binds expired quantity but reserves zero space for it, and Stock value export omits it. Use Low stock & expiry for explicit expired counts. UNKNOWN: Windows behavior for keyboard-only selection and switching periods was not exercised.

### Report product matches

- Type: popup menu
- Purpose: Choose a matching product for Reports.
- Used by: Owner and Cashier.
- How to reach it: Type or scan in Find product sales on Reports.
- Where the user goes next: Choosing a product returns to the Reports workflow.
- How often used: daily (workflow estimate).
- Priority for the user: important.

#### Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Suggestions | Matching products | List, at most 8 | Kitten Food 2 kg | Catalogue name or barcode search | Empty field or no matches |
| Match facts | stock quantity | Product data | Kitten Food 2 kg | Catalogue | No matching entries |

#### Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Pick result | Choose a suggestion to filter the report, or press Enter in search to run a first-match lookup. Clear the search to dismiss suggestions. | Uses the product in Reports | Both | Does not itself save a bill or delivery |

#### Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Find product sales | Text, optional | Blank | Name or barcode | Submit search or pick result depending on screen |

#### States

No list for a blank search. No results says “No products match. Try another name or barcode.” Works offline using shop records.

#### Keyboard

Choose a suggestion to filter the report, or press Enter in search to run a first-match lookup. Clear the search to dismiss suggestions.

#### Rules touched

An exact barcode and better name matches rank ahead of weaker matches. Suggestion limits are per search. See [Business rules](#business-rules).

#### Edge cases

1. Empty text returns no suggestions.
2. Inactive products are included.
3. Up to eight suggestions are supplied.
4. A search made obsolete by newer text is ignored.
5. Today and Sales retain their own selected product filters.

#### Open questions

None identified in source.

### Void bill #[number]?

- Type: dialog
- Purpose: Record a reason for undoing a completed bill and warn that money must be returned to the customer.
- Used by: Owner and Cashier.
- How to reach it: Select a Completed bill in Reports → Bills, then choose Void bill.
- Where the user goes next: Submission by a Cashier opens Owner approval. For an Owner it proceeds directly to void the bill.
- How often used: rare (workflow estimate).
- Priority for the user: critical.

#### Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Bill number and amount | Sale targeted for reversal | Number and Rs | Bill #112 · Rs 1,000.00 | Selected bill | Never |
| Consequence | Retains the bill marked VOIDED, restores its items to stock and tells the user to give the money back | Text | “Give the money back to the customer.” | Void workflow | Never |

#### Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Void bill | Enter or choose action | Validates reason; approval or void follows | This is a confirmation / both, with Owner approval for Cashier | Void status, reason and inventory changes only on completed void |
| Cancel | Esc or Cancel | Same bill remains selected | Both | Nothing |

#### Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Reason | Text, required | Blank | Minimum three characters. “Write why (e.g. "customer returned all items").” | Void bill |

#### States

Works offline. Success says “Bill #[number] voided. Stock is back.” An already voided or missing bill returns an error. Cancelling approval also leaves the bill unvoided.

#### Keyboard

Tab and Shift+Tab stay within the dialog. Enter submits from an input; Esc cancels. Space can activate a focused action. No separate scanner routing was found. Focus starts on Reason.

#### Rules touched

Void returns sold inventory to its batches where recorded and retains the historical bill as Voided. For example, two units originally sold add two units back. Any cash refund is handled by the cashier. See [Business rules](#business-rules).

#### Edge cases

1. Empty and two-character reasons fail.
2. The void action is unavailable for a bill already marked Voided.
3. A Cashier who cancels PIN entry never voids the bill.
4. A concurrent void is rejected.
5. Reprint remains available after reversal.

#### Open questions

None identified in source.

### Owner approval — void bill

- Type: dialog
- Purpose: Authorize a Cashier's bill void using an Owner PIN.
- Used by: Cashier initiates; an Owner authorizes.
- How to reach it: Submit the reason in the void confirmation while signed in as a Cashier.
- Where the user goes next: Correct PIN proceeds to the void. Cancel or wrong PIN returns to the selected bill without voiding.
- How often used: rare (workflow estimate).
- Priority for the user: critical.

#### Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Purpose | Explains the requirement for this action | Text | “Voiding a bill needs the owner's PIN.” | Void workflow | Never |
| Owner PIN | Masked value | Secret text | 4-digit PIN | Owner input | Blank at first |

#### Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Approve | Enter or choose action | Checks the submitted PIN against active owners | Owner PIN / Cashier workflow | Approval identity is recorded on successful void |
| Cancel | Esc or Cancel | Aborts void | Cashier workflow | Nothing |

#### Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Owner PIN | Secret text, required | Blank | At least four characters in the dialog; hint says “Type the 4–8 digit PIN.” | Approve |

#### States

Works offline. Error for a wrong Owner PIN is “Wrong owner PIN.” An Owner signed in directly bypasses this dialog. The PIN is not displayed in plain text.

#### Keyboard

Tab and Shift+Tab stay within the dialog. Enter submits from an input; Esc cancels. Space can activate a focused action. No separate scanner routing was found. Focus starts on the PIN input.

#### Rules touched

A Cashier account PIN alone cannot approve a void even if it is valid for sign-in. See [Business rules](#business-rules).

#### Edge cases

1. Short PIN is rejected within the dialog.
2. Wrong Owner PIN causes an error after submission.
3. Cancel preserves the sale.
4. Active matching Owner authorizes the sale reversal.
5. An Owner does not need a second approver.

#### Open questions

None identified in source.

### Reports — save exported report

- Type: dialog
- Purpose: Choose the filename and destination for a report export.
- Used by: Owner and Cashier.
- How to reach it: Choose Export PDF or Export Excel for the active report.
- Where the user goes next: Confirm to create and open the chosen output. Cancel returns to Reports.
- How often used: occasional (workflow estimate).
- Priority for the user: important.

#### Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Name | Proposed output filename | Text, report name plus ISO date or range | Stock-on-hand-2026-12-02 | Active report and dates | Never |
| File type | Export format | Choice supplied by app | PDF file or Excel file | Chosen export action | Never |

#### Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Save | System action | Writes export, says “Saved [filename]”, and attempts to open it | Format chosen in Reports; system destination confirmation | Report file |
| Cancel | System action | Closes the save dialog | Both | Nothing |

#### Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| File name and destination | File path, required | Suggested report name and dates, with chosen file type | Must be writable; native file dialog rules apply | System behavior |

#### States

Local export works offline. File write or opening errors are surfaced through general app error handling. The data available for export follows the report's role restrictions.

#### Keyboard

Keyboard behavior comes from the operating system. No export shortcut was found in Reports.

#### Rules touched

The output uses the active report data, filter and report selection at the moment export is chosen. See [Business rules](#business-rules).

#### Edge cases

1. Cancel creates no file.
2. Empty report can be exported.
3. Unavailable location can prevent writing.
4. No associated app can prevent opening a saved file.
5. Cashier export excludes protected profit and cost values.

#### Open questions

UNKNOWN: Exact system wording for name collisions and confirmation, default path, and associated app behavior were not tested.

### Export PDF — report

- Type: print output
- Purpose: Save an A4 printable copy of the chosen report.
- Used by: Owner and Cashier.
- How to reach it: Choose Export PDF in Reports and confirm the save location.
- Where the user goes next: Use the opened file or return to Reports for another export.
- How often used: occasional (workflow estimate).
- Priority for the user: important.

#### Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Shop and report | Business name, report title and period or as-of timestamp | Text and date | City Vet Shop · Stock on hand | Shop settings and active report | Shop name can be blank |
| Summary | Report totals and counts | Text, integer or Rs | Sales Rs 5,450.00 | Active report | Bills export has no summary |
| Report details | Report-specific entries | Text, integer, date, Rs or percentage | Bill #112 · Cash · Rs 1,000.00 | Active report and current filters | Empty report |
| Format-specific information | Print timestamp, maximum six summary values, A4 pagination and page count | Varies | As exported | Export rules | Varies |

#### Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Save and use report | Confirm file location; use an associated application after export | Creates local output and attempts to open it | Role controls report contents | Export file |

#### Things the user can enter

No new input in the output. The report and file location are chosen beforehand.

#### States

An empty report says “No data for this period.” VetPOS creates a printable file for the report; printing proceeds from the application that opens it. General app errors cover saving or opening the file. Export requires no network for a local destination.

#### Keyboard

After saving, keyboard operation belongs to the application opening the output.

#### Rules touched

Today exports payment and cashier subtotals plus products, unless one product is selected; that view and Sales output period, bills, units, sales, discounts and Owner profit. Profit outputs products, units, sales, cost, profit and margin. Stock value outputs product, category, quantity and values with cost restricted to Owner. Low stock & expiry outputs product, category, reorder point, quantity and status or date. Bills outputs number, time, cashier, payment summary, units, total and status. Changes and Activity output when, what, who and details. See [Business rules](#business-rules).

#### Edge cases

1. Empty report has a text message.
2. Long reports paginate.
3. Bills export has no summary values.
4. Cashier output omits profit and cost.
5. File can save successfully even if no associated viewer can open it.

#### Open questions

UNKNOWN: Opening the exported file with installed system applications was not exercised.

### Export Excel — report

- Type: export output
- Purpose: Save the selected report in a spreadsheet for further review.
- Used by: Owner and Cashier.
- How to reach it: Choose Export Excel in Reports and confirm the save location.
- Where the user goes next: Use the opened file or return to Reports for another export.
- How often used: occasional (workflow estimate).
- Priority for the user: important.

#### Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Shop and report | Business name, report title and period or as-of timestamp | Text and date | City Vet Shop · Stock on hand | Shop settings and active report | Shop name can be blank |
| Summary | Report totals and counts | Text, integer or Rs | Sales Rs 5,450.00 | Active report | Bills export has no summary |
| Report details | Report-specific entries | Text, integer, date, Rs or percentage | Bill #112 · Cash · Rs 1,000.00 | Active report and current filters | Empty report |
| Format-specific information | All available summary values and filters for populated detail data; many counts and amounts are written as numbers | Varies | As exported | Export rules | Varies |

#### Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Save and use report | Confirm file location; use an associated application after export | Creates local output and attempts to open it | Role controls report contents | Export file |

#### Things the user can enter

No new input in the output. The report and file location are chosen beforehand.

#### States

A report without entries can still be saved. Date-like values containing a slash and nonnumeric values are preserved as text. General app errors cover saving or opening the file. Export requires no network for a local destination.

#### Keyboard

After saving, keyboard operation belongs to the application opening the output.

#### Rules touched

Today exports payment and cashier subtotals plus products, unless one product is selected; that view and Sales output period, bills, units, sales, discounts and Owner profit. Profit outputs products, units, sales, cost, profit and margin. Stock value outputs product, category, quantity and values with cost restricted to Owner. Low stock & expiry outputs product, category, reorder point, quantity and status or date. Bills outputs number, time, cashier, payment summary, units, total and status. Changes and Activity output when, what, who and details. See [Business rules](#business-rules).

#### Edge cases

1. Zero-detail report still shows the title and period.
2. Numerical sales and totals can be summed in compatible spreadsheet software.
3. An output with records supports filtering.
4. Cashier output excludes protected values.
5. Some identifier-like all-numeric strings can become numbers.

#### Open questions

UNKNOWN: Opening the exported file with installed system applications was not exercised.

### Bill editor

- Type: screen
- Purpose: Maintain the receipt design and verify what customers will receive.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Choose Bill editor or press Ctrl+5. An owner can also follow the AI Assistant’s Bill editor action.
- Where the user goes next: Go to another signed-in screen, review a proposal, open a file chooser, or open saved versions.
- How often used: Occasional (workflow estimate)
- Priority for the user: Important

#### Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Current design | Saved state and ordered list of receipt components, including selected, excluded and locked entries | Saved or Not saved; Items; Total | From saved design or edits in the current session |
| Receipt preview | Rendered test receipt, estimated paper use and optional printer text | About 17 cm of paper; 80 or 58 mm | Uses sample data initially; My latest bill uses the latest eligible bill or falls back to sample |
| Check | Errors, warnings and tips with applicable fixes | The receipt does not show the items bought. | Recomputed for each design or pending AI proposal |
| Recovery | Previous unsaved design and recovery actions | You have unsaved receipt changes from an earlier session. | When a differing saved draft is found |
| Design with AI | Sample requests, conversation and change summary | AI preview ready | When asking the receipt helper; see its own brief |

#### Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Save | Ctrl+S or Save | Validates and saves receipt, shared shop details and applicable printer settings; deleted recovery copy on success |
| Edit receipt components | Add, select, move, duplicate, lock, rename, change printing conditions, exclude/include or remove | Updates the working design; confirmation is absent for ordinary edits |
| Undo or redo | Ctrl+Z or Ctrl+Y | Steps through current receipt-design history |
| Choose template or Reset Classic | Template selection or Reset Classic | Replaces the working design after confirmation |
| Restore a version or draft | Versions or Restore unsaved changes | Restores a working design; Save keeps it for receipts; Discard deletes the available draft |
| Save as template, Import or Export | Named actions | Reuse the design or transfer a design file |
| Preview or test print | My latest bill, Printer view, Test print | Changes preview source or representation; Test print calls Save first, then requests a sample print |
| Save paper | Named action | Removes eligible empty spacers and consecutive dividers, changes eligible item formatting, preserves Items and Total |
| Choose or remove shop logo | Choose picture or Remove | Saves shared logo immediately; removing it is separate from design Save |

#### Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Shop name, address, phone, email | Text, existing shop details | Name required; all values trimmed on save | Enter the shop name. |
| Receipt options | Two receipt messages, two exposed paper feed allowances, paper width, copy count, automatic cut, drawer on cash, COPY mark | Defaults from saved receipt/printer options; copies clamped to 1–3 on save | Ctrl+S saves |
| Component options | Depends on selected component; see Settings reference | Thirteen component types; reusable fields available for text | Changes affect preview |
| Preview options | Sample or latest bill; printer text on/off; magnification | Display defaults to sample; magnification range 75–250% | Ctrl plus or minus adjusts |
| AI request | Free text; starts blank | Nonblank to ask; pending proposal separately approved | Enter asks; Shift+Enter does not submit |

#### States

Starts with saved design or Classic on first use. Empty or damaged saved content offers Restore default design, Add items and Add total. Warnings and tips may offer one-step fixes. Offline manual editing works; the connected assistant can fail independently. Invalid required components block Save and Test print.

#### Keyboard

Ctrl+5 opens it. Ctrl+S saves; Ctrl+Z/Ctrl+Y undo and redo; Ctrl+D duplicates; Alt+Up/Down moves; Ctrl plus/minus changes preview magnification. Escape clears component selection outside a choice control; Delete removes a selected unlocked component outside text entry. Initial selection is the first component if there is no retained selection. No editor scanner handler was found.

#### Rules touched

See [Receipt settings](../09_SETTINGS.md#receipt-design), [Printing and hardware](#printing-and-hardware), and [Business rules](#business-rules).

#### Edge cases

- No sales yet → sample preview and “There is no bill yet; showing a sample.”
- Final required component removed or excluded → validation fails.
- Template unwanted → decline; accepted change is undoable.
- Locked component → cannot move or remove it through the normal commands.
- No configured printer → “Set up the printer first (Settings → Printer).”
- Empty imported design → may remain in editor with warning, but Save is blocked.
- Exiting with a pending AI proposal suppresses the draft autosave.

#### Open questions

CONFLICT: The checker flags an empty QR code as an Error, but the Save and Test print gate only checks for known component types and visible Items and Total. CONFLICT: draft/history snapshots hold the receipt design, with no restoration of unsaved shop or printer options. UNKNOWN: printer-specific output, exact undo behavior for printer settings, and keyboard traversal on Windows.

### Design with AI

- Type: screen
- Purpose: Describe a receipt change and review it before using it.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Open Bill editor and choose Design with AI. Select a sample request or type one.
- Where the user goes next: Apply to the current design or Discard; Save in Bill editor to use an applied design for future receipts.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

#### Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Request and reply history | Recent interactions for this editor session | Make the total more prominent | Includes service feedback |
| Proposal | Candidate design and reported changes | AI preview ready | Only after a successful request with changes |
| Sample requests | Ready-to-send examples | Save paper | Provided by the editor |

#### Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Ask | Enter or send action; choose an example | Checks availability, sends the current design and request, checks the proposal, then previews it |
| Apply | Apply | Validates the candidate again, snapshots and updates the working design; Save is a separate step |
| Discard | Discard | Removes the proposal and renders the working design again |

#### Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Request | Text, blank | Nonblank; no explicit maximum found for this editor request | Enter submits; Shift+Enter permits another line. |

#### States

May show ready, busy, disabled, network/service error, invalid proposal or preview available. Manual editing and checkout remain available if the service fails.

#### Keyboard

Enter sends from the request field. Shift+Enter does not submit. Ctrl+5 opens Bill editor; no dedicated global shortcut for this helper or scanner interception was found.

#### Rules touched

See [AI features](#ai-features).

#### Edge cases

- AI off before request → blocked.
- Empty proposed receipt → rejected.
- Missing Items or Total → rejected.
- Advice without a design change → reply only.
- Discard → restores working preview.
- Apply without Save → future receipts still use saved design.

#### Open questions

CONFLICT: Apply revalidates required content but does not reread the AI enabled setting for an already staged proposal. UNKNOWN: the selected provider’s actual response to any particular request.

### Reset to Classic?

- Type: dialog
- Purpose: Confirm replacing the working receipt with the built-in design.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Bill editor → Reset Classic.
- Where the user goes next: Returns to the initiating screen unless continuation is stated.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

#### Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Explanation | Consequence and reversal | You can undo with Ctrl+Z. | Always |

#### Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Reset to Classic | Confirm | Loads Classic in the editor; Undo remains available. |
| Cancel | Cancel | Keeps the working design. |

#### Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Decision | Confirmation choice | Confirmation required to replace design | Use the named action. |

#### States

Confirmation available offline. No changes have been saved at confirmation time.

#### Keyboard

No dedicated shortcut beyond normal dialog navigation. Tab moves between available actions; Escape or Cancel may dismiss the dialog. Scanner input has no dedicated handling here.

#### Rules touched

See [Business rules](#business-rules) and [Settings](#settings).

#### Edge cases

- Cancel leaves edits as-is.
- Reset replaces the working design.
- Ctrl+Z restores the prior design.
- Saving subsequently changes future receipts.
- A prior design missing required pieces can be recovered this way.

#### Open questions

UNKNOWN: keyboard focus order and native dialog text were not verified on Windows.

### Use the selected design?

- Type: dialog
- Purpose: Confirm using a named receipt template.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Choose a built-in or saved template in Bill editor.
- Where the user goes next: Returns to the initiating screen unless continuation is stated.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

#### Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Template name | Included in confirmation question | Use the Classic design? | Changes with selection |

#### Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Use design | Confirm | Loads the selected template; Undo available. |
| Cancel | Cancel | Keeps the working design. |

#### Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Decision | Confirmation choice | Confirmation required to load | Use design confirms. |

#### States

Available offline. A missing custom template cannot be loaded.

#### Keyboard

No dedicated shortcut beyond normal dialog navigation. Tab moves between available actions; Escape or Cancel may dismiss the dialog. Scanner input has no dedicated handling here.

#### Rules touched

See [Business rules](#business-rules) and [Settings](#settings).

#### Edge cases

- Classic can be accepted.
- Declining keeps current edits.
- Custom names appear in the question.
- An accepted change is undoable.
- Save is separate from choosing.

#### Open questions

UNKNOWN: keyboard focus order and native dialog text were not verified on Windows.

### Save design as template

- Type: dialog
- Purpose: Save a reusable copy of a valid receipt design.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Bill editor → Save as template.
- Where the user goes next: Returns to the initiating screen unless continuation is stated.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

#### Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Instruction | Reason for naming | Give this template a short name so you can reuse it later. | Always |

#### Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Save template | Confirm | Saves a reusable named template; can replace a matching name. |
| Cancel | Cancel | Leaves templates alone. |

#### Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Template name | Text, blank | Required and trimmed, with no documented length limit | Use Save template. |

#### States

An invalid working design fails before opening the dialog. Save failure produces “Could not save template: {reason}”.

#### Keyboard

No dedicated shortcut beyond normal dialog navigation. Tab moves between available actions; Escape or Cancel may dismiss the dialog. Scanner input has no dedicated handling here.

#### Rules touched

See [Business rules](#business-rules) and [Settings](#settings).

#### Edge cases

- Invalid receipt blocks opening.
- Blank name shows “Enter a template name.”
- Existing matching name can be replaced.
- Saved template can be reused offline.
- Cancelling preserves the working receipt.

#### Open questions

UNKNOWN: keyboard focus order and native dialog text were not verified on Windows.

### Import receipt design

- Type: dialog
- Purpose: Choose a file containing a receipt design.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Bill editor → Import.
- Where the user goes next: Returns to the initiating screen unless continuation is stated.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

#### Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| File picker | Available receipt-design files | VetPOS receipt design | Provided by the operating system |

#### Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Open | Choose one file | Loads chosen content into editor; Save is separate. |
| Cancel | Cancel | Keeps current work. |

#### Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Source file | Existing receipt-design file | Required to import | Open accepts a selected file. |

#### States

Unavailable files or unusable content can produce “That file is not a valid receipt design.” An imported invalid design may produce “Imported with warning: {reason}”.

#### Keyboard

No dedicated shortcut beyond normal dialog navigation. Tab moves between available actions; Escape or Cancel may dismiss the dialog. Scanner input has no dedicated handling here.

#### Rules touched

See [Business rules](#business-rules) and [Settings](#settings).

#### Edge cases

- Cancel keeps current design.
- Valid import becomes an edit.
- A readable empty design may be imported for recovery.
- Required components must still be added before saving.
- Original design can be returned through Undo.

#### Open questions

UNKNOWN: keyboard focus order and native dialog text were not verified on Windows.

### Export receipt design

- Type: dialog
- Purpose: Choose a location for a copy of the working design.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Bill editor → Export.
- Where the user goes next: Returns to the initiating screen unless continuation is stated.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

#### Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Destination file | Operating system save location | VetPOS receipt design | Provided by the operating system |

#### Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Save | Choose destination | Writes current design, then shows “Receipt design exported.” |
| Cancel | Cancel | Returns without exporting. |

#### Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Destination | File name and location | Required to export | Save confirms. |

#### States

Export works offline. The export path does not run the normal Save validation first.

#### Keyboard

No dedicated shortcut beyond normal dialog navigation. Tab moves between available actions; Escape or Cancel may dismiss the dialog. Scanner input has no dedicated handling here.

#### Rules touched

See [Business rules](#business-rules) and [Settings](#settings).

#### Edge cases

- Existing destination may require an operating system prompt.
- Cancelling creates no export.
- An invalid working design can be exported.
- Pending proposal is separate from the working design.
- Export leaves the saved receipt unchanged.

#### Open questions

UNKNOWN: keyboard focus order and native dialog text were not verified on Windows.

### Saved receipt versions

- Type: dialog
- Purpose: Pick a past receipt design to restore into the editor.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Bill editor → Versions.
- Where the user goes next: Returns to the initiating screen unless continuation is stated.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

#### Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Version choices | Date/time and change description for a snapshot | Before save; AI: {summary} | Up to 30 saved snapshots |

#### Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Select version | Choose a listed version | Loads it into the editor; Save is separate. |
| Cancel | Cancel | Keeps current work. |

#### Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Version | One saved snapshot | Required to restore | Choose to continue. |

#### States

If there are no saved versions the app reports “No saved versions yet. Versions are saved automatically when you save or apply changes.” without opening the choices.

#### Keyboard

No dedicated shortcut beyond normal dialog navigation. Tab moves between available actions; Escape or Cancel may dismiss the dialog. Scanner input has no dedicated handling here.

#### Rules touched

See [Business rules](#business-rules) and [Settings](#settings).

#### Edge cases

- Empty history yields a message.
- Recent AI edits can have before and after records.
- Restore allows further manual editing.
- Restoring a version does not restore shared shop details.
- Previously exported files are unaffected.

#### Open questions

UNKNOWN: keyboard focus order and native dialog text were not verified on Windows.

### Choose the shop logo

- Type: dialog
- Purpose: Choose a picture that identifies the shop on receipts and in the app.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Settings → Shop & logo → Choose picture… or Bill editor → Choose picture.
- Where the user goes next: Returns to the initiating screen unless continuation is stated.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

#### Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| File choices | Supported picture files available on the computer | PNG, JPEG or BMP | Provided by the operating system |

#### Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Open | Choose an existing picture | Saves the shared logo immediately. |
| Cancel | Cancel | Leaves saved logo unchanged. |

#### Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Logo picture | Uploaded image file | Required to replace or add the logo | Open accepts the selected file. |

#### States

After saving, either entry point can report “The logo was saved but could not be shown.”

#### Keyboard

No dedicated shortcut beyond normal dialog navigation. Tab moves between available actions; Escape or Cancel may dismiss the dialog. Scanner input has no dedicated handling here.

#### Rules touched

See [Business rules](#business-rules) and [Settings](#settings).

#### Edge cases

- No existing logo → choose one.
- Cancel leaves existing logo.
- New logo replaces current shared logo.
- File that cannot be decoded produces an error or could not be shown.
- Change can affect both shop settings and receipt work without an additional Save.

#### Open questions

UNKNOWN: keyboard focus order and native dialog text were not verified on Windows.

### AI Assistant

- Type: screen
- Purpose: Ask questions about the shop and request eligible changes to review.
- Used by: Signed-in owners and cashiers. Owner-only actions require an owner.
- How to reach it: Choose AI Assistant in signed-in navigation, select it from Home, or press Ctrl+7.
- Where the user goes next: Follow a permitted destination from a reply, or navigate to another work screen.
- How often used: Occasional (workflow estimate)
- Priority for the user: Important

#### Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Conversation | User questions and replies, plus any errors | How much did we sell today? | Shared with contextual Assistant in the session |
| Suggested questions | Starting points selected by role and current work | What is running low? | When conversation is empty |
| Read sources and destinations | Data lookup names and links to relevant work screens | Looked at: get sales summary | Only when result includes them |
| Proposed changes | Exact proposed operations and their confirmation state | Create product category | Owner only, when a valid proposal is returned |
| Service and speech status | Readiness, thinking, listening, speaking or failure | AI is not ready; Thinking… | When applicable |

#### Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Ask or choose a suggestion | Enter or Ask | Sends the question, recent conversation, and available context |
| Confirm or Cancel | Named action on a proposal | An owner confirmation requests a save; cancelling leaves data unchanged |
| Confirm all changes | Named action with multiple pending proposals | Attempts pending operations individually, one at a time |
| New chat or Stop | Named action | Clears session conversation and draft question, or cancels current request |
| Speak or Read answer | Named action | Dictates a question for editing or reads the last answer aloud; can stop either operation |
| Open a destination | Choose a linked action | Opens the allowed screen, subject to role |

#### Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Question | Text, blank at first | A sent question must be nonblank and at most 8,000 characters | Enter sends; Shift+Enter adds a line. Dictation inserts text for review. |

#### States

Empty conversation offers “Start a conversation”. While awaiting response shows “Thinking…” and Stop. If unavailable, shows the reason. Owner can go to AI settings from an eligible error; cashier can ask the owner.

#### Keyboard

Ctrl+7 opens it; question field receives focus. Enter submits and Shift+Enter permits another line. Tab can reach focusable actions, but per-proposal Confirm/Cancel and Confirm all changes are not in normal tab order. Keyboard-only reachability through other methods is UNKNOWN.

#### Rules touched

See [AI features](#ai-features).

#### Edge cases

- Empty question ignored.
- Offline hosted provider fails without interfering with sales.
- Cashier cannot save a proposed shop change.
- Stop returns the question to the input if still empty.
- A failed proposal reports its own error.
- New chat clears the shared conversation.

#### Open questions

CONFLICT: one Assistant entry is requested by the testing checklist, but the full and contextual entry points both exist. UNKNOWN: live provider answers and speech operation.

### AI Assistant (current work)

- Type: dialog
- Purpose: Ask about the work already open without navigating away first.
- Used by: Signed-in owners and cashiers. Owner-only actions require an owner.
- How to reach it: Ctrl+J, global Ask AI, command search “Ask the AI assistant”, Billing → Ask AI, or Products → Add with AI for an owner.
- Where the user goes next: Close or return to the same work, or select a permitted destination; certain destinations close contextual chat.
- How often used: Occasional (workflow estimate)
- Priority for the user: Important

#### Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Active work context | Suggestion and shopping context from the current screen | Current bill total and up to 15 items | Depends on active work |
| Conversation and proposals | Same session state as the full AI Assistant | Confirm; Cancel; Confirm all changes | Applies to both entry points |
| Readiness and speech status | Service, thinking or audio feedback | Thinking… | When relevant |

#### Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Ask | Enter or send | Submits with current work context |
| Confirm changes or Cancel | Proposal’s named action | Owners confirm individually or all; Cancel rejects the proposal |
| Close | Escape or Ctrl+J; Close action or double-click outside the Assistant | Returns to the open work |
| New chat | Named action | Clears both Assistant presentations for the session |
| Speak or Read answer | Named action | Dictate for review or hear the last answer |

#### Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Question | Text, optionally seeded by entry action | Nonblank; 8,000 character limit | Enter sends; Shift+Enter adds a line. |

#### States

Empty conversation gives example questions. Missing key, AI switched off or service failure is reported separately from the active work. Closing stops speech; it does not itself clear chat.

#### Keyboard

Ctrl+J opens or closes; Escape closes from within the Assistant. The question field receives focus. Enter sends; Shift+Enter permits another line. Several actions, including suggestions, approvals, New chat and links, are absent from normal Tab navigation.

#### Rules touched

See [AI features](#ai-features).

#### Edge cases

- Products seeds “Add these products: ” without sending.
- Billing notes and customer information can accompany a question.
- Closing stops speech.
- Shared conversation survives reopening.
- Lack of internet leaves the current work usable.
- Cashier lacks owner-only destinations and approvals.

#### Open questions

UNKNOWN: physical scanner operation when this question field has focus and full keyboard reachability of approvals.

### Settings

- Type: screen
- Purpose: Manage the shop, tills, accounts and optional services.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Choose Settings, press Ctrl+6, follow a permitted AI Assistant destination, or open a backup alert.
- Where the user goes next: Use one of eight settings sections, open a chooser or confirmation, or return to another signed-in screen.
- How often used: Occasional (workflow estimate)
- Priority for the user: Important

#### Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Shop & logo | Shop identity and receipt/report contact details | Shop name, address, phone, email, logo, currency | Saved shop details and shared logo |
| Billing | Availability, receipt automation, removal confirmation and inactivity lock | Allow selling more than the stock shows; lock minutes | Saved shop billing options |
| Receipt printer | Connection mode, printer or address, paper, copies, cut and drawer | Network; port 9100; 58 mm | Connection-specific choices appear for corresponding modes |
| Users | Account identity, role, last sign-in and status | Kasun @kasun; Cashier; Switched off | Accounts returned in role then full-name order; no paging action found |
| Backups | Schedule, retention, second destination and available verified backups | Backups on this PC; daily backup on; 30 backups | Available file name, date/time and size; no search control found |
| AI assistant | Availability, provider, model and saved key hint, setup instructions and test status | Switch the assistant on; Test AI | Custom address or provider instructions when relevant |
| Appearance | Preferences and Lite mode | Auto, On, Off | Saves changes as selected |
| About, updates & uninstall | App version, data folder and current update status | Check now; Uninstall VetPOS… | Update status depends on last check and installation |

#### Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Save settings | Save in the applicable section | Saves that section and reports success; preferences in Appearance save immediately |
| Open or remove logo | Choose picture… or Remove logo | Saves/removes the shared logo immediately |
| Test print or Open cash drawer | Named action | Test print uses current printer entries; manual drawer action uses saved settings |
| Add user or Change | Named action for an account | Opens account form and reloads users after success |
| Backup now or Restore | Named action; Restore from another file… for unlisted file | Creates and verifies backup, or initiates confirmation before replacement |
| Test AI or open provider instructions | Test AI or Open | Tests selected service without saving; provider instructions may open externally |
| Open data or logs, save support package | Named actions under About | Opens operating system destinations or saves support package |
| Check now or Uninstall VetPOS… | Named actions under About | Checks updates or opens confirmation before removal |

#### Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Shop details | Text, saved shop values | Name required; other values optional | Enter the shop name. |
| Stock sale, automatic receipt and removal prompt | On/off | Defaults off/on/on | Save applies |
| Auto-lock minutes | Whole number; 0 | 0–240 | Auto-lock minutes must be a number from 0 to 240. |
| Printer options | Connection choice, printer name, address, port, paper, cut, drawer, copies | Port 1–65535 and copies 1–3 | Port must be a number from 1 to 65535.; Copies must be a number from 1 to 3. |
| Backup options | On/off, retained count, second location | 3–365 backups, optional second location | Backups to keep must be a number from 3 to 365. |
| AI provider/model/address/key | Choice and text; masked key input | Key required for hosted choices that require it; custom provider requires a model and acceptable address | Save or Test AI checks current values. |
| Preferences | Named preset and Lite mode choice | Immediate save | Choose a value. |

#### States

Shows saved configuration. Selected changes may report success or a plain-language validation message. Cashiers cannot open Settings via signed-in navigation. Local configuration and backups are available offline; connected AI and online update checks can fail separately.

#### Keyboard

Ctrl+6 opens Settings. Tab, arrows on choice fields, and normal activation keys are expected; individual sections have no explicit shortcut found. Some actions use a separate operating system chooser. No special scanner handling or specific initial focus was found.

#### Rules touched

See [Settings](#settings), [Users and permissions](#users-roles-and-permissions), and [Backups](#offline-work-updates-and-backups).

#### Edge cases

- Blank shop name → Save blocked.
- Out-of-range copy count → validation message.
- Change AI provider → current key can be replaced or cleared on Save.
- No backup files → no entries; Restore from another file remains available.
- No installed printer → no local printer to select.
- Last active owner cannot be turned off.

#### Open questions

UNKNOWN: complete keyboard traversal and selected native dialog behavior. CONFLICT: update source is loaded and has a save operation, but it is not exposed in About.

### Add a user

- Type: dialog
- Purpose: Create a cashier or owner account.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Settings → Users → Add user.
- Where the user goes next: Returns to the initiating screen unless continuation is stated.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

#### Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Instruction | Entry requirements | People sign in with their username and PIN. | Always |
| Role help | Summary of available permissions | Owner: everything. Cashier: billing, stock in, products, reports (no profit, no settings). | When Role is explained |

#### Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Add user | Confirm | Validates and saves, then shows “User saved.” |
| Cancel | Cancel | Makes no change. |

#### Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Full name | Text; entered or prefilled | Required; at most 80 trimmed characters | Enter the person’s name. |
| Username | Text; entered or prefilled | 2–40; letters, numbers, period, underscore or hyphen; unique | Validated on submission. |
| Role | Owner or Cashier; new defaults to Cashier | Required | Selected role controls permissions. |
| PIN | Masked numeric field; initially empty | Four to eight digits; required on create, optional on edit | A PIN is 4 to 8 digits. |
| Can sign in | On/off; new defaults to on | Required state | Prevents sign-in when off. |

#### States

Validation stays in the dialog, including duplicate usernames and attempts to disable the last active owner.

#### Keyboard

Full name receives focus. Tab traverses inputs, ordinary activation submits, and Escape or Cancel dismisses. No scanner-specific handling was found.

#### Rules touched

See [Business rules](#business-rules) and [Settings](#settings).

#### Edge cases

- Duplicate username is rejected.
- Invalid name or PIN is rejected.
- Cancel does not save.
- Last active owner cannot be removed from the active owner role.
- A blank replacement PIN on edit preserves the current PIN.

#### Open questions

UNKNOWN: keyboard focus order and native dialog text were not verified on Windows.

### Change {full name}

- Type: dialog
- Purpose: Change an existing account, its permissions or its sign-in access.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Settings → Users → Change on the selected account.
- Where the user goes next: Returns to the initiating screen unless continuation is stated.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

#### Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Instruction | Entry requirements | People sign in with their username and PIN. | Always |
| Role help | Summary of available permissions | Owner: everything. Cashier: billing, stock in, products, reports (no profit, no settings). | When Role is explained |

#### Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Save | Confirm | Validates and saves, then shows “User saved.” |
| Cancel | Cancel | Makes no change. |

#### Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Full name | Text; entered or prefilled | Required; at most 80 trimmed characters | Enter the person’s name. |
| Username | Text; entered or prefilled | 2–40; letters, numbers, period, underscore or hyphen; unique | Validated on submission. |
| Role | Owner or Cashier; new defaults to Cashier | Required | Selected role controls permissions. |
| PIN | Masked numeric field; initially empty | Four to eight digits; required on create, optional on edit | A PIN is 4 to 8 digits. |
| Can sign in | On/off; new defaults to on | Required state | Prevents sign-in when off. |

#### States

Validation stays in the dialog, including duplicate usernames and attempts to disable the last active owner.

#### Keyboard

Full name receives focus. Tab traverses inputs, ordinary activation submits, and Escape or Cancel dismisses. No scanner-specific handling was found.

#### Rules touched

See [Business rules](#business-rules) and [Settings](#settings).

#### Edge cases

- Duplicate username is rejected.
- Invalid name or PIN is rejected.
- Cancel does not save.
- Last active owner cannot be removed from the active owner role.
- A blank replacement PIN on edit preserves the current PIN.

#### Open questions

UNKNOWN: keyboard focus order and native dialog text were not verified on Windows.

### Choose a folder for a second copy (e.g. a USB drive)

- Type: dialog
- Purpose: Select an optional second backup destination.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Settings → Backups → Choose….
- Where the user goes next: Returns to the initiating screen unless continuation is stated.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

#### Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Folder chooser | Available destinations | USB drive or another disk | Provided by the operating system |

#### Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Select folder | Confirm | Fills the destination on the form; Save backup settings is separate. |
| Cancel | Cancel | Keeps the existing field value. |

#### Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Destination | Directory path, optional in Settings | Provide if a second copy is wanted | Confirm populates the form. |

#### States

Local chooser is available offline. An empty second destination can be saved.

#### Keyboard

No dedicated shortcut beyond normal dialog navigation. Tab moves between available actions; Escape or Cancel may dismiss the dialog. Scanner input has no dedicated handling here.

#### Rules touched

See [Business rules](#business-rules) and [Settings](#settings).

#### Edge cases

- Cancel changes nothing.
- Saving with blank disables second copy.
- Selecting does not save automatically.
- A selected removable drive may later be unavailable.
- The local backup is still the primary copy.

#### Open questions

UNKNOWN: keyboard focus order and native dialog text were not verified on Windows.

### Choose a backup to restore

- Type: dialog
- Purpose: Select a backup file that is not in the displayed list.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Settings → Backups → Restore from another file….
- Where the user goes next: Returns to the initiating screen unless continuation is stated.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

#### Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| File picker | Backup location and available files | VetPOS backup | Starts at the backups folder |

#### Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Open | Select a backup file | Continues to Restore this backup? |
| Cancel | Cancel | Stops the restore flow. |

#### Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Backup file | Existing file | Required | Open selects it; restore still requires confirmation. |

#### States

Available locally. File validity is checked by the restore operation.

#### Keyboard

No dedicated shortcut beyond normal dialog navigation. Tab moves between available actions; Escape or Cancel may dismiss the dialog. Scanner input has no dedicated handling here.

#### Rules touched

See [Business rules](#business-rules) and [Settings](#settings).

#### Edge cases

- Cancelling stops restore.
- Existing local file can be selected.
- Selecting a file alone leaves data unchanged.
- Corrupt backup can fail verification.
- Selecting a backup from another disk is possible if accessible.

#### Open questions

UNKNOWN: keyboard focus order and native dialog text were not verified on Windows.

### Restore this backup?

- Type: dialog
- Purpose: Confirm replacing current shop data with a backup.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Settings → Backups → Restore on a backup, or choose an external backup file.
- Where the user goes next: Returns to the initiating screen unless continuation is stated.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

#### Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Backup name and consequence | Selected file and replacement scope | All data is replaced with {file}. A copy of today’s data is saved first, so this can be undone. VetPOS restarts after. | Always |

#### Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Restore | Confirm | Tries to verify and replace data after making a safety copy; success opens Data restored. |
| Cancel | Cancel | Leaves current data unchanged. |

#### Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Decision | Restore or cancel | Confirmation required | Use Restore to proceed. |

#### States

Restore works locally. Failed verification or failed replacement reports an error; success prompts restart.

#### Keyboard

No dedicated shortcut beyond normal dialog navigation. Tab moves between available actions; Escape or Cancel may dismiss the dialog. Scanner input has no dedicated handling here.

#### Rules touched

See [Business rules](#business-rules) and [Settings](#settings).

#### Edge cases

- Cancel avoids replacement.
- Selected file is named.
- Invalid data can be refused.
- A safety copy is created first.
- Users sign in again after restart.

#### Open questions

UNKNOWN: keyboard focus order and native dialog text were not verified on Windows.

### Data restored

- Type: dialog
- Purpose: Tell the owner that restored data will be loaded after restart.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Confirm Restore and wait for successful replacement.
- Where the user goes next: Returns to the initiating screen unless continuation is stated.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

#### Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Completion | Next step after successful restore | VetPOS will now restart to load the restored data. | After a successful restore only |

#### Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Acknowledge | Dismiss completion | App requests restart and shuts down the current process. |

#### Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Acknowledgment | Single action | No data entry | Dismiss to continue. |

#### States

Reached only on successful data replacement.

#### Keyboard

No dedicated shortcut beyond normal dialog navigation. Tab moves between available actions; Escape or Cancel may dismiss the dialog. Scanner input has no dedicated handling here.

#### Rules touched

See [Business rules](#business-rules) and [Settings](#settings).

#### Edge cases

- Failed restore never opens this message.
- Restored data is loaded after restart.
- Previous session ends.
- Source backup remains available.
- Safety copy preserves the replaced data.

#### Open questions

UNKNOWN: keyboard focus order and native dialog text were not verified on Windows.

### Uninstall VetPOS?

- Type: dialog
- Purpose: Confirm removing the app and optionally removing its shop data.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Settings → About, updates & uninstall → Uninstall VetPOS….
- Where the user goes next: Returns to the initiating screen unless continuation is stated.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

#### Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Consequence | App closes and is removed | VetPOS will close and be removed from this PC. | Always |
| Data choice | Whether data is also removed | Also delete the shop’s data (products, bills, backups). A copy is saved to Documents first. | Always |

#### Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Uninstall | Confirm | Verifies installed copy and creates backup before removal; optional data removal is separately gated. |
| Cancel | Cancel | Leaves app and data alone. |

#### Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Also delete shop data | On/off; defaults off | Optional | Selected on confirmation. |

#### States

Portable copy sends the user to the system’s app list and reports that it was not installed with Setup. Unexpected files in the data folder prevent automatic deletion and a copy is kept in Documents.

#### Keyboard

No dedicated shortcut beyond normal dialog navigation. Tab moves between available actions; Escape or Cancel may dismiss the dialog. Scanner input has no dedicated handling here.

#### Rules touched

See [Business rules](#business-rules) and [Settings](#settings).

#### Edge cases

- Cancel leaves app installed.
- Default keeps shop data.
- Checked option creates a copy in Documents first.
- Extra content can prevent automatic deletion.
- App closes if installed uninstall starts.

#### Open questions

UNKNOWN: keyboard focus order and native dialog text were not verified on Windows.

### Receipt draft autosave

- Type: background process
- Purpose: Preserve eligible unfinished receipt designs for recovery.
- Used by: Owners initiate the underlying edits. No direct cashier action.
- How to reach it: Automatically while Bill editor is open with unpublished receipt work.
- Where the user goes next: Return to Bill editor and Restore unsaved changes if a distinct draft is found.
- How often used: During active receipt editing (workflow estimate)
- Priority for the user: Important

#### Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Recovery status | Whether an earlier unsaved receipt design is available | You have unsaved receipt changes from an earlier session. | On editor initialization when a distinct draft exists |

#### Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Autosave | Automatic every 10 seconds while eligible | Stores working receipt design on the computer. |
| Restore unsaved changes | Bill editor action | Loads draft into editor without saving it for future receipts. |
| Discard | Bill editor recovery action | Deletes draft. |

#### Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Draft content | Working receipt design | Requires dirty design and no pending AI proposal | No data entry in the process. |

#### States

Draft timer is started by the editor. Manual Save clears the draft. File access failures during autosave are ignored in the workflow.

#### Keyboard

No shortcut for the automatic process. Ctrl+5 opens the editor to access recovery.

#### Rules touched

See [Business rules](#business-rules) and [Settings](#settings).

#### Edge cases

- No changes → no new draft.
- Pending AI proposal → periodic draft writes skipped.
- Save clears recovery state.
- Different draft can be applied after reopening.
- Unreadable file may suppress recovery or report an error.

#### Open questions

CONFLICT: recovery is described as unsaved receipt changes, but shop and printer settings outside the receipt design are omitted.

### Change my PIN

| Detail | Description |
|---|---|
| Type | dialog |
| Purpose | Change the current staff member’s PIN. |
| Used by | Current Owner or Cashier |
| How to reach it | Use signed-in account actions or Search. |
| Where the user goes next | See actions below. |
| Frequency and priority | Rare, important. |

#### Information shown

- “Your PIN is 4 to 8 digits. Nobody else can see it.”

#### Things the user can do

- “Change PIN” validates and saves the new PIN. A successful submission shows “Your PIN is changed.”

#### Things the user can enter

- Current PIN, New PIN and New PIN again. All needed.

#### States

- Different new PINs: “The new PINs are not the same.” Wrong current PIN: “Your current PIN is not right.” Invalid new PIN: “A PIN is 4 to 8 digits.”

#### Keyboard

Tab moves through PINs; Enter submits under usual form behavior; Esc cancels. See [Keyboard and scanner](#keyboard-and-scanner).

#### Rules touched

See [Business rules](#business-rules) for the limits, default values and examples behind this behavior.

#### Edge cases

- Cancel retains old PIN.
- Blank current PIN fails verification.
- Blank matching new PINs fail validation.
- Valid new PIN can equal prior PIN.
- A change records account activity.

#### Open questions

None identified in the source review.

### Update ready

| Detail | Description |
|---|---|
| Type | notification |
| Purpose | Let the user restart at a safe point after an update is ready. |
| Used by | Signed-in Owner and Cashier |
| How to reach it | A new version finishes downloading. |
| Where the user goes next | See actions below. |
| Frequency and priority | When a release is available, occasional. |

#### Information shown

- “Update ready. Restart when you finish work.” Version is available in additional help text.

#### Things the user can do

- “Later” dismisses the prompt; it can install on exit. “Restart now” saves the current billing draft and creates a backup before applying the update and reopening.

#### Things the user can enter

- None.

#### States

- The reminder is absent before a version is ready and after dismissal. “The update installs by itself the next time VetPOS closes.” is shown after Later.

#### Keyboard

Tab then Enter on Later or Restart now. See [Keyboard and scanner](#keyboard-and-scanner).

#### Rules touched

See [Business rules](#business-rules) for the limits, default values and examples behind this behavior.

#### Edge cases

- Open billing draft is saved before manual restart.
- If draft save fails, restart does not proceed.
- If backup fails, update is deferred.
- Portable builds do not self-update.
- Local feeds may be reachable without internet.

#### Open questions

None identified in the source review.

### Unsupported system

| Detail | Description |
|---|---|
| Type | dialog |
| Purpose | Explain why VetPOS cannot start. |
| Used by | Anyone opening VetPOS |
| How to reach it | Launch on an unsupported system. |
| Where the user goes next | See actions below. |
| Frequency and priority | Rare, critical. |

#### Information shown

- “VetPOS needs Windows 10 (version 1809 or newer) or Windows 11. Please update Windows.” or “VetPOS needs 64-bit Windows.”

#### Things the user can do

- Acknowledge the notice. The application exits.

#### Things the user can enter

- None.

#### States

- A supported machine proceeds to normal startup.

#### Keyboard

Use the system’s message acknowledgment control. See [Keyboard and scanner](#keyboard-and-scanner).

#### Rules touched

See [Business rules](#business-rules) for the limits, default values and examples behind this behavior.

#### Edge cases

- Old Windows fails first.
- Non-64-bit Windows fails the second check.
- A supported machine proceeds.
- No session is opened.
- This dialog does not repair the environment.

#### Open questions

None identified in the source review.

### Data folder unavailable

| Detail | Description |
|---|---|
| Type | dialog |
| Purpose | Tell the user why startup stopped before opening shop data. |
| Used by | Anyone opening VetPOS |
| How to reach it | Launch when the shop data folder cannot be created or initialized. |
| Where the user goes next | See actions below. |
| Frequency and priority | Rare, critical. |

#### Information shown

- “VetPOS cannot create its data folder.” followed by system details.

#### Things the user can do

- Acknowledge. VetPOS exits.

#### Things the user can enter

- None.

#### States

- The system details depend on the failing operation.

#### Keyboard

Use the system’s message acknowledgment control. See [Keyboard and scanner](#keyboard-and-scanner).

#### Rules touched

See [Business rules](#business-rules) for the limits, default values and examples behind this behavior.

#### Edge cases

- Missing but writable folder is created.
- Access denied can block startup.
- Existing accessible folder proceeds normally.
- No user is signed in yet.
- The dialog does not offer a location chooser.

#### Open questions

None identified in the source review.

### Damaged shop data recovery

| Detail | Description |
|---|---|
| Type | dialog |
| Purpose | Offer startup recovery using the most recent backup file by write time. |
| Used by | Anyone opening this copy before sign-in |
| How to reach it | Open an application instance that detects damaged data. |
| Where the user goes next | See actions below. |
| Frequency and priority | Rare, critical. |

#### Information shown

- “The shop’s database file is damaged, so VetPOS cannot open it safely.” Restore offer gives backup timestamp and support reference.

#### Things the user can do

- Yes moves damaged data aside, copies the chosen backup and tries to restart. No leads to support instructions. No backup leads directly to support instructions.

#### Things the user can enter

- None.

#### States

- Automatic restoration can fail and leave a support reference. The known damaged files are retained under a different name if moved successfully.

#### Keyboard

Choose Yes or No through the system dialog. See [Keyboard and scanner](#keyboard-and-scanner).

#### Rules touched

See [Business rules](#business-rules) for the limits, default values and examples behind this behavior.

#### Edge cases

- A backup must exist to see Yes/No.
- The latest file is selected only from the standard backup location.
- A previous backup can omit newer work.
- Startup recovery does not demand owner sign-in.
- The next startup rechecks restored data.

#### Open questions

None identified in the source review.

### Damaged data support message

| Detail | Description |
|---|---|
| Type | dialog |
| Purpose | Give the operator a support reference and available backup location. |
| Used by | Anyone affected at start |
| How to reach it | No backup, declined startup restore, or failed startup restore. |
| Where the user goes next | See actions below. |
| Frequency and priority | Rare, critical. |

#### Information shown

- Paths and reference vary. Failures can say “The backup could not be restored automatically. Call support with this number: {reference}”.

#### Things the user can do

- Acknowledge. VetPOS exits.

#### Things the user can enter

- None.

#### States

- No sales open in this state.

#### Keyboard

Use the system’s message acknowledgment control. See [Keyboard and scanner](#keyboard-and-scanner).

#### Rules touched

See [Business rules](#business-rules) for the limits, default values and examples behind this behavior.

#### Edge cases

- Declining leaves the damaged file untouched.
- Missing backup skips restoration.
- Failed copy reports its own message.
- The diagnostics reference is generated for the incident.
- Successful startup restore skips this message.

#### Open questions

None identified in the source review.

### Startup error

| Detail | Description |
|---|---|
| Type | dialog |
| Purpose | Explain the failure and provide a reference for support. |
| Used by | Anyone affected at start |
| How to reach it | An unhandled startup operation fails. |
| Where the user goes next | See actions below. |
| Frequency and priority | Rare, critical. |

#### Information shown

- “VetPOS could not start.” followed by recovery instructions or error details.
- The startup error can offer copyable details and a way to open the logs folder.

#### Things the user can do

- Close the app. When offered, copy details or open the logs folder.

#### Things the user can enter

- None.

#### States

- If the normal loading surface is unavailable, a system message is used.

#### Keyboard

Enter or Esc closes the startup error when its main action has focus; standard acknowledgment in fallback. See [Keyboard and scanner](#keyboard-and-scanner).

#### Rules touched

See [Business rules](#business-rules) for the limits, default values and examples behind this behavior.

#### Edge cases

- Known system problems have tailored wording.
- Unexpected errors can include a shortened diagnostic.
- Startup exits after acknowledgment.
- An error reference is generated.
- Support details depend on how far startup got.

#### Open questions

None identified in the source review.

### Application error

| Detail | Description |
|---|---|
| Type | notification |
| Purpose | Explain problems during a session. |
| Used by | Anyone using the affected operation |
| How to reach it | An action fails or reaches general error handling. |
| Where the user goes next | See actions below. |
| Frequency and priority | As needed, important. |

#### Information shown

- Business errors use specific wording. Known failures can include a reference; unexpected errors can say “That did not work, but your data is safe. Try again; if it repeats, tell support: {reference}.”

#### Things the user can do

- Correct the stated problem, retry, or note the support reference. Acknowledge the fallback system message if shown.

#### Things the user can enter

- None.

#### States

- AI connectivity problems use warnings. Background task failures may only be logged.

#### Keyboard

No special key for transient notices; acknowledge a system message if needed. See [Keyboard and scanner](#keyboard-and-scanner).

#### Rules touched

See [Business rules](#business-rules) for the limits, default values and examples behind this behavior.

#### Edge cases

- Missing printer differs from low disk space.
- Repeated failures can produce separate references.
- Background failure may have no immediate notice.
- Before normal notifications initialize, an error can use a system message.
- The message does not guarantee the affected action finished.

#### Open questions

None identified in the source review.

### Automatic backup

| Detail | Description |
|---|---|
| Type | background process |
| Purpose | Keep a recent verified copy of shop records. |
| Used by | Runs for the shop; owners manage configuration |
| How to reach it | Starts after application services start, then checks periodically. |
| Where the user goes next | See actions below. |
| Frequency and priority | Once per eligible calendar day while running, important. |

#### Information shown

- Backup details and time are available to owners in Settings. An overdue verified backup can appear under Notifications.

#### Things the user can do

- Owner can make a manual backup, configure an extra destination or restore a selected copy.

#### Things the user can enter

- Daily backup choice, retained count, optional extra destination.

#### States

- First check after 20 seconds, then hourly. The scheduler skips when today already has an automatic backup. Internal failure logging may be the immediate result.

#### Keyboard

None. See [Keyboard and scanner](#keyboard-and-scanner).

#### Rules touched

See [Business rules](#business-rules) for the limits, default values and examples behind this behavior.

#### Edge cases

- Disabled schedule skips automatic backups.
- Old backups are pruned by kind and setting.
- Extra destination can be unavailable.
- A pre-update/pre-restore copy is separate from normal copies.
- Backup work does not require sign-in.

#### Open questions

None identified in the source review.

### Automatic updates

| Detail | Description |
|---|---|
| Type | background process |
| Purpose | Check for an available version and prepare it without interrupting an active till. |
| Used by | Runs for signed-in shop users; Settings are owner-only |
| How to reach it | Starts checking after sign-in when idle, and periodically thereafter. |
| Where the user goes next | See actions below. |
| Frequency and priority | Periodic, occasional. |

#### Information shown

- A prepared version shows “Update ready. Restart when you finish work.” Manual checks show progress and errors.

#### Things the user can do

- The user can restart when work is done or choose Later. The owner can check manually or cancel a manual check.

#### Things the user can enter

- Update feed and automatic check preference.

#### States

- About 10 seconds after sign-in if eligible, then every two hours. Automatic activity stops when the till becomes busy; next eligible retry is scheduled.

#### Keyboard

None. See [Keyboard and scanner](#keyboard-and-scanner).

#### Rules touched

See [Business rules](#business-rules) for the limits, default values and examples behind this behavior.

#### Edge cases

- Offline remote feed can fail quietly.
- A local feed can work if reachable.
- Installed copy is needed.
- Active dialog makes automatic work ineligible.
- A downloaded version waits for a verified backup before installation.

#### Open questions

None identified in the source review.

### Session maintenance

| Detail | Description |
|---|---|
| Type | background process |
| Purpose | Save unfinished work, refresh shop notices and lock an idle session. |
| Used by | Owner and Cashier while signed in |
| How to reach it | Runs as billing changes or as signed-in timers become due. |
| Where the user goes next | See actions below. |
| Frequency and priority | Throughout the shift, important. |

#### Information shown

- Draft restore offer on Billing, updated notices, or Lock screen when eligible.

#### Things the user can do

- Restore or discard a stored draft. Follow notices. Unlock or switch user after idle lock.

#### Things the user can enter

- Inactivity threshold set by owner in Settings.

#### States

- Draft changes wait 400 ms before saving. Notices first refresh after 30 seconds then every three minutes. Idle is checked every 30 seconds.

#### Keyboard

None. See [Keyboard and scanner](#keyboard-and-scanner).

#### Rules touched

See [Business rules](#business-rules) for the limits, default values and examples behind this behavior.

#### Edge cases

- Rapid cart changes postpone the timer.
- Empty carts clear their saved draft.
- Drafts are per user.
- Inactivity setting zero disables auto-lock.
- Background exceptions may be logged without an immediate message.

#### Open questions

None identified in the source review.

### Test receipt

| Detail | Description |
|---|---|
| Type | Print output |
| Purpose | Check that receipt content prints with the intended device and paper. |
| Used by | Owner through Settings or Bill editor. |
| How to reach it | Choose Test print in Bill editor, or Test receipt in the Printer section of Settings. |
| Where the user goes next | Remain in the current screen, check output and make corrections as needed. |
| Frequency and priority | Setup and troubleshooting, occasional. |

#### Information shown

| Item | Meaning and source | Example | When available |
|---|---|---|---|
| Shop name, receipt number, date, cashier | Name from the shop setting and example sale data | Bill 1043, Nimal | Selected receipt components can include them |
| Items and amounts | Four example items and their amounts | Example total Rs 13,360.00 | When Items and Total are included |
| Tender and change | Synthetic cash amount and change | Cash Rs 14,000.00, change Rs 640.00 | When included in design |
| Copy indication | Test uses the reprint state | COPY | Where implemented by the current receipt settings |

#### Things the user can do

| Action | How | Outcome |
|---|---|---|
| Send a test | Tab or choose the test action, then activate | One output using the saved receipt definition |
| Correct and try again | Change printer or receipt settings, then repeat | A new test output. Editor test saves first |

#### Things the user can enter

No input specific to the test output. The initiating screen supplies receipt and printer choices.

#### States

Test output is synthetic and needs the chosen device or file destination. None selected, invalid design, missing printer or failure can produce a warning. File mode reports where output was saved.

#### Keyboard

Tab to the action and use Enter or Space, subject to focus. No dedicated test shortcut was found.

#### Rules touched

See [Printing and hardware](#printing-and-hardware).

#### Edge cases

- Missing connection mode is rejected by either initiating workflow.
- Editor test validates required receipt content before proceeding.
- Editor test saves changes before sending.
- A test does not create a sale or move stock.
- Printer settings can select local file output even with no physical printer.

#### Open questions

UNKNOWN: Physical device output, script rendering, and focus order have not been tested.

## User flows

**Windows walkthrough status: Not run for each flow below.** Steps describe the current implementation. Example amounts are synthetic.

### Start of day
1. Open VetPOS. Existing shops reach Sign in. A new shop reaches Set up your shop.
2. Select or type the username and enter the PIN. Home opens.
3. Press Ctrl+1. Restore the current user’s unfinished bill if offered, or start new.

### Normal sale
1. In Billing, scan with Enter or type a product name and choose the match. Eligible products are added.
2. Adjust quantity and check total. An eligible repeat scan normally increases quantity.
3. Press F12 and complete payment. The till saves sale and stock changes and sends a receipt when configured.

### Sale with discount
1. Press F5 for a selected item or F6 for the bill. Choose the discount type and value.
2. Confirm. The till validates and recalculates. A 10% discount on Rs 1,250 saves Rs 125.
3. Review total and pay. Payment can also apply a bill discount.

### Sale with customer details
1. Use Ctrl+K in Billing to enter customer name and phone as applicable.
2. Pay. The details become part of the saved bill note. The dedicated receipt customer field says Walk-in.

### Medicine with batches and expiry
1. Scan the medicine and select the selling-price group if prompted. Ctrl+B can choose from groups for a selected bill item.
2. Pay. Stock with an expired date is excluded. Within the selected price group, the first-expiring eligible stock is allocated.

### Hold and recall
1. Press F8 and optionally name the held bill. Confirm to store the cart and clear its item list.
2. Press F9 or Ctrl+H and select it. Confirm replacement of an active cart if asked. Recall removes the held record.

### Pay cash and give change
1. Open payment with F12 and enter Rs 2,000 for a Rs 1,750 bill.
2. Complete. Give the Rs 250 change shown. F12 inside payment finishes with exact cash for the remaining amount.

### Split, debit/credit or bank transfer
1. Enter and accept the first amount, such as Rs 500 cash of Rs 1,500 due.
2. Choose debit/credit or bank, enter Rs 1,000 and an optional reference where available.
3. Complete once the total is covered. The till records payment, while authorization occurs separately with the bank or device.

### Return or refund
1. Press F7 for Past bills. Choose a paid bill and Return items or F4. Enter a reason and owner PIN when requested.
2. Confirm. The original is voided and stock reversed immediately.
3. Remove returned items from the proposed replacement and collect its new total as applicable. There is no separate refund tender or automatic difference payment.

### Edit an old bill
1. Find it in Past bills, or use Ctrl+E for the owner’s latest own bill. Select Edit bill or F2 in Past bills.
2. Give a reason and approve if prompted. Confirm voiding the original.
3. Change the replacement cart and pay. It gets a new number. An original bill reference can appear in the note.

### Reprint a bill
1. Press F10 in Billing for the latest own bill, or select a bill in Past bills or Reports.
2. Reprint using current receipt settings. If printing fails, fix the printer and retry from history without taking payment again.

### Add incoming stock
1. Press Ctrl+2. Choose optional supplier and invoice details, then find each product.
2. Enter quantity, cost and relevant batch, expiry or selling price. Press Ctrl+S.
3. The till records the delivery and adds stock. If a declared new selling price differs, the New price decision controls how it applies to current stock, the delivery, or both as offered.

### Add a product
1. Press Ctrl+3 then Ctrl+N. Enter product name, selling price and relevant code, stock, category or medicine details.
2. Save with Ctrl+S. Correct any duplicate or invalid fields if shown.

### Fix a wrong price
1. Change the product’s catalogue price in Products. Existing sellable stock can still carry its batch price. Use the Stock in price decision when a delivery should change current batches, or use an owner’s bill price change for one sale.
2. For an Owner’s current bill use F4 on the selected item. For a paid bill use the approved correction flow.

### Print labels
1. Press Ctrl+8, find products and set the number of labels.
2. Choose paper and included fields. Use Ctrl+P, choose the device and print.

### Close-of-day report
1. Choose Today or Sales in Reports. Check period, sales, bills, discounts and payment mix. Owners can also check profit and activity.
2. Export PDF or Excel as needed. There is no formal till reconciliation or shift-close operation.

### Change receipt content
1. Owner opens Bill editor with Ctrl+5 and modifies receipt fields or selects a preset.
2. Check the sample, resolve warnings and save. Test print saves first.
3. Restore a previous version or resume an offered unsaved draft when needed.

### Ask AI
1. Owner enables and configures AI. Open with Ctrl+7 or Ctrl+J. Ask a question and review the answer.
2. For proposed writes, review and explicitly confirm as required. Till work continues when AI is unavailable.

### Update and backup
1. Owner checks Backups or starts Backup now. An installed copy checks for updates when eligible or on owner request.
2. On Update ready, choose Later or Restart now. Restart saves the current draft and backs up. Normal close can apply it after a backup.

### Lock and switch cashier
1. Ctrl+L locks outside Billing. Ctrl+Shift+L locks in Billing. Configured inactivity can also lock.
2. Enter the current user’s PIN to resume, or choose Sign in as someone else. The former account’s draft remains separate.

### Barcode cannot be found
1. Press F2 and try again with a scanner that sends Enter.
2. Search by name or code. Correct the catalogue barcode or add the product if needed.

### Printer is unavailable
1. Keep the recorded sale. Check device, paper, connection and Settings → Printer or the label printer chooser.
2. Test as appropriate. Find the sale and reprint. Automatic printing can skip silently with no printer configured.

### Power cut and reopening
1. Reopen and sign in as the same user. Open Billing and restore an offered draft.
2. Review quantities and history before taking payment again. Customer details and replacement context may be absent.
3. If data damage is detected, follow startup restore or support instructions.

## Data model

The shop keeps **21 business record collections**. A collection's fields may be required for the stored record even when VetPOS supplies them automatically. Examples are fictional. Dates are written DD/MM/YYYY here. A timestamp records the instant the event occurred. See Developer notes (separate technical reference) for source mapping and storage details.

Every record in the following 21 collections has these four fields.

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Record identifier | Whole number | Yes | 42, assigned by VetPOS |
| Created time | Timestamp | Yes | 02/12/2026 09:30, supplied at creation |
| Updated time | Timestamp | Yes | 02/12/2026 10:15, refreshed on change |
| Created by | User identifier | No | 3, can also be recorded for system activity if an account was active |

### 01. Users

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Username | Text | Yes | n.perera, unique |
| Full name | Text | Yes | Nila Perera |
| Role | Choice | Yes | Cashier or Owner |
| PIN verification data | Protected text | Yes | Used to check a PIN |
| Active | Yes or no | Yes | Yes for an account that can sign in |
| Last sign-in | Timestamp | No | 02/12/2026 08:55 |

### 02. Suppliers

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Name | Text | Yes | Hill Pet Supplies |
| Phone | Text | No | 0110000000 |
| Address | Text | No | 42 Example Road |
| Note | Text | No | Deliveries on Wednesday. This stored field has no supplier editing input in the current workflow. |
| Active | Yes or no | Yes | Yes, available in standard supplier choice |

### 03. Categories

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Name | Text | Yes | Dog food, unique |
| Sort order | Whole number | Yes | 99 for a newly added category |

### 04. Products

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Name | Text | Yes | Coastal Puppy Food 2 kg |
| Main barcode | Text | No | 2000000000015 |
| Category | Category identifier | Yes | Dog food |
| Unit | Choice | Yes | Piece, Pack, Bag, Kg, Bottle, Box, Tin, Sachet, Tube or Strip. Quantities are whole units. |
| Latest product cost | Money | Yes | Rs 1,350.00, initially entered on product or carried from latest stock entry |
| Product selling price | Money | Yes | Rs 1,790.00, fallback for billing when there are no sellable batches, and the product-level price when adding new stock |
| Reorder level | Whole number | Yes | 5, with 0 disabling the low-stock rule |
| Tracks expiry | Yes or no | Yes | Yes, also set when stock is received or updated with an expiry date |
| Price choice | Choice | Yes | One price, use first eligible stock price, or ask at billing |
| Is medicine | Yes or no | Yes | Yes for a medicine |
| Generic name | Text | No | Ivermectin |
| Strength | Text | No | 1% w/v |
| Dosage form | Text | No | Oral liquid |
| Species | Text | No | Dogs, cats |
| Recorded quantity on hand | Whole number | Yes | 12. Includes expired stock and can become negative when above-stock selling is enabled. Sellable stock is derived separately from eligible batches. |
| Active | Yes or no | Yes | Yes to make available in standard product lookup |

### 05. Additional product barcodes

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Product | Product identifier | Yes | Coastal Puppy Food 2 kg |
| Code | Text | Yes | 2000000000022, an alternate code for that product |

One product can have multiple codes. The main code is stored with the product.

### 06. Goods receipts

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Goods receipt number | Text | Yes | GRN-00012, assigned by VetPOS and unique |
| Supplier | Supplier identifier | No | Hill Pet Supplies |
| Supplier invoice number | Text | No | HP-182 |
| Invoice date | Date | Yes | 01/12/2026 |
| Total cost | Money | Yes | Rs 13,500.00, the sum of goods receipt item costs |
| Note | Text | No | December replenishment |

### 07. Goods receipt items

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Goods receipt | Goods receipt identifier | Yes | GRN-00012 |
| Product | Product identifier | Yes | Coastal Puppy Food 2 kg |
| Quantity received | Whole number | Yes | 10 |
| Unit cost | Money | Yes | Rs 1,350.00 |
| Unit selling price | Money | Yes | Rs 1,790.00 |
| Batch number | Text | No | CF-26A |
| Expiry date | Date | No | 15/02/2027 |
| Total cost | Money | Yes | Rs 13,500.00, quantity times unit cost |

### 08. Stock batches

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Product | Product identifier | Yes | Coastal Puppy Food 2 kg |
| Goods receipt item | Goods receipt item identifier | No | Original delivery item. Opening stock may omit this. |
| Batch number | Text | No | CF-26A |
| Expiry date | Date | No | 15/02/2027 |
| Unit cost | Money | Yes | Rs 1,350.00 |
| Unit selling price | Money | Yes | Rs 1,790.00 |
| Quantity recorded as received | Whole number | Yes | 10. An upward stock correction can increase this value to the new on-hand quantity. |
| Quantity still on hand | Whole number | Yes | 8, bounded by zero and quantity recorded as received |

The batch carries its own price, cost and expiry. The initial values come from a delivery item or opening stock.

### 09. Stock movements

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Product | Product identifier | Yes | Coastal Puppy Food 2 kg |
| Batch | Batch identifier | No | CF-26A, omitted for units sold without a batch |
| Quantity change | Signed whole number | Yes | −2 |
| Product quantity afterward | Signed whole number | Yes | 8 |
| Reason | Choice | Yes | Opening, receipt, sale, sale void or adjustment |
| Reference | Text | No | Bill 1042 or GRN-00012 |
| Note | Text | No | Damaged stock discarded |

These movements preserve stock history.

### 10. Sales

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Bill attempt identifier | Unique identifier | Yes | Carried with the cart so retrying returns the same saved bill |
| Bill number | Whole number | Yes | 1042, distinct from the record identifier |
| Status | Choice | Yes | Completed or Voided |
| Cashier | User identifier | Yes | Nila Perera, name retrieved from the user record |
| Subtotal | Money | Yes | Rs 3,580.00, quantity times charged unit price before discounts |
| Item discount total | Money | Yes | Rs 80.00 |
| Bill discount kind | Choice | No | Percentage or fixed amount in the billing workflow |
| Bill discount entered value | Money or percentage | Yes | 10 for 10%, or 0 when none |
| Bill discount amount | Money | Yes | Rs 350.00 |
| Total | Money | Yes | Rs 3,150.00 |
| Paid | Money | Yes | Rs 3,150.00, the amount the shop keeps |
| Change | Money | Yes | Rs 350.00 |
| Cost total | Money | Yes | Rs 2,700.00, summed from sold items |
| Note | Text | No | Customer: Savi · 0700000000, optionally followed by free-form note |
| Voided time | Timestamp | No | 02/12/2026 10:25 |
| Voided by | User identifier | No | Staff member who performed the void |
| Void reason | Text | No | Changed: replaced by a new bill |

Bill note can include customer name or phone, a free-form note and a reference such as “Replaces bill 1042.” The relationship to a replaced bill and the customer details are only carried by this text. Owner approval is recorded separately in the activity history.

### 11. Sale items

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Sale | Sale identifier | Yes | Bill 1042 |
| Item order number | Whole number | Yes | 1 |
| Product | Product identifier | Yes | Product 42 |
| Saved product name | Text | Yes | Coastal Puppy Food 2 kg |
| Saved product barcode | Text | No | Main code 2000000000015, even when an alternate code was scanned |
| Quantity sold | Whole number | Yes | 2 |
| Original unit price | Money | Yes | Rs 1,850.00, the bill's original price before change |
| Charged unit price | Money | Yes | Rs 1,790.00 |
| Item discount kind | Choice | No | Per unit, fixed amount or percentage |
| Item discount entered value | Money or percentage | Yes | 40 for Rs 40.00 per unit |
| Item discount amount | Money | Yes | Rs 80.00 |
| Bill discount share | Money | Yes | Rs 350.00 |
| Final item total | Money | Yes | Rs 3,150.00 after both types of discount |
| Item cost total | Money | Yes | Rs 2,700.00 |

The name and main barcode come from the product at checkout. Prices, quantity and discount input come from the cart and resulting totals. Cost comes from the consumed batches, plus the product-level cost for any quantity sold without a batch. These facts are protected after save. Product renames and price changes leave saved item snapshots intact. The account name on an opened bill is looked up live. The sale item keeps batch allocations separately and has no snapshot of expiry dates.

### 12. Sale item batch allocations

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Sale item | Sale item identifier | Yes | Item 1 of bill 1042 |
| Batch | Stock batch identifier | Yes | Batch CF-26A |
| Quantity used | Whole number | Yes | 2 |
| Saved unit cost | Money | Yes | Rs 1,350.00 |

A sale item may consume more than one batch. Quantity sold without batch stock has no allocation. Void uses these allocations to restore quantities to their original batches.

### 13. Payments

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Sale | Sale identifier | Yes | Bill 1042 |
| Method | Choice | Yes | Cash, Card or Bank transfer |
| Applied amount | Money | Yes | Rs 3,150.00, the amount applied to the sale |
| Tendered amount | Money | Yes | Rs 3,500.00 handed over in cash. It equals the applied amount for other methods. |
| Reference | Text | No | Last four digits or bank reference, for non-cash payment |

A split payment generates multiple payment records as applicable. Cash is combined into one applied entry. An original payment record stays in history after void.

### 14. Held bills

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Label | Text | No | Customer getting another item |
| Cart contents | Saved cart | Yes | Original item quantities, prices and discounts |
| Total | Money | Yes | Rs 3,150.00 at hold time |
| Item count | Whole number | Yes | 2 units, rather than number of distinct products |

Holds retain the common creation time and staff member. A hold is removed when recalled or discarded.

### 15. Draft bills

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| User | User identifier | Yes | Nila Perera. At most one unfinished cart per user. |
| Cart contents | Saved cart | Yes | Contents last saved during Billing |

The cart carried by a hold or draft contains the bill attempt identifier, an ordered list of items and optional bill discount. Each cart item includes product identifier, name, optional barcode, quantity, original and charged unit prices, optional discount kind and value, and optional batch price choice. The saved cart has no customer name, phone, free-form note, replacement bill reference or payment entries.

### 16. Settings

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Settings group | Text | Yes | Billing, unique per group |
| Settings values | Structured values | Yes | Automatic receipt printing enabled |

Groups cover shop, billing, printer, backup, AI, appearance preferences, updates and current receipt design. The current receipt design includes named receipt elements and their contents, delivery conditions, content and disclosure options, and printing preferences. It can refer to shop details, sale and payment data. See [Settings](#settings) and [Printing and hardware](#printing-and-hardware) for their use.

### 17. Document counters

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Document kind | Text | Yes | Bill or goods receipt |
| Last assigned number | Whole number | Yes | 1042 for bills, or 12 for GRN-00012 |

### 18. Activity history

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Action | Text | Yes | Bill voided |
| Affected record kind | Text | No | Sale |
| Affected record identifier | Whole number | No | Identifier of bill 1042 |
| Previous value | Text | No | Rs 1,850.00 |
| New value | Text | No | Rs 1,790.00 |
| Summary | Text | Yes | Bill 1042: price of Coastal Puppy Food 2 kg changed |
| Approved by | User identifier | No | Owner who approved a void |

### 19. AI history

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Question | Text | Yes | What items are low in stock? |
| Tool-use details | Structured list | Yes | Lookup activity for the reply |
| Answer | Text | No | Example generated summary of stock to reorder |
| Provider | Text | No | Groq |
| Model | Text | No | Model configured by the owner |
| Duration | Whole number in milliseconds | Yes | 850 |
| Error | Text | No | Failure detail when recorded |

### 20. Backup history

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Backup name | Text | Yes | Automatic copy made on 02/12/2026 |
| Kind | Choice | Yes | Automatic, manual, before restore or before update |
| Amount of data | Whole number in bytes | Yes | 1,048,576 |
| Verified | Yes or no | Yes | Yes when the copy passes its check |
| Error | Text | No | Field exists. The normal completion path records verified copies. |

The history entry and the backup copy are separate. The list of available copies is based on copies still present.

### 21. Receipt design history

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Summary | Text | Yes | Before save |
| Receipt design snapshot | Structured values | Yes | The contents and preferences of a retained version |

History keeps up to 30 versions of the active receipt design. It does not link to a separate design record or snapshot every separate shop and printer setting.

### Other stored material and derived information

| What | Information | Relationship or lifecycle |
|---|---|---|
| Receipt design recovery | Unsaved receipt design | Stored separately. Restorable when different from the loaded design. |
| Named custom receipt templates | Name and receipt design per template | Stored separately. Built-in templates are provided by VetPOS. |
| Shop branding | Uploaded shop branding and generated shortcut branding | Local assets outside the business record collections. |
| Local backup copies | Point-in-time copies of business records and settings | Separate optional extra destination. The ordinary copy excludes separately stored branding, custom templates and design recovery. |
| Diagnostics | Time, severity, source and message | Rotating operational logs separate from activity and AI history. |
| Exported material | Reports, receipts, receipt designs and support material | Files written by explicit workflows or selected printing mode. No separate business collection holds exported documents. |
| Updates | Downloaded release and readiness markers managed by the updater | Separate from shop business records. |
| Customer display | Optional name and phone from the current bill | Stored only in the note when the sale completes. There is no customer history or account collection. |
| Reports and alerts | Sales, profit, stock, expiry, activity and attention counts | Recomputed from business records. |
| Session and unpaid payment entries | Current account, current sign-in attempt counts and payment entries waiting for confirmation | Kept for the active app session or interaction. |

## Business rules

70 rules are grounded in the current implementation. Examples illustrate the rules. Source IDs correspond to Developer notes (separate technical reference).

### Price, discounts and stock selection

| Source ID | Rule | Example |
|---|---|---|
| B01 | Money accepts Rs and commas and rejects negative input, over two decimal places, or over Rs 100,000,000. | Rs 1250.50 and 1,250.50 give the same amount. |
| B02 | Calculated money rounds halfway values away from zero to two decimals. | 5% of Rs 10.10 is Rs 0.51. |
| B03 | Billing quantity is a whole number from 1 to 100,000. Checkout requires 1–300 bill entries. A charged unit price can be zero. | 301 entries cannot be saved. |
| B04 | Item gross is quantity times charged unit price. Subtotal is the sum of item gross amounts. | Two items charged Rs 400.00 each add Rs 800.00 to subtotal even if the original unit price was Rs 450.00. |
| B05 | Item discounts may be an amount off each unit, an amount off the entire item entry, or a percentage. Blank and zero remove the discount. | Three units at Rs 100.00 with Rs 10.00 off each give Rs 270.00, versus Rs 290.00 if taken once. |
| B06 | A fixed or percentage bill discount applies after item discounts. | Rs 1,000.00 less Rs 100.00 in item discounts, then 10% off, gives Rs 810.00. |
| B07 | Discounts cannot exceed 100% or the amount they apply to. Positive inputs have at most two decimal places. An item change that invalidates an existing bill discount clears it and warns the user. | A Rs 150.00 discount is cleared when the eligible bill amount falls to Rs 100.00. |
| B08 | Bill discount shares are proportional to each eligible item amount. Whole-cent remainders go to greatest fractions first, with earlier bill entries winning ties. | Rs 0.01 shared across two equal items is assigned to the earlier one. |
| B09 | Changing a unit price directly in Billing requires the owner. An incompatible existing item discount must be removed first. | The owner cannot reduce one item to Rs 80.00 while its discount is Rs 100.00. |
| B10 | Confirming item removal follows a setting, on by default. Clearing an active bill explicitly requires confirmation. | Canceling confirmation keeps the item and totals. |
| B11 | Product submission uses the selected suggestion if present, then exact barcode, then text matches. Unknown input stays available for correction. | An unrecognised code adds nothing and produces a search error. |
| B12 | A repeat of the same product and price group merges with an existing entry only if that entry has its original price and no item discount. | The second scan usually raises quantity to two. An already discounted entry stays separate. |
| B13 | A batch must have positive remaining stock. Its expiry must be today or later, or absent. | On 02/12, a batch dated 01/12 is excluded and a batch dated 02/12 can sell. |
| B14 | First expiry supplies the sale first. Undated batches follow dated batches. Ties use received time, then batch identifier. | Two units expiring 05/12 and five expiring 10/12 supply three units as two plus one. |
| B15 | For multiple eligible stock prices, Ask at billing prompts for a price. Otherwise Billing may split the quantity across prices by expiry. A single stock price is used directly. With no eligible stock, the default is the product-level price. | Two units at Rs 90.00 in the first group and five at Rs 110.00 supply three units as two at Rs 90.00 plus one at Rs 110.00. |
| B16 | Pick batch sets a selling-price group and charged price. Checkout uses first expiry within the group. | Selecting either of two batches priced Rs 110.00 leaves the same price group. |
| B17 | Stock is checked at entry and again at checkout. Checkout prevents two entries using the same units. | Two entries requesting four units each from five eligible units cannot both complete under default settings. |
| B18 | Above-stock selling defaults off. When enabled, shortage units have no batch allocation, reduce product stock, use product-level cost and are logged. Expired batches are excluded. | Three units sold with one eligible unit record one batch deduction and two unallocated deductions. |

### Payment and sales history

| Source ID | Rule | Example |
|---|---|---|
| B19 | Payment inputs must be positive, have up to two decimals and fit the amount ceiling. Cash, Card and Bank transfer can be mixed. Non-cash combined payment cannot exceed what the bill costs. | A Rs 1,000.00 bill refuses Rs 1,050.00 by Card alone. |
| B20 | Cash applies up to the amount due after non-cash payments. Cash overpayment becomes change. Card and Bank transfer can record an optional reference. | Rs 1,000.00 due, Rs 400.00 Card plus Rs 700.00 cash records Rs 600.00 cash applied and gives Rs 100.00 change. |
| B21 | A bill must be fully paid before checkout. Empty amount with Enter can take the initial exact due. After partial payment, type the amount or press F12 to take the remainder in cash. A zero-total sale can have no payment record. | Rs 250.00 still due after Card can be covered with F12 exact cash. |
| B22 | Cash suggestions use exact due and up to four distinct higher ceilings drawn from increments of Rs 100, 500, 1,000, 5,000 and 10,000. | For Rs 620.00 due the choices are 620, 700, 1,000, 5,000 and 10,000 rupees. |
| B23 | Changing the bill discount during payment clears entered payment entries. Canceling payment leaves the sale unsaved. | After entering Rs 400.00 by Card, applying a discount requires re-entering payment. |
| B24 | Bill numbers start at 1001. Retrying the same bill attempt returns the existing sale. The number, sale, stock movements, audit and removal of the cashier's draft are saved together. | Retrying a saved attempt returns bill 1001 and does not deduct stock again. |
| B25 | Sale items save the product's current name and main barcode, charged and original prices, discounts and batch cost. Costs for shortages use current product cost. | Two units costing Rs 200.00 and Rs 225.00 contribute Rs 425.00 to the saved sale cost. |
| B26 | Historical bills use saved item facts, and can still be read when user details or payment records are absent. A missing cashier name is empty in the basic bill read. | Renaming the current product leaves the old bill name intact. |
| B27 | A saved sale note combines optional replacement reference, customer name or phone, and free text. Customer details have no separate account. | A bill note can identify Savi and include “Deliver tomorrow.” |
| B28 | One draft is maintained per user. Edits schedule a save after about 400 ms, and an empty cart clears the draft. Billing can offer a restored draft when first shown in the account session. | A two-item saved draft is recoverable after reopening. The last change can be lost if power fails before it saves. |
| B29 | A nonempty bill can be held with an optional label. Holds contain the cart, total, item count and creator. Recall consumes the hold. Customer and note details, tender and replacement reference are outside the saved cart. | A recalled two-unit cart retrieves those entries. Check customer details separately. |
| B30 | A saved sale can be voided once, with a reason and owner authority. The Reports prompt requires at least three characters. Cashiers need an active owner's PIN. The void restores originally allocated stock while preserving sale and payment records. | A two-unit bill returns two units to its original batch. The operator handles customer money separately. |
| B31 | Editing or returning through Past bills requires an empty current cart. The original is voided first and a replacement opens. Actual settlement is manual and the new bill receives a new number. | Rs 1,000.00 replaced by Rs 700.00 requires an operator-managed Rs 300.00 refund. Abandoning replacement leaves the original voided. |
| B32 | The separate Return item action passes the selection into the edit path without acting on the chosen Past bills action. The Return action entered from Past bills explicitly selects the return path. | Selecting Print when entering from standalone Return item still leads to bill-change confirmation. |
| B33 | Searching by numeric bill number can ignore dates and accepts an optional #. The active cashier's most recent saved sale is the fallback for Last bill and Reprint last. | Searching #1042 locates that bill even when outside the chosen dates. |

### Catalog and stock management

| Source ID | Rule | Example |
|---|---|---|
| B34 | An active product name must be unique against other active products, is trimmed and required, and allows 120 characters. A category that exists is required. | Two active items with the same product name are refused. |
| B35 | Main and alternate codes are checked for clashes across products. The optional main code allows up to 40 characters. Alternates are trimmed and deduplicated. | An alternate already used by another product's main barcode prevents saving. |
| B36 | In-store codes have 13 digits, start with 200, include a check digit, and are checked against existing codes. | Sequence number 1 gives 2000000000015. |
| B37 | Product costs and prices are nonnegative and within the money ceiling. Reorder levels cannot be negative. Optional medicine details are capped at 120 characters for generic name and species, and 60 for strength and form. | An empty strength is absent. Rs 12.345 is rejected as a price. |
| B38 | Product removal requires an owner. Sales or stock history changes removal to deactivation. A never-used product and its alternate codes can be deleted. | A product sold once can be removed from sale with its past bills intact. |
| B39 | Catalog matches exact barcode or all search words among name, generic name, main code and category. Ranking prefers exact barcode, full name prefix, word starts and other matches. Standard Billing and stock searches exclude inactive products. | “kitten salmon” can find “Salmon Kitten Food.” Billing asks for up to 30 matches, Stock in and Labels for 20 each. |
| B40 | A category name is required, unique and up to 60 characters. A supplier name is required, unique and up to 120. New categories have sort order 99. Supplier phone and address are optional. | A delivery with an unknown supplier can leave that choice blank. |
| B41 | A goods receipt needs at least one active product. Supplier is optional. If supplier and invoice number are given, their combination cannot have been entered before. | HP-182 cannot be recorded twice for Hill Pet Supplies. |
| B42 | Stock in takes 1–1,000,000 units per entry. Prices are nonnegative with two decimals. Batch number allows 60 characters. Expiry is optional and must be today or later. Invoice date can be at most tomorrow. | On 02/12 an invoice dated 04/12 or a batch dated 01/12 is rejected. |
| B43 | Goods receipt numbering starts at GRN-00001. Each receipt entry makes a batch. The total is unit cost times quantity summed for all entries. Receipt, inventory and batch movements save together. | Five units costing Rs 150.00 add Rs 750.00 in invoice cost and five on hand. |
| B44 | When an incoming price differs from eligible stock, choose reprice all stock, keep prices with automatic expiry-order selection, or ask at billing. Where a product appears repeatedly on the delivery, its last entered price is used for comparison. | Incoming stock at Rs 120.00 and on-hand stock at Rs 100.00 trigger a price decision. |
| B45 | Changing the product-level selling price in Products leaves existing batch prices to determine billed prices until stock repricing or a sale override. | Changing the product price to Rs 120.00 can leave a batch selling for Rs 100.00. |
| B46 | Batch adjustment requires the owner and a reason. Quantity cannot go below zero, and an upward correction can increase recorded received quantity. Expiry changes are logged and can clear the date. | Removing four from a batch with three on hand is refused. |
| B47 | Low stock requires an active product, a positive threshold and stock at or below it. Zero or less among qualifying products triggers the out-of-stock notice. | Three units at threshold three qualify. Zero units at threshold zero are excluded from this notice. |
| B48 | The standard expiry horizon includes the next 30 days and expired quantities still on hand for active products. | On 02/12/2026 a 30-day search includes 01/01/2027 and previously expired dated stock still on hand. |

### Reports, dates and permissions

| Source ID | Rule | Example |
|---|---|---|
| B49 | Reports use the computer's time zone and include both selected dates up to the midnight following the final date. | 23:59 on 02/12 is in 02/12. Midnight at 03/12 is in 03/12. |
| B50 | Completed sales contribute to sales, discounts, cost, units and payments. Voids count separately. Profit is sales less cost. Average bill divides sales by completed bills. Margin divides profit by sales and is shown to one decimal. | Rs 2,000.00 from two sales with Rs 1,200.00 cost gives Rs 800.00 profit, Rs 1,000.00 average and 40.0% margin. Zero sales yield zero average and margin. |
| B51 | Payments group by method and count distinct bills per method. Cashier reporting groups by displayed name. A product filter uses sold units, saved item totals and allocated discounts and omits payment breakdown. | A split cash and Card bill counts once for each method. |
| B52 | Whole-shop subtotal uses charged prices. Product-specific subtotal uses original prices. | Overriding Rs 450.00 to Rs 400.00 can show subtotal of Rs 450.00 when filtered by product and Rs 400.00 for the same complete bill in whole-shop reporting. |
| B53 | Sales reporting groups one day by hour, dates up to 92 days apart by day, and longer ranges by month. Empty periods show zero. A day includes at least 08:00 through 20:00. | A zero-sales day still has thirteen standard hourly values. |
| B54 | Inventory value uses each on-hand batch price or cost times quantity. Expired stock can contribute to recorded stock value. Its quantity is identified separately. | Two units at Rs 150.00 cost plus three at Rs 200.00 cost give Rs 900.00 inventory value at cost. |
| B55 | Changes and Activity requests each have a 5,000-entry limit with latest first. Activity can search the summary. Some report functions and financial details are restricted to the owner. | The owner can see cost and profit figures in applicable reports. |
| B56 | First setup creates an active owner only if there are no users. Username accepts 2–40 letters and digits, period, underscore and hyphen. Full name is required, trimmed and limited to 80 characters. | n.perera is valid. n perera is invalid. |
| B57 | PINs require 4–8 digits. Only the owner maintains user accounts and must leave at least one active owner. Leaving PIN blank on edit keeps the existing PIN. | Disabling the last active owner is blocked. |
| B58 | Five wrong login attempts lock that username for 30 seconds. Success resets attempts and records the time. Unlock and owner approval use separate checks. | Five failed sign-ins with the same username make it wait 30 seconds. |
| B59 | Home, Billing, Stock in, Products, Labels, Reports and AI Assistant are available to both roles subject to their own controls. Settings and Bill editor require Owner. | A cashier can reach Billing and Reports on sign-in. |
| B60 | Auto-lock uses configured idle minutes and zero disables it. Unlock checks the active user's PIN. Switching user returns to sign-in. | A configured five-minute interval triggers lock after qualifying inactivity. |

### Printing, backups and assistance

| Source ID | Rule | Example |
|---|---|---|
| B61 | New-sale printing uses one to three copies, and can open the cash drawer once if cash was applied. A reprint uses one copy without opening the drawer. Printing follows sale save. | An initial three-copy cash sale can request the drawer once. A print error leaves the bill available to reprint. |
| B62 | Receipt tax calculates an included tax component for printing. Optional receipt rounding reports nearest whole rupee and the difference. Checkout still uses the exact cents total. | Rs 110.00 at 10% included tax shows Rs 10.00 tax. Rs 100.50 can print Rs 101.00 with a Rs 0.50 adjustment. |
| B63 | Optional printed savings include positive price reductions times quantity plus item and bill discounts. An individual printed item amount is before its share of the bill discount. | Two units reduced from Rs 450.00 to Rs 400.00 with a Rs 50.00 bill discount can show Rs 150.00 savings. |
| B64 | Saving a receipt design requires visible Items and Total and recognised receipt elements. Empty QR is a separate check. Printing substitutes Classic for an absent, unreadable or elementless design. | Hiding all Total elements blocks a save. An empty QR does not by itself block the save. |
| B65 | Bill editor keeps up to 100 working snapshots, checks dirty design recovery about every 10 seconds, and keeps up to 30 saved versions. Identical consecutive versions are skipped. | An older snapshot restores receipt content. Separate shop and printer entries are outside that snapshot. |
| B66 | Labels use the default sellable price or the product price. Missing product codes are assigned in-store codes. Copies begin at recorded stock or one, whichever is greater, with a 500 effective cap per item. | Zero stock gives one copy by default. An entry for 600 copies yields 500. |
| B67 | Automatic backup defaults on. The first scheduled check is about 20 seconds after launch, then hourly. A closing backup runs if the last automatic or manual copy is at least 24 hours old or absent. | Yesterday's copy made 20 hours ago can satisfy the closing check while the scheduled check still creates today's copy. |
| B68 | Backup retention defaults to 30 ordinary copies and actual pruning clamps to 3–365. Owner restore verifies the chosen copy and creates a safety copy first. The newest five copies made before updates or restores are retained separately. | Restoring yesterday's copy first creates a pre-restore copy of today's data. |
| B69 | Shared notices cover eligible low or out-of-stock inventory and holds older than two hours. Owner notices include missing or more than two-day-old verified backups and today's price changes, discounts and voids. | A 09:00 hold qualifies after 11:00 if it remains held. |
| B70 | AI is off by default and requires configured provider access. Role restrictions apply when requesting and applying changes. Receipt suggestions are reviewed in the editor before adoption. | An owner can review and discard a proposed receipt change. |

### Open questions and discrepancies

| ID | Status | Finding |
|---|---|---|
| B71 | CONFLICT | Sign-in behavior specifies and implements a 30-second wait after five failures. An accompanying developer comment says two minutes. |
| B72 | CONFLICT | Earlier backup guidance specifies retaining 14 copies. The implemented setting defaults to 30 with an adjustable range. |
| B73 | UNKNOWN | Exact power-cut interruption behavior during sale, hold, recall and automatic draft writes. The Billing, saved cart and backup handling were checked through source inspection. |
| B74 | UNKNOWN | End-to-end responsiveness on the target till with 10,000 products and 50,000 bills. The local data test met its search and bill retrieval thresholds. |

## Keyboard and scanner

Each entry describes a key and context. Any role can use the stated key once it has access to the named screen, unless noted. Standard field editing and focus navigation use normal Windows behavior.

| Where | Key | Effect and restrictions |
|---|---|---|
| Signed in | Ctrl+0 | Home |
| Signed in | Ctrl+1 | Billing |
| Signed in | Ctrl+2 | Stock in |
| Signed in | Ctrl+3 | Products |
| Signed in | Ctrl+4 | Reports |
| Signed in | Ctrl+5 | Bill editor, Owner |
| Signed in | Ctrl+6 | Settings, Owner |
| Signed in | Ctrl+7 | AI Assistant |
| Signed in | Ctrl+8 | Labels |
| Signed in | Ctrl+J | Open or close Ask AI |
| Signed in | Ctrl+K | Search actions, except Add customer in Billing |
| Signed in | Ctrl+B | Toggle navigation preference, except with a selected bill item in Billing |
| Signed in | Ctrl+L | Lock, except Open last bill in Billing |
| Signed in | Ctrl+Shift+L | Log out, except Lock in Billing |
| Signed in | F1 | Keyboard shortcuts |
| Search actions | Up, Down, Enter, Esc | Cycle, execute, dismiss |
| Home destinations | Four arrow keys | Move among work destinations |
| Signed-in overlays | Esc | Close Search, Help or account actions. Ask AI has a focused Esc binding |
| Setup | Enter | Next field, or submit from PIN confirmation |
| Sign in | Enter from username | Focus PIN |
| Sign in | Horizontal arrows from PIN | Select another user when choices are visible |
| Sign in and lock | Digits, Backspace, Enter, Esc | Edit PIN, submit, clear nonempty PIN |
| Billing | F2 | Focus and select text in scan or search |
| Billing | F3, F4 | Edit quantity, edit price on this bill (Owner for price) |
| Billing | F5, F6 | Line discount, bill discount |
| Billing | F7 | Past bills |
| Billing | F8 | Hold |
| Billing | F9, Ctrl+H | Recall |
| Billing | F10 | Reprint latest own sale |
| Billing | F12 | Open payment |
| Billing | Ctrl+N | New bill |
| Billing | Ctrl+L, Ctrl+E | Open last bill, edit last bill (Ctrl+E Owner only) |
| Billing | Ctrl+K, Ctrl+P | Add customer, check product price |
| Billing | Ctrl+D | Open cash drawer, Owner |
| Billing | Ctrl+Delete | Clear bill after confirmation |
| Billing | Ctrl+Shift+L | Lock |
| Billing | Ctrl+B | Choose batch price group for selected item |
| Billing | Menu or Shift+F10 | Bill or item actions depending on focus and selection |
| Billing scan field | Enter, Up, Down, Esc | Submit, select a suggestion or bill item, clear query |
| Empty Billing scan field | Plus, minus, Delete | Increase or decrease selected quantity or remove selected item |
| Inline bill edit | Enter, Esc | Finish by moving focus or cancel |
| Past bills | Up, Down from search | Move through results |
| Past bills | F2, F4 | Edit or return eligible bill. Cashier approval required |
| Discount dialog | Tab, Shift+Tab | Form-specific focus navigation |
| Payment | C, K, B | Cash, debit/credit, bank transfer. Suppressed in reference or discount input |
| Payment | Enter | Add amount or finish. From discount input, apply discount and focus amount |
| Payment | F12, Esc | Finish with exact remaining cash, or go back to bill |
| Products | Ctrl+N, Ctrl+S, Esc | Add, save, leave open editor |
| Product editor and Settings forms | Enter | Advance in configured fields. Product editor submits save confirmation at its final eligible field |
| Stock in | Ctrl+S | Save delivery |
| Stock in or Labels search | Enter, Up, Down, Esc | Submit, move match selection, clear query |
| Stock in delivery fields | Enter | Move focus to next field |
| Labels | Ctrl+P | Print |
| Reports product lookup | Enter | Select first product |
| Bill editor | Ctrl+S, Ctrl+Z, Ctrl+Y, Ctrl+D | Save, undo, redo, duplicate |
| Bill editor | Ctrl+plus, Ctrl+minus | Change preview magnification with standard main keyboard keys |
| Bill editor | Alt+Up, Alt+Down | Change selected receipt element sequence |
| Bill editor | Delete, Esc | Remove selected element outside text entry, or clear selection outside focused choices |
| AI compose and receipt design AI | Enter, Shift+Enter | Send request or add newline |
| Generic dialogs | Tab, Shift+Tab, Enter, Esc | Move focus, confirm when permitted or dismiss |
| Single-choice dialogs | Up, Down, Enter | Select and accept |
| Startup failure | Enter, Esc | Close the startup error when its default action receives input |

The table groups paired actions. It has 62 contextual entries. The declarations for Ctrl+M (note), Ctrl+I (product info) and Ctrl+R (return item) have no active Billing keyboard binding. Return items can be reached through billing actions and Past bills. “Esc” is advertised for Notifications, but the dedicated signed-in handling does not cover Notifications alone.

### Scan path

1. Focus Billing’s scan or search field with F2. A keyboard-emulating scanner types into the focused field and should send Enter. Input is shared with typing. There is no separate detector based on the speed of key presses.
2. The query waits about 140 ms before suggestions. Enter chooses an active suggestion first, otherwise checks an exact barcode, then falls back to search. One result can be added immediately. Multiple results require a choice. No match produces “Nothing found for “{value}”. Check the name or scan again.”
3. A positive integer before an asterisk changes requested quantity, for example 3* followed by a barcode. A quantity alone with an asterisk can set the selected bill item.
4. Repeated matching eligible product and pricing conditions normally merge quantities. Stock and expiry limits still apply.
5. No global scanner redirection was found when a dialog owns focus. Input can reach the focused dialog field and its Enter action. Device-specific behavior and focus timing remain unverified.

## Printing and hardware

| Output | Where it comes from | Paper, destination and content |
|---|---|---|
| Sale receipt or copy | Pay, Billing history, Reports history | Receipt paper 80 mm or 58 mm. Uses current design and printer settings. Configuration can include shop name/contact/mark, receipt number, date/time, cashier, items, quantities, prices and discounts, subtotal, discount, total, payment method/amount/reference, change, note, custom text, separators, code, copy and void indicators. See receipt screen specifications for exact fields and limits. |
| Test receipt | Settings → Printer and Bill editor | Uses synthetic sale data. Editor test saves first; Settings test uses the currently saved receipt design with current printer form values. |
| Barcode labels | Labels | A4 with 24 at 70 × 37 mm, 40 at 52.5 × 29.7 mm, or 65 at 38.1 × 21.2 mm. Roll options 50 × 25 mm and 38 × 25 mm. Options include shop name, product name, price and barcode. Selected product and requested copies determine each printed label. |
| PDF report | Reports → Export PDF | File formatted for printing, including shop name, report title, period, summaries and details appropriate to the report. |
| Spreadsheet report | Reports → Export Excel | File with report scope and fields. Printing is performed outside VetPOS. |

A receipt printer can be a Windows-installed compatible printer, a reachable network receipt printer or a local output file for proofing. Network connection defaults to 9100 and times out after five seconds. Device settings include paper capacity, cut, feed, drawer pulse and original copies. Copies are clamped to 1–3 and reprints send one. Cash drawer pulse is optional for original receipts containing cash, once per receipt set. Owner manual pulse requires a Windows or network printer mode. Physical compatibility depends on the printer and attached drawer.

A missing Windows receipt printer choice prompts “Choose the receipt printer in Settings → Printer.” A connection failure says “The printer did not answer. Check it is on, has paper and is connected.” with detail when available. Successful sale data remains saved. Automatic printing can skip when no device is configured. Labels use the system printing chooser. A valid 13-digit retail code uses EAN-13. Other supported text uses Code 128. If encoding fails, the printed value can be plain text. Standard receipt reprints use current shop identity and receipt definition with stored transaction details. Real receipts omit batch and expiry from prepared item content even where the receipt definition supports them. Its dedicated customer field says Walk-in.

Keyboard-emulating scanners work as text entry. Set the scanner to send Enter. No other scanner interface or device compatibility list was found.

## AI features

AI starts disabled. Owners configure the service in [Settings](09_SETTINGS.md#ai-service). Billing, local stock work, reports and manual receipt editing operate independently of AI.

### Entry points and roles

| Entry | Who | Reach and purpose |
| --- | --- | --- |
| [AI Assistant](#ai-assistant) | Owners and cashiers | Home, signed-in navigation or Ctrl+7 opens the session conversation. |
| [AI Assistant in current work](#ai-assistant-current-work) | Owners and cashiers | Ctrl+J, global Ask AI, command search or Billing’s Ask AI opens the same conversation with active work context. |
| Add with AI | Owners | Products opens the contextual conversation with “Add these products: ” entered for review. |
| [Design with AI](#design-with-ai) | Owners | Bill editor requests and previews a proposed receipt change. |
| Test AI | Owners | Settings → AI assistant tests the selected service and key without saving them. Testing is available while the global assistant switch is off. |

General chat history is shared between its two entry points during one signed-in session. New chat clears it. The user can dictate a question, edit the transcription and request playback of the latest answer on supported computers.

### Shop lookups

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

### Data sent and recorded

- Billing context can include the customer name and phone, bill note, total and up to 15 items, or the number and total of a just-completed bill. Products can supply the filter, search and selection. Stock in can supply supplier, invoice and quantity counts. Reports can supply selected dates, report and bill total. Bill editor can supply paper width, component count and unsaved-state indicator. Settings can supply the selected section.
- The selected service receives the question, recent conversation, available work context and lookup results. Existing bill notes and supplier contact information can therefore go to that service. Settings advises keeping passwords, payment details and other private information out of chat.
- General chat sends up to ten recent non-error messages, each limited to 3,000 characters. A new question has an 8,000-character limit, at most six service exchanges, up to ten calls per exchange, and an overall 60-second deadline. Applicable date-range queries stop at about one year.
- Local AI activity stores the user, question, service/model, elapsed time, status, answer and lookup or change names. This is separate from the conversation shown during the session.
- Receipt requests send the new instruction and a description of the working design. They do not send the bill selected for the preview as a sales lookup. There are at most five exchanges and up to 12 proposed operations per exchange.
- Connection testing uses a 45-second limit. Individual exchanges have provider-dependent limits of 30 seconds for Google Gemini and 90 seconds for other services, subject to earlier overall cancellation where applicable.

### Owner approval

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

### Availability and examples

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

## Settings

An owner opens Settings with Ctrl+6. Each section with a Save action saves independently. Appearance choices and shop logo changes apply immediately. The owner can also edit related receipt and printer options in **Bill editor**. Cashiers have no Settings access, but can change their own PIN using the account menu. The signed-in navigation preference can be changed by either role.

The **34 shop and computer settings** are counted in the first seven sections below. This count includes internal defaults, legacy values and the saved key hint. User accounts, the shared logo, receipt design, and temporary job options are documented separately so they are not counted twice.

### Shop (5)

| Setting | What it does and allowed values | Default | Who changes it |
| --- | --- | --- | --- |
| Shop name | Shop identity used on receipts and reports. Required text. Space around it is removed. | My Vet Shop, usually replaced during initial setup | Owner |
| Address | Text used on receipts and in the shop’s contact details. Optional. | Blank | Owner |
| Phone | Text used on receipts and in the shop’s contact details. Optional. | Blank | Owner |
| Email | Text available on receipts. Optional. | Blank | Owner |
| Currency | Sri Lankan rupee with cents. Single supported currency. | LKR (Rs) | No edit action |

The logo is a separate shared shop asset. It accepts PNG, JPEG and BMP files, starts absent, and is changed or removed immediately by the owner in Shop & logo or Bill editor.

### Billing (4)

| Setting | What it does and allowed values | Default | Who changes it |
| --- | --- | --- | --- |
| Allow selling more than the stock shows | On allows an above-stock sale with a warning and records it. Off blocks such sales. | Off | Owner |
| Print the receipt after every sale | Requests a receipt automatically after a successful sale. | On | Owner |
| Ask before removing an item from the bill | Requires a confirmation for the standard remove-item action. | On | Owner |
| Idle minutes before lock | Whole number 0–240. Zero disables automatic locking. | 0 | Owner |

Discount limits and discount approval PINs have no setting. The same sale calculation checks continue to apply.

### Receipt printer (9)

| Setting | What it does and allowed values | Default | Who changes it |
| --- | --- | --- | --- |
| Connection method | None, Windows, Network or File. File produces a testable saved receipt. | None | Owner |
| Installed printer | One of the printers available on the computer when Windows mode is selected. | Blank | Owner |
| Printer address | Host/address supplied when Network mode is selected. | Blank | Owner |
| Port | Whole number 1–65,535. Save validates it even when the corresponding field is not shown. | 9100 | Owner |
| Receipt paper | 80 mm at 48 characters per line, 58 mm at 32 characters per line. | 80 mm | Owner in Settings or Bill editor |
| Cut paper after a receipt | On/off. Requires compatible printer hardware. | On | Owner in Settings or Bill editor |
| Feed after receipt | Number of blank lines fed at the end of a receipt. | 4 | No exposed edit action |
| Open drawer on a cash sale | On/off. Requires a connected, compatible drawer. | Off | Owner in Settings or Bill editor |
| Copies per sale | Whole number 1–3. Settings validates. Bill editor clamps the value when saving. | 1 | Owner in Settings or Bill editor |

Test print in Settings uses the entered connection and paper settings before saving. Open cash drawer uses the saved printer settings. See [Printing and hardware](#printing-and-hardware).

### Backups (3)

| Setting | What it does and allowed values | Default | Who changes it |
| --- | --- | --- | --- |
| Make a backup every day automatically | Enables automatic daily backup. Manual backup remains available. | On | Owner |
| Backups to keep | Whole number 3–365. Normal automatic and manual backup retention. | 30 | Owner |
| Second-copy destination | Optional accessible folder, for example on a removable drive. | Blank | Owner |

Manual creation, opening the backups folder and restoring an existing backup are separate actions. See [Offline, updates and backups](#offline-work-updates-and-backups).

### AI service (6)

| Setting | What it does and allowed values | Default | Who changes it |
| --- | --- | --- | --- |
| Switch the assistant on | On/off. Entering a new key and saving turns it on. | Off | Owner |
| AI service | Groq, Google Gemini, OpenRouter, Mistral, Cerebras, retired GitHub Models entry, local Ollama, or a custom compatible service. The retired entry is refused on Save or Test. | Groq | Owner |
| Model | Optional built-in override. Required text for custom services. | Blank, which uses the chosen provider’s default | Owner |
| Custom service address | Required for the custom provider only. Must be a secure web address, or an ordinary web address on this computer or a recognized private network address. | Blank | Owner |
| Service key | Masked input; saved confidentially. Required for the active hosted choices, optional for local and custom services. A changed provider or changed custom address does not reuse the old key. | Blank | Owner |
| Saved key hint | A short identifying fragment of the stored key, displayed instead of the full value. | Blank | Generated on Save |

| Provider choice | Built-in model at the reviewed version |
| --- | --- |
| Groq | openai/gpt-oss-120b |
| Google Gemini | gemini-3.5-flash-lite |
| OpenRouter | openrouter/free |
| Mistral | mistral-small-latest |
| Cerebras | gpt-oss-120b |
| Local Ollama | qwen3:4b |
| Custom service or retired GitHub Models | No default |

Provider guidance and test outcomes can vary. The app shows the current provider’s getting-started instructions and optionally opens its service page. Test AI checks entered values without saving. A custom service needs an explicit model. See [AI features](#ai-features).

### Appearance and performance (5)

| Setting | What it does | Default | Who changes it |
| --- | --- | --- | --- |
| Appearance preset | Immediately applies one of seven named presets. | First preset | Owner |
| Lite mode | Auto, On or Off. Auto enables Lite mode on a computer reporting at most two processors or approximately 4 GB of memory. | Auto | Owner |
| Navigation preference | Saves either presentation choice for signed-in work when the user changes it. | Reduced navigation presentation | Signed-in staff |
| Operating-system appearance preference | Retained setting. Current startup applies a single fixed presentation. | System | No exposed edit action |
| Legacy collapsed navigation preference | Retained setting. Current controls use the saved navigation preference instead. | Off | No current edit action |

### Updates (2)

| Setting | What it does | Default | Who changes it |
| --- | --- | --- | --- |
| Update source | Release folder or address configured outside the visible Settings controls. No custom source uses the built-in source. | Blank | Installation or support only |
| Check automatically | Allows the normal background check after sign-in. Check now is a separate action. | On | No exposed edit action |

About shows version, data location and update status. It offers manual update checks, data folder, logs, a support file, and Uninstall VetPOS. Uninstall offers optional data removal separately and retains a safety copy under the conditions described in the [uninstall specification](#uninstall-vetpos).

### Receipt design

The saved design is separate from the 34 counted settings. A design contains ten receipt-level values, counting the ordered component list once and counting each print allowance separately. Shared shop details, paper width, cut, drawer and copies retain the same settings and meanings listed above. Edits are owner-only.

| Receipt-level value | Allowed values and effect | Default |
| --- | --- | --- |
| Receipt component sequence | One or more known components, including visible Items and Total. Editing can temporarily leave the design invalid. | Classic design |
| Opening receipt message | Optional free text, included where the design refers to it. | Blank |
| Closing receipt message | Optional free text, included where the design refers to it. | Thank you! Please come again. |
| Paper feed before contents | Whole number of lines; exposed in the editor. The printer output uses 1–5 for a positive number. | 0 |
| Paper feed after contents | Whole number of lines; exposed in the editor. Nonnegative values add to the normal printer feed. | 0 |
| Two horizontal print allowances | Two stored values. No manual editor controls were found for them. | Each 0 |
| Two stored baseline text settings | Two stored type preferences. No manual editor controls were found for them. | Built-in defaults |
| Show COPY on a reprint | On/off. Controls the COPY indicator behavior. | On |

#### Component inputs

| Applies to | Editable fields and allowed values | Typical component defaults |
| --- | --- | --- |
| Every component | Optional custom name, included/excluded, locked/unlocked, sequence, print condition. Conditions cover every bill, cash, card payment, bank payment, discounted bill, changed price, reprint, or original print. | Included, unlocked, every bill |
| Text | Text with optional field insertion, format choices, emphasis, underlining, reverse printing and uppercase. | New text; standard formatting |
| Paired text | Two text entries, a choice of 50/50 or 70/30, field insertion, and emphasis. | Bill number and date/time; 50/50 |
| Logo | Logo-only or a logo with shop text; four arrangements, three magnifications, thermal monochrome preference, associated text and placement. | Logo alone, middle magnification, monochrome on |
| Divider | Dashed, double, dotted or star pattern. Thickness 1 or 2. | Dashed, 1 |
| Space | Blank lines, 1–5. | 1 |
| Items | One or two lines per item, text format, numbering, unit price, discounts, barcodes, and medicine batch/expiry. | Two lines; unit price and discounts on; numbering, barcode and batch/expiry off |
| Total | Emphasis, subtotal, discounts, rounding, and optional tax percentage. | Emphasis, subtotal and discounts on; rounding and tax off, tax 0% |
| Payment | Include cash, card payment, change or balance due. | All four on |
| Item count and You saved | Common component settings. The values come from bill data. | Included if present in the chosen design |
| Bill barcode | Encoded text, placement and three magnifications. | Bill number and middle magnification |
| QR code | Link or text, placement and three magnifications. | Example WhatsApp destination on manual add, middle magnification |
| Signature | Signature label. | Customer signature |

Available insertable fields are shop name, address, phone, email, both receipt messages, bill number, date and time together or separately, cashier, customer, bill total, item count, paid-by method and bill note.

Stored component options without dedicated controls include second-text placement, line spacing, divider character, metric spacer value, item name/quantity/total inclusion, and a separate price-change display option. Their treatment varies by rendering path. The printed tax is computed from the total as total × tax percentage ÷ (100 + tax percentage), then rounded to cents. The receipt option does not change the amount collected in Billing. Preview mode, data source and magnification are temporary editor options. A separate draft and saved versions support recovery.

### Other configurable work

Users save a name, unique username, role, PIN and active status per account. These are account data rather than shop settings. See [Users, roles and permissions](#users-roles-and-permissions). Label stock, copies and which details to include apply to the current label job. Report filters and live Billing choices apply to the current work.

**CONFLICT:** About exposes Check now, but a manually editable update source is absent from its visible controls. A stored general appearance choice exists, while current startup applies a fixed appearance.

**UNKNOWN:** Runtime validation of printer-specific output and the visible effect of advanced receipt values that lack manual controls.

## Alerts and notifications

Temporary messages acknowledge actions or explain a problem. Up to three can be present at once. Most expire after 3.5 seconds and errors after 6 seconds. A pointer resting on a message can extend its life, and selecting it dismisses it. Field validation can remain until corrected or cancelled. Confirmations wait for a choice. Braces indicate values supplied during use.

### Notifications

| Trigger | Wording | Who sees it | What they can do |
|---|---|---|---|
| No current notice | “All clear” and “Nothing needs attention: stock and backups are fine.” | Signed-in users | Close Notifications. Backup notices are owner-only. |
| At least one product with zero or less stock meets the reorder rule | “{count} product(s) out of stock” | Signed-in users | Open the low-stock product list. The detail gives up to three distinct names. |
| At least one product with positive stock meets the reorder rule | “{count} product(s) running low” | Signed-in users | Open the low-stock product list. The detail names up to three products and quantities. |
| At least one bill has been held over two hours | “{count} bill has / bills have been on hold for over 2 hours” and “Recall and finish them, or discard them (F9 on the billing screen).” | Signed-in users | Open the held-bill list. The wording mentions discarding, but a corresponding action in the recall chooser has not been established. |
| No verified backup record, or last verified record is more than two days old | “No backup yet” or “No backup for more than 2 days” and “Make a backup now (Settings → Backups) so the shop's data is safe.” | Owner | Open Backups and make a backup. |
| Today has price changes, discounts or voids | “{count} price change(s), discount(s) or void(s) today” and “See who gave them in Reports → Discounts & price changes.” | Owner | Open the Changes report. The number counts all recorded actions of these kinds. |

The first refresh occurs 30 seconds after sign-in. The app then checks every three minutes and when Notifications opens. The indicator counts warning and danger entries. Informational entries are still available when that count is zero. Failures to refresh are recorded for support.

### Startup, sign-in and general errors

| Trigger | Wording | Who sees it | What they can do |
|---|---|---|---|
| App or session opening | “Starting VetPOS…”, “Starting services…”, “Opening database…”, “Preparing sign-in…” or “Opening the till for {full name}…” | Person opening the app or signing in | Wait for setup, sign-in or Home. |
| Missing setup information or invalid PIN | “Enter the shop's name.”, “Enter your name.”, “A PIN is 4 to 8 digits.” or “The two PINs are not the same.” | First owner | Correct the stated information. |
| Sign-in requires an account or PIN | “Choose your name.”, “Type your username.”, “Type your PIN.” or “Type your PIN first.” | Person signing in | Provide the missing information. |
| Incorrect credentials | “Wrong username or PIN. {tries} tries left.”, “Too many wrong PINs. Wait 30 seconds.” or “Too many wrong PINs. Try again in {seconds} seconds.” | Person signing in | Correct credentials or wait. |
| Inactive account | “This account is switched off. Ask the owner.” | Person signing in | Ask an owner to reactivate it. |
| Wrong unlock PIN | “Wrong PIN. {tries} tries left.” or “Too many wrong PINs. Wait 30 seconds, or sign in as someone else.” | Locked session user | Wait, retry or switch user. |
| Own PIN update | “The new PINs are not the same.”, “Your current PIN is not right.” or “Your PIN is changed.” | Signed-in user | Correct the entry or continue after success. |
| Less than 500 MB storage available | “The disk is almost full ({available MB} MB free). Backups may fail — free some space.” | Person opening the app | Free disk space. |
| Unsupported system | “VetPOS needs Windows 10 (version 1809 or newer) or Windows 11. Please update Windows.” or “VetPOS needs 64-bit Windows.” | Person opening the app | Dismiss and use a supported computer. |
| Data folder unavailable | “VetPOS cannot create its data folder.” with failure details | Person opening the app | Dismiss and investigate the indicated issue. |
| Damaged shop data and backup found | “The shop's database file is damaged, so VetPOS cannot open it safely.” and “Restore the newest backup ({date or time}) now?” with a reference | Person opening the app | Accept recovery or decline to see the backup location and reference. |
| Automatic recovery fails | “The backup could not be restored automatically. Call support with this number: {reference}” | Person opening the app | Contact support. |
| Other startup failure | “VetPOS could not start” or “VetPOS could not start.” with details and a reference | Person opening the app | Open logs if offered, restart or contact support. |
| Unknown action or load error | “That did not work, but your data is safe. Try again; if it repeats, tell support: {reference}.” or “This could not be loaded ({reference}). Your data is safe.” | User doing the work | Retry or supply the reference. |

Known failures show a specific explanation for busy data, write access, disk full, simultaneous changes, duplicates, missing files, files open in another program, network timeout, low memory, printer problems and Windows blocking the app. Ordinary unexpected errors append “(ref {reference})”. Before temporary messages are available, the app can say “Something did not work, but your bills are safe and you can keep working.” with a reference. Business validation shows its own wording. Background work can log failures without interrupting the user.

### Billing, printing and stock

| Trigger | Wording | Who sees it | What they can do |
|---|---|---|---|
| Saved unfinished draft when Billing first opens | “Restore the unfinished bill?” and “A bill with {count} item(s), {amount}, was not finished (the app closed or the power went off).” | Draft owner | Restore it or start a new bill. |
| Barcode or search misses | “Nothing found for “{text}”. Check the name or scan again.” | Billing user | Retry or search by name. |
| Product removed or inactive | “That product is switched off or was removed.” or ““{name}” can no longer be sold. Remove it from the bill.” | Billing user | Select an active product or remove the item. |
| Stock shortage | “No stock left{price qualifier} for {name}.” or “Only {count} {name} left{price qualifier}.” | Billing user | Change quantity or product. If allowed, the app adds “Selling anyway (allowed in Settings).” Expired stock can also be identified during save. |
| Invalid quantity, price or discount | “Quantity must be at least 1.”, “Type a price like 450 or 450.50.” or the limit-specific validation | Billing user | Correct the input. Price and quantity changes may require adjusting the discount first. |
| Restricted action | “Changing prices needs owner permission.”, “Editing a saved bill needs owner permission.” or “Opening the cash drawer needs owner permission.” | Cashier invoking the action | Ask the owner. The Past bills change flow can separately ask for an owner PIN. |
| Item removal, clearing, or new bill over current items | “Remove this item?”, “Clear the current bill?” or “Start a new bill?” | Billing user | Confirm or cancel. A new bill can first hold the current one. |
| Hold or recall | “Bill held. Press F9 to bring it back.”, “There are no held bills.”, “Finish or hold this bill first, then recall the other one.” or “That held bill is gone (someone recalled it).” | Billing user | Recall, finish current work or cancel. |
| Invalid, partial or incomplete payment | “Every payment must be more than zero.”, “Type an amount like 5000 or 5000.50.” or “Still to pay {amount}.” | Billing user | Correct input or add the remaining payment. |
| Save succeeds | “Bill #{number} saved” or “Bill #{number} saved · change {amount}” | Billing user | Give the indicated change and continue. |
| Printing disabled | “No receipt printer is set up (Settings → Printer).” | User requesting a manual print | Ask the owner to configure a printer. Automatic attempts may skip this warning. |
| Bill saved, printing fails | “The bill is saved, but it did not print. Press F10 to try again.” or the form with printer failure details | Billing user | Check the printer and retry. |
| Old bill edit or return | “Finish this bill first”, “That bill is already cancelled.”, “Change bill {number}?” or “Return items from bill {number}?” | Billing user | Finish or hold the active bill, choose an eligible saved bill and review the confirmation. |
| Owner approval needed | “Owner approval”, “Changing a saved bill needs the owner's PIN.” or “Voiding a bill needs the owner's PIN.” Invalid approval shows “Wrong owner PIN.” | Cashier requesting a protected change | Ask the owner or cancel. |
| Products cannot load or no products match | “Products could not be loaded. Try refreshing the list.” or “No products match. Change the search or the filter, or add a product.” | Products user | Refresh, change search or filter, or add a product. |
| Product change or removal | “Add this product?”, “Save the changes?” or “Remove {name}?” | Product editor, with owner required for removal | Review, confirm or cancel. |
| Stock delivery has invalid or missing details | “Add at least one item.”, “The invoice date is in the future.” or the corresponding product, quantity, pricing, batch, expiry or invoice error | Stock in user | Correct the stated field. |
| Different price on a new delivery | “New price for {product name}” | Stock in user | Choose how the product is sold with both prices present. |
| Label quantity or barcode missing | “Add products and the number of labels first.” or “Some products have no barcode; their labels print without one (use “Give barcode”).” | Labels user | Add quantities, generate a barcode or proceed without a barcode. |
| Reports cannot load or have no sales | “The report could not be loaded. Try refreshing.” or “No sales in this period” | Reports user | Refresh or change the period. |
| Void from Reports | “Void bill #{number}?” and “Write why (e.g. “customer returned all items”).” | Reports user | Supply a reason. A cashier also needs the owner's PIN. The app puts stock back and asks the user to return money separately. |

### Maintenance, receipt design and AI

| Trigger | Wording | Who sees it | What they can do |
|---|---|---|---|
| Backup succeeded | “Backup saved and checked: {file name}” | Owner | Verify the copy in Backups. |
| Restore requested | “Restore this backup?” On success, “Data restored” and “VetPOS will now restart to load the restored data.” | Owner | Confirm replacement. Invalid copies show specific failures before replacement. |
| Update ready | “Update ready. Restart when you finish work.” Later shows “The update installs by itself the next time VetPOS closes.” | Signed-in user | Select Later or Restart now. A failed pre-install backup defers installation. |
| Manual update progress or error | “Checking for updates…”, “Downloading VetPOS {version}…”, “Verifying VetPOS {version}…”, “Backing up your data before restart…” or “Restarting to install the update…” | Owner checking, or signed-in user restarting | Wait, cancel where offered or retry on failure. Automatic check and download errors are background-only. |
| Receipt design fails validation | “The receipt does not show the items bought.” or “The receipt does not show the total.” | Bill editor user | Add missing content or restore a valid design. |
| Invalid AI receipt change | “That change would break your bill, so I did not apply it. ({reason})” | Bill editor user | Change the request or edit manually. A valid preview gives Apply and Discard. |
| Design saved or sent to test printer | “Receipt design saved. New bills print like this.” or “Test receipt sent to the printer.” | Bill editor user | Inspect the design or output. |
| AI off or offline | “The AI assistant is switched off. The owner can switch it on in Settings → AI.” or “AI is offline: the AI service could not be reached. Check the internet connection.” | Assistant user | Ask the owner or check the service connection. Settings errors include missing key, rejected key, model, availability and usage limits. |
| AI change awaits decision | “Check the change below and press Confirm.” Cancel shows “Cancelled. Nothing was changed.” | Owner | Review, confirm or cancel. |
| Speech failed | “No speech was recognised. Try again or type your question.” or “Windows could not hear you. Check the microphone and installed speech language, or type your question.” | Assistant user | Retry, check the device or type. |

The wording catalog contains additional action prompts, empty states, confirmations, results and validation details for each workflow. **UNKNOWN** Live operating-system, printer driver, speech and AI provider wording depends on the environment and response.

## Offline work, updates and backups

Billing, payment records, product and stock work, reports, local printing, settings, account access and backups use the local shop data. Labels need an accessible device. Network printer mode needs a path to that device. Optional AI needs a reachable configured provider. Updates can read from a remote source or an accessible local feed.

### Updates

1. After sign-in the first automatic check becomes eligible after about ten seconds. The till also needs at least ten seconds without keyboard or mouse-button activity and no open dialog, lock or loading operation.
2. The scheduler checks eligibility every five seconds. It ordinarily schedules checks two hours apart. Active use can cancel background work and schedule a five-minute retry. An owner can check manually. Portable copies do not self-update.
3. A downloaded update produces “Update ready. Restart when you finish work.” Restart now first saves the billing draft and verifies a backup before restart. Later dismisses the reminder. On close, the update waits until the draft and pre-update backup are ready. A failed backup defers installation.
4. Automatic failures are logged quietly. A manual failure can provide retry or connection guidance.

### Backups and restoration

- The background scheduler starts after 20 seconds and checks hourly. Daily backups are enabled by default. It creates the current day’s automatic backup when required. On exit, the separate backup check uses a 24-hour cutoff for the latest automatic or manual backup.
- An owner can create one immediately and configure another copy location. Verification is performed before it is listed as successful. The default retention is 30 ordinary backups, configurable from 3 to 365. The five recent special restore and update backups share a retention allowance.
- A restore checks that the requested backup exists and passes verification, then makes a safety copy of the current data before restoring. Old data is brought to the current version. Use the current backup or pre-restore copy if the selected historical backup omits new work.
- Startup recovery can offer the most recently written backup in the standard folder when damage is detected. The damaged files are renamed and retained if the move succeeds. This path is before sign-in and differs from the owner-only Settings restore.

### After interruption

A draft is saved per signed-in user after a short delay when cart data changes. Opening Billing after sign-in can offer to restore it or start new. The last change might not have reached disk. Customer details, unsaved payment composition and full replacement context are outside the draft. Bill editor has separate draft and saved versions. Sales are stored together with stock and payments, and duplicate checkout handling uses the particular cart’s identity. Check history after an interruption before collecting payment again.

## User-visible wording

The entries below preserve app-authored wording, including accessibility names, action names, keyboard hints, validation, confirmations and print text. Braces stand for a value filled in during use. Receipt substitution names retain their original spelling. The notation (s) marks conditional plural spelling and ↵ marks a line break. Examples from user-entered data, AI replies, provider error details and native system dialogs can vary.

The interface wording is in English. The assistant offers English, Sinhala, Tamil and Singlish prompts and asks the service to reply in the user’s language. Receipt text can contain Sinhala and Tamil. Whether a specific printer renders those scripts is **UNKNOWN** without a test print.

### Start, setup, sign-in and lock

- `0`
- `0.0.0`
- `1`
- `2`
- `3`
- `4`
- `5`
- `6`
- `7`
- `8`
- `9`
- `A PIN is 4 to 8 digits.`
- `Add 24 sample products`
- `Cashier`
- `Choose a person instead`
- `Choose your name.`
- `Close`
- `Create and start`
- `Delete`
- `Delete (Backspace)`
- `e.g. Happy Paws Vet Shop`
- `e.g. Ruwan Perera`
- `Enter the PIN for {name}`
- `Enter the shop's name.`
- `Enter your name.`
- `Enter your PIN`
- `Enter your PIN to unlock`
- `My Vet Shop`
- `No`
- `OK`
- `Open logs folder`
- `Opening database…`
- `Opening the till for {full name}…`
- `Owner`
- `owner`
- `Pet food, feed and medicine to try billing. Remove them any time.`
- `PIN`
- `PIN (4–8 digits)`
- `Preparing sign-in…`
- `Press Enter to go to the next box.`
- `Reference for support: {reference}`
- `Restart the computer and open VetPOS again. If it still does not open, send support this reference and the newest file from the logs folder. ↵  ↵ ({error type}: {error details})`
- `Same PIN again`
- `Screen locked`
- `Set up your shop`
- `Shop name`
- `Sign in`
- `Sign in (Enter)`
- `Sign in as someone else`
- `Sign in with a username`
- `Starting services…`
- `Starting VetPOS…`
- `Startup steps completed`
- `The backup could not be restored automatically. Call support with this number: {reference}`
- `The disk is almost full ({value} MB free). Backups may fail — free some space.`
- `The open bill is kept exactly as it was.`
- `The owner account already exists.`
- `The owner's account`
- `The shop`
- `The shop's database file is damaged, so VetPOS cannot open it safely. ↵  ↵ Restore the newest backup ({date or time}) now? ↵  ↵ The damaged file is kept (not deleted) so support can look at it. Reference: {reference}`
- `The shop's database file is damaged, so VetPOS cannot open it safely. ↵  ↵ Your backups are in: ↵ {backups dir} ↵  ↵ Call support and give this number: {reference}`
- `The two PINs are not the same.`
- `This account is switched off. Ask the owner.`
- `Too many wrong PINs. Try again in {seconds} seconds.`
- `Too many wrong PINs. Try again in {wait} seconds.`
- `Too many wrong PINs. Wait 30 seconds, or sign in as someone else.`
- `Too many wrong PINs. Wait 30 seconds.`
- `Two minutes to set up. Everything can be changed later in Settings.`
- `Type your PIN`
- `Type your PIN first.`
- `Type your PIN.`
- `Type your username.`
- `Username`
- `VetPOS`
- `VetPOS cannot create its data folder. ↵  ↵ {error details}`
- `VetPOS could not start`
- `VetPOS could not start. ↵  ↵ {message} ↵  ↵ Reference: {reference}`
- `VetPOS needs 64-bit Windows.`
- `VetPOS needs Windows 10 (version 1809 or newer) or Windows 11. Please update Windows.`
- `v{version}`
- `Welcome to VetPOS`
- `Wrong PIN. {value} tries left.`
- `Wrong username or PIN. {count} tries left.`
- `Yes`
- `You use this PIN to sign in and to unlock the screen. Cashiers get their own PIN later.`
- `Your name`

### Navigation, search and keyboard help

- `+ / −`
- `3*`
- `Activity log`
- `Add a product`
- `Add customer to bill`
- `Add the payment`
- `AI`
- `AI Assistant`
- `AI assistant panel`
- `App`
- `Ask AI on this page (Ctrl+J)`
- `Ask the AI assistant`
- `Back to the scan box`
- `Backup now`
- `Backup saved: {file name}`
- `Barcode adds at once; a name shows a list (↑↓ Enter)`
- `Bill discount`
- `Bill editor`
- `Billing`
- `Billing — Bill & Menu`
- `Billing — Item Row`
- `Billing, Stock in, Products, Reports, Bill editor, Settings, AI, Labels`
- `C / K / B`
- `Cash / card / bank transfer`
- `Change my PIN`
- `Change price (this bill only)`
- `Change quantity`
- `Check product price`
- `Choose a line on the bill`
- `Clear bill (asks to confirm)`
- `Close`
- `Close / cancel / back`
- `Ctrl+0`
- `Ctrl+1`
- `Ctrl+1 … Ctrl+8`
- `Ctrl+2`
- `Ctrl+3`
- `Ctrl+4`
- `Ctrl+5`
- `Ctrl+6`
- `Ctrl+7`
- `Ctrl+8`
- `Ctrl+B`
- `Ctrl+J`
- `Ctrl+K`
- `Ctrl+L`
- `Ctrl+N`
- `Ctrl+S`
- `Ctrl+Shift+L`
- `Del`
- `Edit last bill in Past bills (owner)`
- `Enter`
- `Esc`
- `Everywhere`
- `Exact cash and finish`
- `Expand menu (Ctrl+B)`
- `F1`
- `F10`
- `F7`
- `F9`
- `Find a bill / reprint / void`
- `Find any screen or action (Add customer in Billing)`
- `Go to Home`
- `Go to {title}`
- `Hold bill`
- `Home`
- `Home (Ctrl+0)`
- `Home — overview, quick tiles and shop alerts`
- `Item discount`
- `Keyboard shortcuts`
- `Labels`
- `Lock / switch cashier or log out`
- `Lock screen`
- `Lock screen / switch cashier`
- `Lock the screen (in Billing: Open last bill)`
- `Log out`
- `Low stock list`
- `Menu / Shift+F10`
- `Narrow menu (Ctrl+B)`
- `New bill`
- `Next field`
- `Notifications`
- `OK in dialogs, next field in forms`
- `One more / one less`
- `Open cash drawer (owner)`
- `Open right-click menu`
- `Pages`
- `Past bills: print again or change`
- `Past bills: search, reprint, edit or return items`
- `Pay and print`
- `Paying (F12) & Forms`
- `Print barcode labels`
- `Products`
- `Profit report`
- `Recall a held bill`
- `Recall held bill`
- `Receipt`
- `Remove item`
- `Reports`
- `Reprint last bill (COPY)`
- `Reprint the last bill`
- `Save`
- `Search`
- `Search (Ctrl+K)`
- `Settings`
- `Stock in`
- `Tab / Enter`
- `then scan or Enter: add 3`
- `This shortcuts list`
- `Today's sales`
- `Toggle sidebar width`
- `Type a screen or an action…`
- `Type amount, Enter`
- `Type or scan`
- `User menu`
- `VetPOS`
- `VetPOS {value}`
- `{recall held} / {recall held alt}`
- `↑ ↓`

### Account and PIN changes

- `A username is 2 to 40 letters or numbers (no spaces).`
- `Change my PIN`
- `Change PIN`
- `Current PIN`
- `Enter the person's name.`
- `Keep at least one active owner, or nobody can change settings.`
- `New PIN`
- `New PIN again`
- `Please sign in again.`
- `That user no longer exists.`
- `The new PINs are not the same.`
- `The username "{username}" is already used.`
- `Your current PIN is not right.`
- `Your PIN is 4 to 8 digits. Nobody else can see it.`
- `Your PIN is changed.`

### Home

- ` item(s) · `
- ` units · expires `
- `Add new stock when goods arrive`
- `AI Assistant`
- `All bills`
- `Ask questions about your shop`
- `Bill #`
- `Bill editor`
- `Billing`
- `Bills today`
- `Check products`
- `Ctrl+1`
- `Design receipt layout and logo`
- `Expiry`
- `Food, medicine, extras and prices`
- `Held: `
- `Home`
- `Labels`
- `Low stock`
- `Make a sale and print the bill`
- `Needs attention`
- `New sale`
- `No bills yet. Start a sale.`
- `Print price and shelf labels`
- `Products`
- `Receipt`
- `Reorder at {value}`
- `Reports`
- `Rs {sales}`
- `Sales today`
- `Sales, profit and stock reports`
- `Settings`
- `Shop details, printer and backups`
- `Start a sale`
- `Stock in`
- `Stock levels and expiry dates look healthy.`
- `Today`
- `{}{value} left`

### Billing and item actions

- ` ({expired} more expired.)`
- ` at {amount}`
- ` found`
- ` in stock`
- ` left`
- ` {expired} expired — take them off the shelf.`
- `"{name}" can no longer be sold. Remove it from the bill.`
- `% off`
- `A bill can have at most 300 lines.`
- `A bill with {count} item(s), {amount}, was not finished (the app closed or the power went off).`
- `A discount can have at most two decimals.`
- `A discount cannot be more than 100%.`
- `A discount cannot be negative.`
- `A price can have at most two decimals.`
- `A price cannot be negative.`
- `Add an item to the bill first.`
- `Add at this price`
- `Add customer`
- `Add note to bill`
- `add to bill`
- `All keys`
- `All {count} item(s) will be removed from this bill.`
- `Amount due`
- `Apply`
- `Ask AI`
- `Ask AI about this bill or products (Ctrl+J)`
- `Back to the shelf price.`
- `Barcode or product name`
- `Batch {value if applicable} · {exp} · {qty on hand} left · {amount}`
- `Bill #`
- `Bill #{number} saved`
- `Bill #{number} saved · change {amount}`
- `Bill discount`
- `Bill discount ({value})`
- `Bill held. Press F9 to bring it back.`
- `Bill note (prints if receipt has {note})`
- `Bill note removed.`
- `Bill note saved.`
- `Bill {number} ({amount}) is cancelled and kept in the records. Its items open as a new bill so you can fix them and take payment again. The customer has already paid {amount}: take or give back only the difference.`
- `Bill {number} ({amount}) opens so you can remove returned items and keep or refund the rest. Stock goes back automatically and the edit is logged.`
- `Bill {number} is open. Update lines, then press F12.`
- `Cash drawer opened.`
- `Change`
- `Change bill {number}?`
- `Change price`
- `Change quantity`
- `Changed: replaced by a new bill`
- `Changing a saved bill needs the owner's PIN.`
- `Changing prices needs owner permission.`
- `Check product price`
- `Checks price and stock without adding the item to the bill.`
- `choose`
- `Clear bill`
- `Clear the current bill?`
- `Close`
- `close`
- `Continue`
- `Ctrl+D`
- `Ctrl+Del`
- `Ctrl+E`
- `Ctrl+J`
- `Ctrl+K`
- `Ctrl+N`
- `Ctrl+P`
- `Ctrl+Shift+L`
- `Current bill`
- `Customer cleared.`
- `Customer name`
- `Customer set: {value if applicable}`
- `Customer: {list of values}`
- `Del`
- `Discount`
- `Discount is more than the bill of {amount}.`
- `Discount is more than the line total of {amount}.`
- `Discount {amount}  ·  new total {amount}`
- `Discount — {name}`
- `Done`
- `Edit bill`
- `Edit last bill`
- `Editing bill {number}. The customer already paid {amount}.`
- `Enter`
- `Esc`
- `Exp {date or time}`
- `Expires {date or time}`
- `F1`
- `F10`
- `F12`
- `F2`
- `F3`
- `F4`
- `F5`
- `F6`
- `F7`
- `F8`
- `F9`
- `Finish or hold this bill first, then recall the other one.`
- `Finish this bill first`
- `Held`
- `Held bills`
- `Hold`
- `Hold bill`
- `Hold the current bill first (so you can recall it later)`
- `Hold this bill`
- `Item`
- `Item discount`
- `Item discounts`
- `Lock screen`
- `Look up`
- `Matches for "{value}"`
- `Name or note (optional)`
- `New`
- `No batch records on hand.`
- `No batches available for this item.`
- `No discount.`
- `No expiry`
- `No expiry date`
- `No product found for "{query}".`
- `No receipt printer is set up (Settings → Printer).`
- `No sellable batches on hand.`
- `No stock left{price qualifier} for {name}.`
- `No stock left{price qualifier} for {name}. {optional expired-stock message}`
- `Not enough stock for {name}: only {have} left{price qualifier}. {optional expired-stock message}`
- `Nothing found for “{text}”. Check the name or scan again.`
- `OK`
- `Only `
- `Only the owner can change products or stock with the AI.`
- `Only the owner can change stock by hand.`
- `Only the owner can remove products.`
- `Only {count} {name} in stock.`
- `Only {value} {name} left{price qualifier}.`
- `Open cash drawer`
- `Open for return`
- `Opened bill #{number} for item return`
- `Opening the cash drawer needs owner permission.`
- `Optional customer name or phone for this bill.`
- `Out of stock`
- `Owner approval`
- `Owner permission needed`
- `Past bills`
- `Pay`
- `Pay  {amount}`
- `Pay or hold (F8) the bill on screen, then open the old bill again.`
- `Phone number`
- `Pick batch — {name}`
- `Pick the bill to bring back to the till.`
- `Press F2 anytime to jump to the scan box · right-click for extra actions`
- `Previous bill put on hold.`
- `Price`
- `Price changed to {amount} for this bill.`
- `Price changed {amount} → {amount}`
- `Price for this bill (Rs)`
- `Price lookup`
- `Price — {name}`
- `Print again`
- `Product details not found.`
- `Qty`
- `Quantity cannot be more than {count}.`
- `Quantity must be at least 1.`
- `Quantity — {name}`
- `Recall bill`
- `Remove`
- `Remove discount`
- `Remove item`
- `Remove this item?`
- `Replaces bill {number}`
- `Reprint`
- `Reprint last bill`
- `Restore bill`
- `Restore the unfinished bill?`
- `Return / refund: opened for adjusted bill`
- `Return items from bill {number}?`
- `Returning items from bill {number}. Remove returned lines, then press F12.`
- `Rs`
- `Rs off each`
- `Rs off the bill`
- `Rs off the line`
- `Save`
- `Save note`
- `saved`
- `Scan a barcode or type a product name`
- `Scan or search`
- `Scan the next item to start a new bill`
- `Select which batch/price to use for this line.`
- `Selected batch at {amount}.`
- `Set quantity`
- `Shelf price {amount}. This changes the price on this bill only; it is saved with your name.`
- `Shelf price: {amount} · Stock: {stock qty}`
- `Start a new bill?`
- `Start new`
- `Subtotal`
- `Tab changes the type · type 10% for a percentage · empty or 0 removes it`
- `That bill is already cancelled.`
- `That held bill could not be read.`
- `That held bill is gone (someone recalled it).`
- `That price is too large.`
- `That product is switched off or was removed.`
- `The bill after item discounts is {amount}.`
- `The bill discount ({amount}) is more than the bill of {amount}.`
- `The bill is already empty.`
- `The bill is empty.`
- `The bill is not fully paid. Still to pay: {amount}.`
- `The bill is saved, but it did not print. Press F10 to try again.`
- `The bill is saved, but it did not print. {error details} Press F10 to print again.`
- `The current bill has items on it.`
- `The customer can come back; press F9 to bring the bill back.`
- `The discount ({amount}) is more than the line total of {amount}.`
- `There are no held bills.`
- `There is nothing to hold.`
- `This item is in stock at more than one price. The first one is the older stock.`
- `Total`
- `Type a percentage like 10% or 12.5%.`
- `Type a price like 450 or 450.50.`
- `Type a whole number, 1 or more.`
- `Type an amount like 100 or a percentage like 10%.`
- `Use batch`
- `Which price? — {name}`
- `Wrong owner PIN.`
- `{amount} each`
- `{amount} off each (−{amount})`
- `{amount} · {qty on hand} left`
- `{count} item(s) · held {time} by {held by}`
- `{count} item(s) · {count} unit(s)`
- `{error details} The bill discount was removed.`
- `{err} Change the discount first.`
- `{e} Remove the discount first.`
- `{message} Selling anyway (allowed in Settings).`
- `{msg} Selling anyway (allowed in Settings).`
- `{name} — {amount} ({sellable qty} in stock)`
- `{name}: {amount}`
- `{name}: {shortage} sold without stock.`
- `{qty available} in stock`
- `{qty} at {amount}`
- `{qty} × {amount} = {amount}`
- `{qty} × {name}`
- `{sign}Rs {text}`
- `{value if applicable} · {amount}`
- `{value} off (−{amount})`
- `↑↓`

### Past bills and last bill

- `  (shelf {amount})`
- `  ·  discount − {amount}`
- `Bill #`
- `Bill #, customer or item (e.g. 1024)`
- `Bill #{number}`
- `Bill discount`
- `Bill {number} is already voided.`
- `Bill {number} sent to the printer.`
- `Change given`
- `Choose a bill on the left to inspect its items, print a copy, edit, or return items.`
- `Close`
- `Edit bill`
- `Edit mode active — pick Edit bill or Return items below to load this bill into Billing (original bill is logged).`
- `Edit mode — review the bill below and choose Edit bill or Return items.`
- `Editing a saved bill needs owner permission.`
- `Enter`
- `Esc`
- `F2`
- `F4`
- `Item discounts`
- `Last 30 days`
- `Last 7 days`
- `Last bill #{number}`
- `No bills for these days.`
- `No bills match "{text}".`
- `Note: {note}`
- `Paid`
- `Paid by {value}{reference}`
- `Past bills`
- `Reprint`
- `Reprint (COPY)`
- `Requires owner approval PIN`
- `Return items`
- `Rs {value}`
- `Search by bill number, customer or item. Reprint, edit, or return items.`
- `Subtotal`
- `That bill could not be found.`
- `That bill no longer exists.`
- `There is no bill to edit yet.`
- `There is no bill to print yet.`
- `There is no saved bill yet.`
- `Today`
- `Total`
- `Total: {amount} · Paid: {amount} · Change: {amount}`
- `Voided`
- `Voided {date or time} by {voided by}: {void reason}`
- `Voiding a bill needs the owner's PIN.`
- `Write why the bill is voided.`
- `Yesterday`
- `{date or time} · Cashier: {cashier}`
- `{date or time} · Cashier: {cashier} {optional void status}`
- `{qty} × {amount}`
- `{qty} × {name} — {amount}`
- `− {amount}`

### Take payment

- `  ({reference})`
- `%`
- `A payment can have at most two decimals.`
- `B`
- `Back to bill`
- `Bank`
- `Bank transfer`
- `Bill discount`
- `C`
- `Card`
- `Card and bank payments cannot be more than the bill of {amount}.`
- `Cash`
- `Cash received (Enter alone = exact {amount})`
- `Cash received for the rest ({amount})`
- `Change to give`
- `Change {amount}`
- `Enter`
- `Esc`
- `Every payment must be more than zero.`
- `Exact amount`
- `Item discounts`
- `K`
- `None`
- `Only {amount} received. Still to pay {amount}: type more cash, or press K (card) or B (bank) for the rest.`
- `Paid by`
- `Paid in full`
- `Paid so far`
- `Pay and print`
- `Paying part by card and part in cash? Choose Card, type the card amount, press Enter, then take the rest in cash.`
- `Percent off the whole bill. Press Enter to apply.`
- `Percent off, e.g. 10`
- `Reference or last 4 digits (optional)`
- `Remove the bill discount`
- `Remove this payment`
- `Rs`
- `Rupees off the whole bill. Press Enter to apply.`
- `Rupees off, e.g. 200`
- `Still to pay`
- `Still to pay {amount}.`
- `Still to pay {amount}. Type the amount received, or press F12 to take the rest in cash.`
- `Subtotal`
- `Take payment`
- `That amount is too large. Check it again.`
- `To pay`
- `Total to pay`
- `Type an amount like 5000 or 5000.50.`
- `{count} item(s), {count} unit(s)`
- `{percentage}%`
- `{value} amount`
- `{value} {amount} added. Still to pay {amount} in cash: type the cash received.`
- `− {amount}`

### Products, category, expiry and stock correction

- `"{name}" already exists.`
- `"{name}" is already removed from sale. It stays only because old bills use it.`
- `0`
- `A product called "{name}" already exists.`
- `Add`
- `Add product`
- `Add these products: `
- `Add this product?`
- `Add with AI`
- `All products`
- `Bag`
- `Barcode`
- `Batch {value if applicable} · {received} · {qty on hand} on hand. Use a minus to take units off.`
- `Bolus`
- `Bottle`
- `Box`
- `Capsule`
- `Category`
- `Change (e.g. -2)`
- `Change count`
- `Change expiry date`
- `Change stock of this batch`
- `Chewable tablet`
- `Choose a category.`
- `Close (Esc)`
- `Cost price (Rs)`
- `Ctrl+N`
- `Ctrl+S`
- `Current price`
- `Drops`
- `e.g. 1% w/v`
- `e.g. damaged bag, counted wrong`
- `e.g. Dogs, cats · Cattle, goats · Poultry`
- `e.g. Ivermectin`
- `e.g. Royal Canin Kitten 2 kg`
- `Enter a category name (60 letters at most).`
- `Enter a name (60 letters at most).`
- `Enter moves to the next box · on the last box Enter saves`
- `Enter the product name (with the pack size, e.g. "Whiskas Adult 1.2 kg").`
- `Expired stock`
- `Expired {date or time}`
- `Expired {value} day{value if applicable} ago`
- `Expires soon`
- `Expires today`
- `Expires {date or time}`
- `Expiry date`
- `Expiry date changed.`
- `For sale (switch off to hide it from billing)`
- `For which animals`
- `Form`
- `Generate`
- `Generic name (active ingredient)`
- `How many`
- `If it was never sold or stocked, it is deleted. If it has bills or stock history, it is taken off sale instead: old bills and reports keep it, and you can switch it on again under Switched off.`
- `In stock`
- `Injection`
- `Kg`
- `Leave it empty if this stock does not expire.`
- `Leave the date empty if it does not expire. Later stock gets its own date in Stock in.`
- `Loading products…`
- `Low stock`
- `Low stock (`
- `Make a new one`
- `Make a scannable in-store barcode`
- `More barcodes (comma between)`
- `Name`
- `Name (with pack size)`
- `New`
- `New category`
- `New product`
- `no expiry`
- `No expiry date`
- `No products match. Change the search or the filter, or add a product.`
- `No stock yet. Add it in Stock in (Ctrl+2).`
- `Nothing here`
- `Ointment / cream`
- `Older price`
- `Only the owner can remove products.`
- `Only {qty on hand} left in this batch.`
- `Opening stock`
- `Opens the AI chat: describe or paste products in any words, check the card, Confirm`
- `Oral liquid`
- `Oral powder`
- `Out of stock`
- `Pack`
- `Piece`
- `Premix (feed)`
- `Price`
- `Prices can have at most two decimals.`
- `Prices cannot be negative.`
- `Product`
- `Products`
- `Products could not be loaded`
- `Products could not be loaded. Try refreshing the list.`
- `Reason`
- `received {date or time}`
- `Remove`
- `Remove product`
- `Remove this product`
- `Remove {name}?`
- `Reorder level`
- `Replace the barcode?`
- `Sachet`
- `Save`
- `Save change`
- `Save date`
- `Save product`
- `Save the changes?`
- `Saved. Type the next product.`
- `Saved: {value}`
- `Saved: {value} with {opening} in stock`
- `Scan it here, or Generate`
- `Search by name or barcode`
- `Selling price (Rs)`
- `Shampoo`
- `Spot-on`
- `Spray`
- `Status`
- `Stock`
- `Stock changed and logged.`
- `Stock now is a whole number, like 12.`
- `Stock on hand:`
- `Stock you have now (optional)`
- `Strength`
- `Strip`
- `Switched off`
- `Tablet`
- `That barcode is already used by "{clash}".`
- `That batch no longer exists.`
- `That price is too large.`
- `That product no longer exists.`
- `The barcode is too long.`
- `The name is too long (120 letters at most).`
- `The reorder level cannot be negative.`
- `The reorder level is a whole number (0 = no warning).`
- `This expiry date has already passed. Pick the date printed on the pack.`
- `This is a medicine`
- `This product already has {barcode}.`
- `Tin`
- `Tube`
- `Two prices on hand: cashier chooses at billing`
- `Two prices on hand: old price sells first`
- `Type a number like -2 or 5.`
- `Type how many you have now, so the expiry date is saved with them.`
- `Type the prices like 450 or 450.50.`
- `Unit`
- `units`
- `Vaccine`
- `Write why the stock is changed (e.g. "expired, thrown away").`
- `{d} day{value if applicable} left`
- `{name} deleted.`
- `{name} taken off sale (it has history). Find it under Switched off.`
- `{qty on hand} units · {received}. Pick the date printed on the pack.`
- `{value} · {price}`
- `· batch`
- `· sells at`

### Stock in and suppliers

- ` · below cost!`
- `A product on this delivery no longer exists.`
- `Add at least one item.`
- `Add supplier`
- `Address`
- `Ask at billing`
- `Batch no. (optional)`
- `Billing sells the old stock first at its old price, then the new price, by itself.`
- `Change all stock to {amount}`
- `Choose what to do with the old price of: {list of values}`
- `Cost`
- `Ctrl+S`
- `e.g. INV-2231`
- `Enter the supplier's name.`
- `Expiry date`
- `GRN-{number}`
- `in stock`
- `Invoice date`
- `Invoice no. (optional)`
- `Invoice {invoice no} from {name} is already entered.`
- `Keep the old price until the old stock is sold`
- `Last time: {date or time}`
- `Line {value}: `
- `line(s) ·`
- `Name`
- `New price for {product name}`
- `New supplier`
- `No date = does not expire`
- `No deliveries yet`
- `No items yet`
- `No product matches “{text}”. Add it in Products first.`
- `No supplier`
- `Old and new stock sell at the new price from now.`
- `Phone`
- `Product`
- `Qty`
- `Quantity must be a whole number, 1 or more.`
- `Recent deliveries`
- `Remove line`
- `Same as last time. Change it if the new stock has a different date.`
- `Save delivery`
- `Saved deliveries appear here.`
- `Scan or search a product above, then type the quantity and prices.`
- `Scan or type a product to add it`
- `Selling`
- `Stock in`
- `Supplier (optional)`
- `Supplier added.`
- `That product no longer exists.`
- `That supplier no longer exists.`
- `The expiry date printed on the pack. Leave empty if it does not expire.`
- `The invoice date is in the future.`
- `The supplier "{name}" already exists.`
- `This expiry date has already passed. Pick the date printed on the pack.`
- `Total`
- `Type the cost price.`
- `Type the selling price.`
- `units ·`
- `Use this`
- `When this item is scanned, the cashier picks the price each time.`
- `{name}: {error}`
- `{number} saved: {units} units in stock, {amount}.`
- `{number}batch number is too long.`
- `{number}choose the product.`
- `{number}prices can have at most two decimals.`
- `{number}prices cannot be negative.`
- `{number}quantity is too large.`
- `{number}quantity must be 1 or more.`
- `{number}the expiry date {date or time} has already passed.`
- `{qty on hand} are still on the shelf at {old}. The new delivery sells at {amount}. What should billing do?`
- `{value}% margin{value if applicable}`

### Labels

- `2000000000015`
- `A4 sheet · 24 labels (70 × 37 mm)`
- `A4 sheet · 40 labels (52.5 × 29.7 mm)`
- `A4 sheet · 65 labels (38.1 × 21.2 mm)`
- `Add products and the number of labels first.`
- `Barcode`
- `Choose products, check the preview, then print.`
- `Clear the list`
- `Ctrl+P`
- `Give barcode`
- `Label printer roll · 38 × 25 mm`
- `Label printer roll · 50 × 25 mm`
- `Labels`
- `No labels yet`
- `No product matches “{text}”.`
- `On each label`
- `Paper`
- `Preview (first page)`
- `Price`
- `Print labels`
- `Product`
- `Product name`
- `Remove`
- `Royal Canin Kitten 2 kg`
- `Rs {amount}`
- `Scan or search products above. The number of labels starts at the stock on hand.`
- `Scan or type a product to add its labels`
- `Shop name`
- `Some products have no barcode; their labels print without one (use “Give barcode”).`
- `That product no longer exists.`
- `VetPOS labels`
- `{count} label(s) sent to {name}.`
- `{labels} label(s)`
- `{labels} label(s) · {count} sheet(s)`
- `{name} now has barcode {barcode}. It scans at billing.`

### Reports and exports

- ` by day`
- ` by hour`
- ` by month`
- ` of `
- `%`
- `Activity`
- `Activity log`
- `Activity log: everything that happened, and who did it`
- `Add expiry dates in Stock in to see them here.`
- `After`
- `All products`
- `Already expired`
- `As of {date or time}`
- `At cost`
- `at or below reorder level`
- `At price`
- `Average bill`
- `Backup`
- `Batch price`
- `Before`
- `Bill`
- `Bill #`
- `Bill #{number} sent to the printer.`
- `Bill #{number} voided. Stock is back.`
- `Bill discount`
- `Bill held`
- `Bill number (finds it on any date)`
- `Bill saved`
- `Bill voided`
- `BILL_CLEAR`
- `BILL_NOTE`
- `Bills`
- `By cashier`
- `By payment`
- `Cashier`
- `Category`
- `Change`
- `Choose a bill`
- `Click a product to see its sales graph`
- `Completed`
- `Cost`
- `Day`
- `Details`
- `Details (old → new)`
- `Discount −`
- `Discounts`
- `Discounts & prices`
- `Discounts and price changes`
- `Discounts given`
- `Events`
- `Every product is above its reorder level.`
- `Excel file`
- `Expired`
- `Expired `
- `Expires`
- `Expires `
- `Expires in 60 days`
- `Expiring soon (sell first) and expired (take off the shelf)`
- `Export Excel`
- `Export PDF`
- `Find product sales`
- `From`
- `How much was sold: pick a day, week, month or year`
- `in stock`
- `Item discount`
- `Its items, payments and actions show here.`
- `Last month`
- `last month`
- `last week`
- `last year`
- `left · reorder at`
- `Low and out of stock`
- `Low stock`
- `Low stock & expiry`
- `Low stock and expiry`
- `Low stock, and stock that expires in the next 60 days`
- `Margin`
- `Money`
- `Month`
- `N0`
- `No bills`
- `No bills in these dates. Type a bill number to find any bill.`
- `No changes in this period`
- `No data for this period.`
- `No products match. Try another name or barcode.`
- `No receipt printer is set up (Settings → Printer).`
- `No sales in this period`
- `No sales {compare name}`
- `not counted`
- `Nothing expires soon`
- `Nothing is low`
- `OPEN_DRAWER`
- `Out of stock`
- `Owner approval`
- `Paid by`
- `PDF file`
- `PDF file|*.pdf`
- `Pick another date or product.`
- `Pick dates`
- `Point at a bar to see the exact amount.`
- `Price changed from`
- `Price changed on bill`
- `Price changes on bills`
- `Price changes, discounts and voids are listed here with who did them.`
- `Printed {date or time}`
- `Product`
- `Product price`
- `Product saved`
- `Product:`
- `PRODUCT_REMOVE`
- `Products`
- `Profit`
- `Qty`
- `Reason`
- `Reorder at`
- `Report could not be loaded`
- `Reports`
- `Reprint`
- `Restore`
- `RETURN_ITEM`
- `Sales`
- `Sales appear here as soon as bills are saved.`
- `Saved {file name}`
- `Search the log`
- `Settings changed`
- `Sign-ins`
- `Signed in`
- `Sold without stock`
- `Status`
- `Stock`
- `Stock adjusted`
- `Stock on hand`
- `Stock received`
- `Stock value`
- `Subtotal`
- `System`
- `The bill ({amount}) stays in the records marked VOIDED and its items go back into stock. Give the money back to the customer.`
- `the day before`
- `the period before`
- `The report could not be loaded. Try refreshing.`
- `The report could not load`
- `This month`
- `This product has no completed sales today.`
- `This week`
- `Time`
- `to`
- `Today`
- `Today's sales`
- `Total`
- `Try again`
- `Type a product name or scan a barcode`
- `Units`
- `Units / bills`
- `Units on hand`
- `Units sold`
- `units · batch`
- `units: sell these first`
- `units: take them off the shelf`
- `User changed`
- `Value at cost`
- `Value at price`
- `Value at selling price`
- `VetPOS · page `
- `Void bill`
- `Void bill #{number}?`
- `Void reason: {value}`
- `Voided`
- `Voided bills`
- `Voiding a bill needs the owner's PIN.`
- `Voids`
- `Week`
- `Week of {date or time} - {date or time}`
- `What`
- `When`
- `Who`
- `Working out the report…`
- `Write why (e.g. "customer returned all items").`
- `Wrong owner PIN.`
- `Wrong PIN`
- `Wrong PINs`
- `Year`
- `Yesterday`
- `{bills} bill(s)`
- `{date or time} - {date or time}`
- `{date or time} – {date or time}`
- `{long label}:  {amount}  ·  {bills} bill(s)`
- `{long label}:  {units} sold  ·  {amount}`
- `{margin percent}%`
- `{margin percent}% margin`
- `{name}: sales`
- `{stock qty} left in stock`
- `{time} - {time}`
- `{title} {date or time}{value if applicable}`
- `{value if applicable} {value}% than {compare name} ({amount})`
- `· by`
- `— By cashier —`
- `— By payment —`
- `— Products —`

### Notifications

- `All clear`
- `backup`
- `Make a backup now (Settings → Backups) so the shop's data is safe.`
- `No backup for more than 2 days`
- `No backup yet`
- `Nothing needs attention: stock and backups are fine.`
- `Notifications`
- `Recall and finish them, or discard them (F9 on the billing screen).`
- `See who gave them in Reports → Discounts & price changes.`
- `{additional count} more`
- `{changes} price change(s), discount(s) or void(s) today`
- `{count} product(s) out of stock`
- `{count} product(s) running low`
- `{name} ({stock qty})`
- `{old held} bill( has / s have) been on hold for over 2 hours`

### Settings and maintenance

- `192.168.1.50`
- `58 mm paper (32 characters a line)`
- `80 mm thermal printers (ESC/POS) work through their Windows driver or the network.`
- `About, updates & uninstall`
- `Add a user`
- `Add user`
- `Address`
- `AI assistant`
- `AI service`
- `AI settings saved.`
- `aistudio.google.com → Get API key`
- `All data is replaced with {file name}. A copy of today's data is saved first, so this can be undone. VetPOS restarts after.`
- `Allow selling more than the stock shows`
- `Also copy each backup to (USB drive or another disk, optional)`
- `Also delete the shop's data (products, bills, backups). A copy is saved to Documents first.`
- `Any OpenAI-compatible service works: type its address (ending in /v1) and model.`
- `API key (encrypted on this PC with Windows; never shown again)`
- `Appearance`
- `Ask about sales, bills, stock, profit, or general veterinary and shop questions — or prepare product and stock changes for you to confirm. Billing never depends on it.`
- `Ask before removing an item from the bill`
- `Auto`
- `Auto is On right now (4 GB RAM or 2-core CPU detected). Turns off animations and shadows for faster billing.`
- `Auto turns off animations and shadows automatically on 4 GB RAM or 2-core laptops.`
- `Auto-lock minutes`
- `Backing up your data before installing…`
- `Backing up your data before restart…`
- `Backup now`
- `Backup saved and checked: {file name}`
- `Backup saved: {file name}`
- `Backup settings saved.`
- `Backups`
- `Backups on this PC`
- `Backups to keep`
- `Billing`
- `Billing settings saved.`
- `Can sign in`
- `Cashier`
- `Cerebras`
- `Change`
- `Change {full name}`
- `Changes the menu, buttons, highlights and the Pay button everywhere, straight away.`
- `Chat messages and the shop data returned by tools are sent to the selected AI provider. Keep passwords, payment details, and other private information out of chat.`
- `Check now`
- `Checking for updates…`
- `Checking the selected AI service…`
- `Choose a backup to restore`
- `Choose a folder for a second copy (e.g. a USB drive)`
- `Choose another AI provider in Settings.`
- `Choose how the printer is connected first.`
- `Choose picture…`
- `Choose the shop logo`
- `Choose this option and press Save (no key needed).`
- `Choose…`
- `cloud.cerebras.ai → API Keys`
- `Colour`
- `console.groq.com → API Keys → Create API Key`
- `console.mistral.ai → API Keys`
- `Copies`
- `Copies of each receipt (1–3)`
- `Copy the key (it starts with gsk_), paste it below and press Save.`
- `Copy the key (sk-or-…), paste it below and press Save.`
- `Copy the key, paste it below and press Save.`
- `Could not check or download the update. Check your connection and try again.`
- `Could not restart for the update. You can try again.`
- `Could not save the open bill. Try closing again.`
- `Currency: LKR (Rs, with cents)`
- `Cut the paper after each receipt`
- `Data folder {data folder}`
- `Data folder: {value}`
- `Data restored`
- `Depends on the service.`
- `Discounts have no limit and no PIN for now; every price change and discount is saved with who gave it (Reports → Discounts & price changes).`
- `Downloading VetPOS {version} · {progress}%`
- `Downloading VetPOS {version}…`
- `Each backup is checked after it is made. The app can stay open while it runs.`
- `Email`
- `Enter an https:// address, or http:// for a service on the shop network.`
- `Enter the model name for this service.`
- `Enter the shop name.`
- `Everyone signs in with their own username and PIN, so every bill and change shows who did it.`
- `Free models, small daily limit.`
- `Free plan after phone check.`
- `Free with a Google account.`
- `Free, no card. Very fast; enough for a shop.`
- `Free, runs on this PC (needs a strong PC).`
- `Full name`
- `GitHub Models (retired)`
- `GitHub Models has closed. Choose another AI provider.`
- `Google Gemini (free)`
- `Graphics tier {value}`
- `Groq (free, fast)`
- `How is it connected?`
- `How many backups to keep`
- `How to get the key`
- `https://…/v1`
- `Install Ollama on this PC from ollama.com.`
- `IP address`
- `Later`
- `Lite mode (old or slow laptops)`
- `Lock the screen after this many idle minutes (0 = never)`
- `Logo (shows in the app and prints on receipts in black and white)`
- `Logo removed.`
- `Logo saved. It shows in the app and prints on receipts.`
- `Make a backup every day automatically`
- `Manage this shop, this computer and the people who use it.`
- `Manual`
- `Mistral`
- `Model (optional for built-in providers)`
- `New PIN (leave empty to keep)`
- `No key needed. Install Ollama and run: ollama pull qwen3:4b`
- `No logo`
- `None = do not print · Windows = USB printer with its driver · Network = printer with an IP address · File = save to a text file (testing)`
- `Off`
- `Off (recommended): the cashier sees “Only 3 left” and cannot sell more. On: the sale goes through with a warning and is logged.`
- `On`
- `On this computer (Ollama)`
- `Open`
- `Open aistudio.google.com and sign in with a Google account.`
- `Open cash drawer`
- `Open cloud.cerebras.ai and sign up.`
- `Open Command Prompt and run: ollama pull qwen3:4b`
- `Open console.groq.com and sign in with Google or an email (no card needed).`
- `Open console.mistral.ai, sign up and choose the free “Experiment” plan.`
- `Open data folder`
- `Open folder`
- `Open logs`
- `Open openrouter.ai and sign up (no card for free models).`
- `Open the cash drawer after a cash sale`
- `Open “API Keys” and create a key.`
- `Open “API Keys” and press “Create API Key”.`
- `Open “Keys” and press “Create key”.`
- `OpenRouter`
- `openrouter.ai → Keys → Create key`
- `Other OpenAI-compatible service`
- `Owner`
- `Owner: everything. Cashier: billing, stock in, products, reports (no profit, no settings).`
- `Paste its key if it needs one and press Save.`
- `Paste the key for this provider.`
- `Paste the key for {name} first.`
- `People sign in with their username and PIN.`
- `Phone`
- `Pictures`
- `Pictures|*.png;*.jpg;*.jpeg;*.bmp`
- `PIN (4–8 digits)`
- `Port`
- `PreRestore`
- `Press “Get API key”, then “Create API key”.`
- `PreUpdate`
- `Print the receipt after every sale`
- `Printed on receipts and reports. The receipt layout is in the Bill editor.`
- `Printer`
- `Printer mode {mode}`
- `Printer settings saved.`
- `Puts a zip with the logs on the Desktop to send to support. No bills or PINs are in it.`
- `Receipt printer`
- `Remove logo`
- `Removes VetPOS from this PC (also possible from Windows Settings → Apps). The shop's data is kept unless you choose to delete it; a copy is then saved to Documents first.`
- `Restart now`
- `Restarting to install the update…`
- `Restore`
- `Restore from another file…`
- `Restore this backup?`
- `Role`
- `Save`
- `Save a support file`
- `Save backup settings`
- `Saved key: {key hint}`
- `Saved {date or time}`
- `Saving the till and preparing the update…`
- `Screen {primary screen width}x{primary screen height}`
- `Service address (ends in /v1)`
- `Settings`
- `Shop & logo`
- `Shop details`
- `Shop details saved.`
- `Shop name`
- `Support file saved on the Desktop: {file name}. Send it to support (WhatsApp or email).`
- `Switch the assistant on`
- `Switched off`
- `Teal`
- `Test AI`
- `Test print`
- `Test receipt saved in {data folder}\printed`
- `Test receipt sent. Check the printer.`
- `That backup file is missing.`
- `That file is not a good VetPOS backup.`
- `That file is not a VetPOS backup or it is damaged.`
- `The connection test failed. See the message on screen.`
- `The data folder also holds other files, so it was not deleted: {data folder}. A copy is in Documents.`
- `The logo was saved but could not be shown.`
- `The service's own key (if it needs one)`
- `The update installs by itself the next time VetPOS closes.`
- `The update took too long. Check your connection and try again.`
- `The update will retry when the till is idle.`
- `This copy was not installed with Setup. Remove it from Windows Settings → Apps, or delete its folder.`
- `Uninstall`
- `Uninstall VetPOS?`
- `Uninstall VetPOS…`
- `Update cancelled. You can check again any time.`
- `Update ready. Restart when you finish work.`
- `Update source saved.`
- `Updates`
- `Updates are available in the installed copy of VetPOS.`
- `Updates are checked automatically in the background.`
- `Usage depends on account credits and limits.`
- `User saved.`
- `Username`
- `Users`
- `Verifying VetPOS {version}…`
- `VetPOS`
- `VetPOS backup`
- `VetPOS data copy {date or time}`
- `VetPOS receipt design`
- `VetPOS will close and be removed from this PC.`
- `VetPOS will now restart to load the restored data.`
- `VetPOS {current version} is up to date.`
- `VetPOS {version}`
- `VetPOS-support-{stamp}.zip`
- `Windows {osversion} ({value if applicable})`
- `{name} can look up data ({seconds} s). Press Save to use these settings.`
- `{prefix}…{value}`
- `{what} must be a number from {min} to {max}.`
- `· last sign-in`

### Bill editor and design checks

- `"Items: 4"`
- `"You saved Rs 450.00 today!"`
- `"{value}" is too long for big letters and will wrap.`
- `58 mm`
- `80 mm`
- `A line across the paper`
- `A line to sign on`
- `A QR code is empty.`
- `About {value} cm of paper`
- `Add bill barcode`
- `Add items`
- `Add layers on the left or restore the default design.`
- `Add our WhatsApp 0771234567 as a QR at the bottom`
- `Add payment`
- `Add to the bill`
- `Add total`
- `Address`
- `AI changes applied to the editor. Press Save to keep on receipts.`
- `AI is switched off. The owner can switch it on in Settings → AI.`
- `AI preview discarded. Design unchanged.`
- `AI preview ready`
- `AI preview: {value}`
- `AI: {summary}`
- `Any words, with fields like {bill_no}`
- `Apply`
- `Auto cut paper after printing`
- `Back to receipt settings (Esc)`
- `Barcode content`
- `Before AI edit`
- `Before reset to Classic`
- `Before save`
- `Big and clear`
- `Big shop name, two-column details, highlighted thank-you and a WhatsApp QR`
- `Big TOTAL`
- `Bigger (Ctrl +)`
- `Bill barcode`
- `Bill cannot be saved: {value}`
- `Bill editor`
- `Bill note`
- `Bill number`
- `Bill total`
- `Bill: {bill_no}`
- `bill_no`
- `Black-and-white mode for thermal printer`
- `Blank bill`
- `Bold`
- `Bottom space (lines)`
- `Cannot save an invalid design as a template: {reason}`
- `Cannot save this bill design: {reason}`
- `Cash / card paid and change`
- `Cashier`
- `cashier`
- `Check`
- `Choose picture`
- `Choose the shop logo`
- `Classic`
- `Click a line on the bill to change it · click the grey area for shop, logo & paper settings`
- `Compact`
- `Copies per sale (1–3)`
- `Could not read the saved draft: {error details}`
- `Could not save template: {error details}`
- `Ctrl+S`
- `Customer`
- `customer`
- `Customer signature`
- `Customers like to see what they paid and their change.`
- `Date`
- `date`
- `Date and time`
- `day`
- `Default Classic design restored.`
- `Design with AI`
- `Discard`
- `Done`
- `Done.`
- `Duplicate (Ctrl+D)`
- `e.g. https://wa.me/94771234567`
- `e.g. Thank you! Come again`
- `e.g. Vet clinic every Saturday 9–12`
- `e.g. {shop_name}`
- `Email`
- `Empty lines (1–5)`
- `Empty space in mm or lines`
- `Empty spaces and double lines removed; items on one line.`
- `Empty text`
- `Enter a template name.`
- `Enter the shop name.`
- `Exactly the characters the printer gets`
- `Export`
- `Fix the bill design before test printing: {reason}`
- `footer`
- `Footer text`
- `Give this template a short name so you can reuse it later.`
- `header`
- `Header text`
- `Hide / show`
- `I could not change that. Try saying it another way.`
- `Import`
- `Imported with warning: {reason}`
- `Insert a field`
- `Item count`
- `item_count`
- `Items`
- `Items (one line)`
- `Items text size`
- `Label`
- `Large text and extra spacing for easy reading`
- `Larger chat`
- `Layers, top to bottom`
- `Layout`
- `Left column width (%)`
- `Left text`
- `Line`
- `Line style`
- `Link or text`
- `Locked (cannot be moved or removed)`
- `LOGO`
- `Logo`
- `Logo + text on right`
- `Logo above text`
- `Logo layout`
- `Logo saved. It prints in black and white on the receipt.`
- `Logo size`
- `Logo, shop details, items, totals, barcode and a thank-you note`
- `Make the AI chat taller`
- `Make the total big`
- `Message at the bottom`
- `Message at the top`
- `Minimal`
- `Modern`
- `Move down (Alt+↓)`
- `Move up (Alt+↑)`
- `My latest bill`
- `Name in the layers list (optional)`
- `New text`
- `No saved versions yet. Versions are saved automatically when you save or apply changes.`
- `Normal height`
- `Not saved`
- `note`
- `Number of items`
- `Only the shop name, items and the total`
- `Open cash drawer on cash sales`
- `Paid by`
- `Paper & printer options`
- `Payment`
- `payment_method`
- `Pharmacy (batch + expiry)`
- `Phone`
- `Pick an earlier version to restore into the editor.`
- `Pictures`
- `Pictures|*.png;*.jpg;*.jpeg;*.bmp`
- `PNG or JPG. Prints in black and white.`
- `Position`
- `Print COPY mark on reprints`
- `Print this line`
- `Printer view`
- `Put the logo on the left and shop name next to it`
- `QR (empty)`
- `QR code`
- `QR {value}`
- `Receipt design imported.`
- `Receipt design saved. New bills print like this.`
- `Receipt settings`
- `Redo (Ctrl+Y)`
- `Remove`
- `Remove (Del)`
- `Remove it`
- `Remove one`
- `Reset Classic`
- `Reset to Classic`
- `Reset to Classic?`
- `Restore default design`
- `Restore from the last 30 saved versions`
- `Restore the built-in Classic design`
- `Restore unsaved changes`
- `Restore version`
- `Right text`
- `Save`
- `Save as template`
- `Save design as template`
- `Save paper`
- `Save paper (remove empty lines)`
- `Save template`
- `Saved`
- `Saved design`
- `Saved receipt versions`
- `Scan it to find the bill`
- `Select a line on the bill to change just that line.`
- `Send (Enter)`
- `Set up the printer first (Settings → Printer).`
- `Shop address`
- `Shop email`
- `Shop name`
- `Shop phone`
- `shop_address`
- `shop_email`
- `shop_phone`
- `Short and paper-saving, one line per item`
- `Show balance due`
- `Show barcodes`
- `Show card`
- `Show cash`
- `Show change`
- `Show discounts`
- `Show item numbers (1. 2. 3.)`
- `Show medicine batch & expiry`
- `Show rounding`
- `Show subtotal`
- `Show tax`
- `Show the design with your last real bill instead of a sample`
- `Show unit price`
- `Shows medicine batch number and expiry date under each item`
- `Signature`
- `Signature: {text}`
- `Size`
- `Smaller (Ctrl −)`
- `Something went wrong ({reference}).`
- `Space`
- `Space × {lines}`
- `Start from a template`
- `Subtotal, discounts and TOTAL`
- `Tax %`
- `Tell the AI what to change (Enter to send)…`
- `Template "{name}" saved.`
- `Template name`
- `Test print`
- `Test receipt sent to the printer.`
- `Text`
- `Text + logo on right`
- `Text beside or under logo`
- `Thank you! Please come again.`
- `That change would break your bill, so I did not apply it. ({reason})`
- `That file is not a valid receipt design.`
- `That needed too many steps. Please ask one change at a time.`
- `The bill number is not printed, so the bill is hard to find later.`
- `The logo was saved but could not be shown.`
- `The receipt contains an unknown layer type.`
- `The receipt does not show the items bought.`
- `The receipt does not show the total.`
- `The receipt has no layers.`
- `The shop logo (alone or beside shop name)`
- `There is an empty text piece.`
- `Thickness (1 or 2 lines)`
- `Time`
- `time`
- `Too many changes at once. Try again if needed.`
- `Top space (lines)`
- `Total`
- `total`
- `Totals`
- `Two columns`
- `Two lines in a row waste paper.`
- `Type what to change, e.g. "make the total big".`
- `Underline`
- `Undo (Ctrl+Z)`
- `Unsaved receipt changes restored.`
- `UPPERCASE`
- `Use design`
- `Use tall letters`
- `Use the modern design`
- `Use the {name} design?`
- `Version restored into the editor. Press Save to keep it.`
- `Versions`
- `VetPOS receipt design`
- `What was bought`
- `WhatsApp, Facebook or a review link`
- `White on black`
- `Words or logo on the left and right of one row`
- `You have unsaved receipt changes from an earlier session.`
- `You saved`
- `Your current layout is replaced with the built-in Classic design. You can undo with Ctrl+Z.`
- `Your pieces are replaced. You can undo with Ctrl+Z.`
- `{reply}  Preview shown — click Apply or Discard.`
- `{text} | {right}`
- `{value}%`
- `{value}…`
- `· Preview first`

### AI Assistant

- `  (skipped: {problem})`
- ` Ask the owner.`
- ` {skipped} skipped (missing name or price).`
- ` · cost {amount}`
- ` · selling price for all stock {amount}`
- `Add stock (Stock in)`
- `Add stock: {count} unit(s) of {count} product(s)`
- `Added with the AI assistant`
- `Added {added} product(s).{value if applicable}`
- `Adjust stock: {product name}`
- `Adjusted {product name} ({change}): {reason}.`
- `AI Assistant`
- `AI is not ready`
- `AI is offline: the AI service could not be reached. Check the internet connection.`
- `Are any items in this bill expiring soon?`
- `Ask`
- `Ask a question first, then use Read answer.`
- `Ask AI`
- `Ask anything about your shop, bills, inventory, or veterinary care.`
- `Ask anything about your shop, bills, stock, or veterinary care — or prepare product and stock changes to review.`
- `Ask anything in English, Sinhala, Tamil or Singlish…`
- `Ask anything: shop data, vet care, bills, stock…`
- `Batch: {batch label} · on hand {current qty} → {value} ({change})`
- `Calculate 15% discount on Rs 4,500`
- `Cancel`
- `Cancelled. Nothing was changed.`
- `Category {name} created.`
- `Category: {c}`
- `Change {product name}`
- `Check the change below and press Confirm.`
- `Check the words, then press Ask.`
- `Close (Esc or Ctrl+J)`
- `Confirm`
- `Confirm all changes`
- `Cost price: {amount} → {amount}`
- `Could not connect to {host}.`
- `Create 3 pack sizes of Puppy Food (1 kg 1800, 3 kg 4900, 5 kg 7800)`
- `Create product category`
- `Create {count} product(s)`
- `Deleted if it was never sold or stocked; otherwise taken off sale (old bills keep it).`
- `Enter`
- `Gemini returned no answer. Try asking a shorter question.`
- `Gemini wrote a malformed tool call.`
- `General`
- `GitHub Models has closed. Choose another provider in Settings → AI.`
- `How much did we sell this month?`
- `How much did we sell today?`
- `I checked the data, please ask again in one shorter question if you need more detail.`
- `Invoice: {invoice no}`
- `List suppliers and recent stock deliveries`
- `Listening. Say your question.`
- `Looked at: {list of values}`
- `name`
- `Name too long`
- `Name: {name} → {number}`
- `New chat`
- `No AI model is set (Settings → AI).`
- `No key is saved for {name} (Settings → AI).`
- `No name`
- `No selling price`
- `No speech was recognised. Try again or type your question.`
- `Open AI settings`
- `Open appearance settings`
- `Open backup settings`
- `Open bill editor`
- `Open billing`
- `Open billing settings`
- `Open bills`
- `Open labels`
- `Open low stock`
- `Open low stock list`
- `Open overview`
- `Open price & discount changes`
- `Open printer settings`
- `Open products`
- `Open profit report`
- `Open sales report`
- `Open shop settings`
- `Open stock and expiry report`
- `Open stock entry`
- `Open stock value report`
- `Open today's report`
- `Product deleted.`
- `Product taken off sale (it has bills or stock history). Find it under Products → Switched off.`
- `Read answer`
- `Reading the answer…`
- `Reason: {reason}`
- `Remove {product name}`
- `Reorder level: {reorder level} → {reference}`
- `Safe deworming guide for kittens & puppies?`
- `Sales by day`
- `Selling price: {amount} → {amount}`
- `Send (Enter)`
- `Show held bills`
- `Show recent price & discount changes`
- `Show stock value and out-of-stock count`
- `Something went wrong ({reference}). Try again.`
- `Speak`
- `Start a conversation`
- `Stock added (delivery {number}): {count} units.`
- `Stop`
- `Stop mic`
- `Stop reading`
- `Storage tips for liquid animal medicine`
- `Summarize this current bill in Sinhala`
- `Switch off (hide from billing)`
- `Switch on (sell again)`
- `That AI model is not available any more. In Settings → AI, clear the Model box to use the recommended one.`
- `That could not be saved.`
- `That is too long for one message. Send it in two parts (for example 50 products at a time).`
- `That product no longer exists.`
- `The AI account has no credit left. Add credit or choose a free provider in Settings → AI.`
- `The AI assistant is switched off. The owner can switch it on in Settings → AI.`
- `The AI gave an empty answer. Try again.`
- `The AI key was not accepted. Copy the key again from the provider's website and save it in Settings → AI.`
- `The AI made a mistake while looking up your data. Ask again, or choose another model in Settings → AI.`
- `The AI model or address was not found. In Settings → AI, clear the Model box to use the recommended one.`
- `The AI service address is not set (Settings → AI).`
- `The AI service answered with an error ({status code}).`
- `The AI service has a problem right now. Try again in a few minutes.`
- `The AI service's free limit is reached for now. Wait a minute and try again.`
- `The AI took too long to answer. Try again.`
- `The AI took too long. Try asking one question at a time.`
- `The AI's answer could not be read. Try again, or choose another model in Settings → AI.`
- `The connection test took too long. Try again in a moment.`
- `The model could call a tool, but it could not read its result. Try the recommended model.`
- `The service answered, but this model could not look up data. Try the recommended model.`
- `Thinking…`
- `This AI model cannot look up your data (no tool support). Choose another model in Settings → AI.`
- `Top 5 products this month`
- `Top 5 products today`
- `Try`
- `Type a question first.`
- `Unknown change.`
- `What information should a vet pharmacy bill include?`
- `What is running low?`
- `What is the best storage temperature for pet vaccines?`
- `What is the stock and price of Royal Canin?`
- `What products expire in the next 30 days?`
- `What was the profit this month?`
- `Windows could not hear you. Check the microphone and installed speech language, or type your question.`
- `Windows could not read the answer aloud. Check your speaker and installed voice.`
- `Write a polite WhatsApp thank-you message`
- `{name} no longer exists.`
- `{name} · +{qty}{amount}{amount}`
- `{name} · {category} · sell {amount}{amount}{value if applicable}`
- `{value if applicable} saved.`
- `{why} ↵ Service says: {detail}`

### Receipt and printer output

- `  (was {amount})`
- `  Discount{value if applicable}`
- `  {barcode}`
- `  {joined}`
- `  {qty price}`
- ` THANK YOU `
- `*** VOIDED ***`
- `077 123 4567`
- `2000000000015`
- `2000000000022`
- `2000000000053`
- `2000000000138`
- `[LOGO]`
- `Balance due`
- `Bank`
- `Bank transfer`
- `Batch {b}`
- `Bill discount{value if applicable}`
- `Bill {bill_no}`
- `Bill {number}`
- `Bill: {bill_no}`
- `Card`
- `Cash`
- `Cashier: {cashier}`
- `Change`
- `Chat with us on WhatsApp`
- `Choose the receipt printer in Settings → Printer.`
- `COPY`
- `Could not send the receipt to the printer.`
- `Exp {date or time}`
- `Frontline Plus Dog M 1 pipette`
- `Happy Paws Vet Shop`
- `hello@happypaws.lk`
- `Item discounts`
- `Items: {count}   Units: {units}`
- `Medicines once sold cannot be returned.`
- `Nimal`
- `No. 12, Galle Road, Colombo 03`
- `Open drawer`
- `Pedigree Adult Chicken & Veg 10 kg`
- `Please check medicine expiry and dosage instructions.`
- `Printer "{printer}" was not found.`
- `Rounding`
- `Royal Canin Kitten 2 kg`
- `Rs 100.00`
- `Rs 20.00 each`
- `Rs {amount}`
- `Signature`
- `Subtotal`
- `Tax ({value}%)`
- `Tel: {shop_phone}`
- `That bill no longer exists.`
- `The printer did not accept the job.`
- `The printer did not answer. Check it is on, has paper and is connected. {error details}`
- `TOTAL`
- `VetPOS test print`
- `Walk-in`
- `Whiskas Adult Ocean Fish 480 g`
- `You saved Rs {amount} today!`
- `{bill_no}`
- `{bill_no}  {date}`
- `{day}`
- `{footer}`
- `{header}`
- `{number}. `
- `{qty part} x {price part}`
- `{qty price} {total part}`
- `{qty}`
- `{shop_address}`
- `{shop_name}`
- `{shop_name} ↵ {shop_address} ↵ Tel: {shop_phone}`
- `{shop_phone}`
- `{value} {right}`
- `||| {value} |||`

### Shared choices and errors

- `Approve`
- `Ask AI (Ctrl+J)`
- `Cancel`
- `Choose`
- `Click to change the price for this bill`
- `Enter`
- `Esc`
- `No answer from the internet. Check the connection and try again. Billing works without internet.`
- `OK`
- `Only the owner can {what}.`
- `Owner PIN`
- `Someone changed this at the same time. Close it, open it again and repeat your change.`
- `Something did not work, but your bills are safe and you can keep working.`
- `Something did not work, but your bills are safe and you can keep working. ↵  ↵ If it happens again, tell support this number: {reference}.`
- `That did not work, but your data is safe. Try again; if it repeats, tell support: {reference}.`
- `That file is open in another program (for example Excel). Close it and try again.`
- `That file or folder is no longer there. Check the USB drive or folder and try again.`
- `That picture could not be opened. Save it as PNG or JPG (for example with Paint) and try again.`
- `That picture could not be read. Close any program that has it open, or copy it to the Desktop first.`
- `That picture is no longer there. Choose it again.`
- `That picture is too big (over 20 MB). Use a smaller PNG or JPG.`
- `The computer is low on memory. Close other programs, then try again.`
- `The logo could not be removed right now. Try again in a moment.`
- `The logo could not be saved in VetPOS's data folder. Restart VetPOS and try again.`
- `The printer did not answer. Check that it is switched on, connected and has paper, then print again (F10).`
- `The shop's data is busy for a moment (a backup or another VetPOS window). Try again in a few seconds.`
- `This computer's disk is full. Delete some files or empty the Recycle Bin, then try again. Nothing was lost.`
- `This could not be loaded ({reference}). Your data is safe.`
- `This would create a duplicate (for example a barcode or name that is already used). Change it and save again.`
- `Type the 4–8 digit PIN.`
- `VetPOS`
- `VetPOS is not allowed to write its data (read-only). Restart the computer; if it stays, call support.`
- `Windows blocked part of VetPOS (Smart App Control or the antivirus). ↵  ↵ Open Windows Security → App & browser control → Protection history, choose the VetPOS item and allow it, or ask the person who installed VetPOS for the signed version.`
- `Windows blocked VetPOS from opening that file or folder. Choose another folder (for example Documents) and try again.`
- `Yes`
- `{known} (ref {reference})`

### Report activity details

- `Backup made ({kind}): {name}`
- `Bill discount set: {value if applicable}`
- `Bill held: {count} item(s), {amount}`
- `Bill note updated: {value if applicable}`
- `Bill {number} voided ({amount}): {value}`
- `Bill {number}: bill discount {value} = {amount}`
- `Bill {number}: price of {product name} {amount} → {amount} (× {qty})`
- `Bill {number}: {amount} ({list of values})`
- `Bill {number}: {name} × {unbatched} sold without stock`
- `Bill {number}: {product name} discount {value} = {amount}`
- `Cash drawer opened manually from Billing`
- `Cleared bill ({count} line(s))`
- `Cleared bill ({count} line(s)) for new bill`
- `Data restored from {file name}`
- `In-store barcode {code} given to {name}`
- `Item discount on {name}: {value if applicable}`
- `Opened bill #{number} for item return`
- `Opened bill #{number} for return/refund`
- `Owner account created: {full name}`
- `Price of {name} changed on bill: {amount} → {amount}`
- `Price of {name}: {amount} → {amount}`
- `Price of {name}: {amount} → {amount} ({number})`
- `Product deleted: {name}`
- `Product saved: {name}`
- `Product switched off (has history): {name}`
- `Settings changed: {key}`
- `User saved: {full name} ({role}{value if applicable})`
- `Wrong username or PIN for "{username}"`
- `{full name} changed their PIN`
- `{full name} signed in`
- `{name} batch {value if applicable}: expiry {value} → {value}`
- `{name} batch {value if applicable}: {amount} → {amount} (new delivery {number})`
- `{name} batch {value if applicable}: {change} ({value})`
- `{number}{value if applicable}{value if applicable}: {count} line(s), {amount}`

## Sample data

Synthetic scenario, 02/12/2026. Prices are per unit in Rs. Dates use DD/MM/YYYY. Example barcodes are fictional internal identifiers; batch dates are examples.

| Product | Barcode | Price | Batch | Expiry | Recorded units |
|---|---|---:|---|---|---:|
| Adult Dog Dry Food 1 kg | VET-001 | 1,500.00 | FD-A | 15/01/2027 | 12 |
| Kitten Wet Food 85 g | VET-002 | 450.00 | KF-A | 12/12/2026 | 8 |
| Oat Pet Shampoo 200 ml | VET-003 | 1,250.00 | SH-A | 10/06/2027 | 6 |
| Reflective Harness, 60 cm | VET-004 | 2,800.00 | — | — | 4 |
| Example Vet-Only Flea Tablet, 1 dose | VET-005 | 900.00 | FL-A | 22/12/2026 | 3 |
| Pet Dental Chews 7 pack | VET-006 | 650.00 | DC-A | 30/04/2027 | 5 |
| Example Canine Ear Care 30 ml | VET-007 | 1,100.00 | ER-A | 15/11/2026 | 9 |
| Clumping Cat Litter 5 kg | VET-008 | 2,400.00 | — | — | 20 |
| Soft Travel Carrier for Junior Cats and Toy-Breed Dogs, Washable Base and Dual Handle | VET-009 | 5,800.00 | — | — | 2 |
| Aquarium Water Conditioner 100 ml | VET-010 | 850.00 | AQ-A | 10/09/2027 | 10 |
| Stainless Pet Feeding Bowl | VET-011 | 1,450.00 | — | — | 15 |
| Dried Fish Dog Treats 200 g | VET-012 | 900.00 | TR-A | 16/02/2027 | 7 |
| Compostable Waste Bags 60 pack | VET-013 | 600.00 | — | — | 25 |
| Bird Seed Mix 500 g | VET-014 | 550.00 | BD-A | 01/03/2027 | 0 |
| Paw Balm 35 g | VET-015 | 1,350.00 | PB-A | 18/08/2027 | 11 |

For the batch-choice case, add another stock batch for VET-005, FL-B expiring 25/04/2027, with 5 units at Rs 950. Set reorder point 5 for VET-009 (two units, low stock), and 4 for VET-014 (zero, out of stock). VET-007 has nine recorded units, all expired for this scenario.

### Bills

| Bill | Sale contents | Discounts, amount due and status | Tender |
|---|---|---|---|
| 101 | VET-001 ×1 and VET-002 ×2 | Rs 2,400.00, paid | Cash Rs 2,500.00 tendered, Rs 100.00 change |
| 102 | VET-003 ×1 | 10% bill discount (Rs 125.00), Rs 1,125.00 paid | Debit/credit Rs 1,125.00, example reference DC-102 |
| 103 | VET-006 ×1 and VET-013 ×1 | Rs 1,250.00 paid | Cash Rs 500.00, bank transfer Rs 750.00 |
| 104 | VET-004 ×1 | Rs 2,800.00 originally paid, then voided for wrong item | Original cash Rs 2,800.00, no refund record |
| 105 | VET-005 ×1 from FL-B at Rs 950.00 | Rs 50.00 line discount, Rs 900.00 paid | Cash exactly Rs 900.00 |

**Customer example:** Demo Customer A, phone 000 000 0105, entered on bill 105 and saved as note text.

**Held bill:** “Courier pickup”, VET-009 ×1 and VET-011 ×2, Rs 8,700.00, no tender. Recall under Billing.

**Forty-line bill:** Use distinct active products DEMO-01 through DEMO-40, each with unit price Rs 100.00, stock five and no expiry. Add one of each in code order for 40 items at Rs 4,000.00. Tender Rs 5,000.00 cash for Rs 1,000.00 change. Distinct identifiers keep each item separate.

**Zero-data day:** Choose a day with no sales, payments, voids or deliveries in the selected period. Check zeros, empty bill results and no activity. Existing products and stock alerts can remain.

## Functional constraints

- VetPOS checks for 64-bit Windows 10 version 1809 or later, or Windows 11. Existing code sets minimum application dimensions of 1024 × 600. Actual operation at that minimum and at 125% Windows scaling requires testing. Project reference size is 1366 × 768.
- Target equipment includes fifth- or sixth-generation Intel U-series laptops, two cores, 4–8 GB RAM and older disks. Default performance mode is automatic and responds to reported RAM and logical processors.
- Core sale workflow must stay usable offline, during long shifts and with keyboard-only or one-handed operation plus a keyboard-emulating scanner. Do not rely on live AI or updates for checkout.
- Project response targets: startup under 4 seconds on HDD and 2 seconds on SSD, login to Home under 1 second, add scan under 100 ms, open Billing and Products under 300 ms, product search with 10,000 products under 100 ms, idle memory under 250 MB, billing memory under 400 MB, idle CPU under 3%. Past bills benchmark target is under 300 ms for a page from 50,000 bills. These are targets and workload references. Maximum supported catalogue and transaction counts are UNKNOWN U04.
- Money is Sri Lankan rupees, usually shown as Rs with two decimal places. Dates use DD/MM/YYYY with exceptions for some exports, file names, runtime details and input hints. Business days use shop computer time zone. Integer quantities are used for items and labels.
- The interface text in this working copy is English. Dedicated Sinhala and Tamil language choices and localized receipt or printer character coverage are UNKNOWN U05.

## Feature status

“Working” indicates an implemented path supported by source or automated evidence. Windows behavior remains unverified unless specifically stated. “Partly working” flags a limited implementation or a documented gap.

| Feature | Status | Note |
|---|---|---|
| First-run setup, active staff PIN sign-in and account management | Working | Local owner setup, login, PIN change, role and last-owner protections are implemented. |
| Lock, unlock and switch user | Working | Idle threshold is opt-in. Unlock retains work. |
| Home and action search | Working | Daily overview, shop alerts and cross-feature destinations are wired. |
| Notifications | Partly working | Esc label conflicts with handling when Notifications is the only open overlay. Held-bill notice suggests discard via F9, which opens recall without a direct discard action. |
| Keyboard and barcode sale entry | Working | Shared text input and Enter. Device timing and continuous scans await Windows tests. |
| Bill quantities, discount and pricing | Working | Current-bill price override is owner-only. |
| Cash, debit/credit, bank and split tender | Working | Recorded methods; external authorization is independent. |
| External payment integration and cash reconciliation | Missing but expected | No device authorization, shift-close reconciliation or separate recorded refund found. |
| Batches and expiry | Partly working | First-expiry allocation is implemented; Pick batch retains a price group rather than exact batch. |
| Customer details | Partly working | Saved in bill note only. No customer registry or dedicated receipt value. Hold and recovery omit metadata. Explicit Hold can retain details in session into later work. |
| Hold, recall and unfinished drafts | Partly working | Cart is persisted. Customer and replacement context are omitted and the most recent change can be unsaved after abrupt interruption. |
| Past bills search | Partly working | Exact bill number is implemented. Wording also promises customer and item search. |
| Paid bill changes, returns and voids | Partly working | Voids old bill first. No atomic replacement, standalone refund tender or difference calculation. |
| Receipt print and cash drawer | Partly working | Known silent skip without configured printer. Past bills can report success after a print warning. Drawer behavior depends on printer and settings. |
| Receipt field coverage | Partly working | Current design governs snapshots shown on reprint. Prepared receipts omit real item batch/expiry and the dedicated customer field uses Walk-in. |
| Products, categories and barcodes | Working | Product history is protected and supports optional inactive handling. |
| Stock and suppliers | Partly working | Deliveries and adjustments are implemented. Delivery note and clear-supplier operations lack visible bound actions. |
| Label selection and printing | Working | Format and barcode output implemented; physical media and readability unverified. |
| Reports and exports | Partly working | Stock value report omits an explicit expired quantity in visible output and export. Profit and activity are owner-facing. |
| Receipt editor basic edit, undo, presets, versioning and recovery | Partly working | Required Items/Total guarded. The empty QR checker error does not enforce Save. Receipt recovery leaves unsaved shop/printer changes out. There is no demonstrated live blank-design incident in this review. |
| General AI and receipt design AI | Partly working | Enable check gates new requests. Staged proposals can still be approved after the switch is turned off; keyboard-only reachability of approval actions is unverified. |
| Settings and update configuration | Partly working | The editable update source is absent in About; old appearance values and certain advanced fields have no active writer. |
| Backups and startup recovery | Working | Manual backup and restore plus scheduled backups are implemented. Runtime restoration and physical interruption unverified. |
| Automatic updates | Working | Installed version only, idle checks, backup-first install. Live update flow unverified. |
| Add note and Product info commands in Billing | Planned (found in code) | Implemented command bodies have no reachable current entry. |
| Sinhala or Tamil interface | Missing but expected | English interface. AI prompt choices support additional languages, with printer rendering unverified. |

The [self-check](#self-check) indexes specific discrepancies and open questions. Design priorities are in [Screen briefs](#screen-briefs).

## Screen briefs

### VetPOS startup

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Anyone opening VetPOS.
- **Goal** Report startup progress until first setup or sign-in is ready.
- **Must show** “Starting services…” then “Opening database…” then “Preparing sign-in…”
- **Must allow** Wait for Set up your shop or Sign in. Startup errors lead to recovery or support.
- **States to cover** New data opens first setup. Existing accounts lead to Sign in. Offline startup is supported.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

### Set up your shop

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** First owner during initialization.
- **Goal** Create the shop identity and first owner account.
- **Must show** “The shop” and “The owner’s account” describe the two groups of inputs.
- **Must allow** Use “Create and start”. Successful setup creates an account, saves the shop name, optionally seeds data in an empty catalogue, then opens Home.
- **States to cover** Errors include “Enter the shop’s name.” (source uses a straight apostrophe), “Enter your name.”, “A PIN is 4 to 8 digits.” and “The two PINs are not the same.” Offline setup uses local data.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

### Sign in

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Active Owner and Cashier accounts.
- **Goal** Identify the user and open the till with that user’s permissions.
- **Must show** Active accounts show person name and role when there are up to eight. The most recently signed-in account is suggested when there is no matching prior user.
- **Must allow** Choose an account or type its username, enter the PIN, and submit. Success opens Home.
- **States to cover** Invalid attempts show remaining tries. Five failed attempts lock that username for 30 seconds. Disabled account can produce “This account is switched off. Ask the owner.” Offline sign-in uses local accounts.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

### Lock screen

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Current signed-in Owner or Cashier.
- **Goal** Suspend access while preserving the current till session.
- **Must show** Current person’s name, PIN prompt and attempt feedback.
- **Must allow** Enter the current user’s PIN to resume. “Sign in as someone else” tries to save the current user’s draft, ends that session, then opens Sign in.
- **States to cover** Wrong PIN reports tries remaining. Five failures cause a 30-second wait. Switching accounts stays available. No network is needed.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

### Home

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Owner and Cashier; destinations follow role visibility.
- **Goal** See today’s shop position and reach work that needs attention.
- **Must show** Shop-local weekday and DD/MM/YYYY date; “Sales today” in Rs, “Bills today” count and “Low stock” count.
- **Must allow** “New sale” or “Start a sale” opens Billing. Choose a work destination. Choose low stock to open product details or expiry to open Reports. Choose a held bill to recall it. Choose a recent bill to go to Bills & receipts with its number as search.
- **States to cover** Loading can show a dash before values arrive. “Stock levels and expiry dates look healthy.” applies when no such entries are listed. “No bills yet. Start a sale.” is available for an empty bill list. Errors can offer Retry.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

### Search

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Owner and Cashier, with role-filtered actions.
- **Goal** Find destinations and common actions by typing words.
- **Must show** Each result shows a title, category and shortcut if defined. Results follow registered order.
- **Must allow** Run a result to open the relevant destination or action. Owner-only results include Backup now, Profit report and Activity log.
- **States to cover** Starts with available commands and first selected. A query with no matches leaves no selected action. Offline access depends on selected action.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

### Keyboard shortcuts

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Look up common keyboard commands.
- **Must show** Command groups contain shortcut and action description, including billing, payment and general navigation.
- **Must allow** Read the reference and choose “Close” to return to current work.
- **States to cover** Runs offline. Help content is shared across both roles.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

### Notifications

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Owner and Cashier; some notices are owner-only.
- **Goal** Find shop conditions requiring action.
- **Must show** Out-of-stock and low-stock groups, bills held over two hours, and for owners last verified backup status and today’s price changes, discounts or voids.
- **Must allow** Choose stock notice for low stock products, held notice for recall, backup for Settings or changes for Reports. “Close” leaves current work in place.
- **States to cover** “All clear” and “Nothing needs attention: stock and backups are fine.” when there are no notices. Failed refresh is recorded internally.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

### Signed-in account

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Find staff identity, PIN management and shift controls.
- **Must show** Full name and @username.
- **Must allow** Choose Change my PIN, Keyboard shortcuts, Lock screen or Log out. Log out attempts to save current draft and returns to Sign in.
- **States to cover** Available while signed in, including offline.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

### Billing

- **Screen** Billing
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Make, hold, correct, or complete a sale.
- **Must show** Amount due and Current bill, # / Item / Price / Qty / Total, Subtotal / Item discounts / Bill discount, Held, Edit or return progress, Bill saved.
- **Must allow** Scan or search (F2 / Enter); Pay (F12); Qty / adjust quantity (F3 / + / −); Price (F4); Discount (F5 / F6); Remove (Delete); Hold / Held / New (F8 / F9 / Ctrl+H / Ctrl+N); Past bills / Reprint / Open last bill (F7 / F10 / Ctrl+L); Edit last bill (Ctrl+E); Add customer / Check product price (Ctrl+K / Ctrl+P); Open cash drawer / Lock screen / Clear bill (Ctrl+D / Ctrl+Shift+L / Ctrl+Delete); Pick batch (Ctrl+B); All keys / Ask AI (F1 / Ctrl+J).
- **States to cover** Empty state says “Scan a barcode or type a product name”. Loading product results runs locally. An unmatched value says “Nothing found for ‘{value}’. Check the name or scan again.” A changed discount or stock count may produce a warning. After save, “Scan the next item to start a new bill” and “Print again” are available. First use for the session can offer draft recovery. Payment and local printing work offline. Bills exceeding 300 entries are rejected at checkout.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Product suggestions

- **Screen** Product suggestions
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Find and add an active product without needing its full barcode.
- **Must show** Results and Result count, Availability.
- **Must allow** Add to bill (Enter); Choose (↑ / ↓); Close (Esc).
- **States to cover** Search waits 140 ms after typing and stops outdated requests. Suggestions disappear for a new query or when leaving Billing. No matches are confirmed on submission. Available offline.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Billing actions menu

- **Screen** Billing actions menu
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Reach sale-history, customer, product-price, drawer, lock and clear actions.
- **Must show** Available actions and the current state.
- **Must allow** Past bills (F7); Edit last bill (Ctrl+E); Reprint last bill (F10); Add customer (Ctrl+K); Check product price (Ctrl+P); Open cash drawer (Ctrl+D); Lock screen (Ctrl+Shift+L); Clear bill (Ctrl+Delete).
- **States to cover** Available during Billing whether or not the bill has items. Restricted actions are disabled here. Available offline.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Bill item actions menu

- **Screen** Bill item actions menu
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Change or remove one selected sale item.
- **Must show** Selected item actions and the current state.
- **Must allow** Change quantity (F3); Change price (F4); Item discount (F5); Remove item (Delete).
- **States to cover** Menu applies only when an item is selected. Owner-only pricing is disabled for cashiers. Available offline.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Take payment

- **Screen** Take payment
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Record cash or electronic payments and finish the current sale.
- **Must show** Total to pay and Subtotal / Item discounts / Bill discount, Paid by, Payment entries, Still to pay / Change, Cash choices.
- **Must allow** Pay and print (Enter); Pay remainder as cash (F12); Choose Cash, Card or Bank transfer (C / K / B); Apply, choose or remove bill discount (Enter in Discount field); Back to bill (Esc); Remove part payment.
- **States to cover** If cash is short, the system tells the user what remains. Empty first payment can settle the exact amount. Empty after a part payment gives “Still to pay {amount}. Type the amount received, or press F12 to take the rest in cash.” Cash overpayment gives change. Card and bank cannot exceed the bill. Offline payment recording is supported.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Past bills

- **Screen** Past bills
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Find an old bill, inspect the saved details, print it again or request correction or return.
- **Must show** Matches and Bill detail, Items and totals, Dates.
- **Must allow** Reprint (Enter); Edit bill (F2); Return items (F4); Search and inspect (↑ / ↓).
- **States to cover** No results gives “No bills match "{query}".” or “No bills for these days.” Errors use app-wide handling. A voided bill cannot be edited or returned here. Available offline.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Restore the unfinished bill?

- **Screen** Restore the unfinished bill?
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Recover a draft after the app closes or power goes off.
- **Must show** Draft summary and the current state.
- **Must allow** Restore bill (Enter); Start new; Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. The question is omitted when no saved draft exists. Esc declines the recovery and therefore also clears the saved draft.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Which price? — {product}

- **Screen** Which price? — {product}
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Select a selling price for an item stocked at more than one price.
- **Must show** Price choices and Explanation.
- **Must allow** Add at this price (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. If only one price is available, there is no question. Stock validation continues after selection.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Quantity — {product}

- **Screen** Quantity — {product}
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Change the number of units for a selected item.
- **Must show** Item and current quantity and the current state.
- **Must allow** Set quantity (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. The dialog requires a selected item. Successful change recalculates totals. An unavailable amount reports stock status.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Price — {product}

- **Screen** Price — {product}
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner.
- **Goal of the screen** Override the selected item price on the current bill.
- **Must show** Shelf price and the current state.
- **Must allow** Change price (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. A cashier invoking the shortcut sees “Changing prices needs owner permission.” A changed item price may show a confirmation message.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Discount — {product}

- **Screen** Discount — {product}
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Set, preview or remove a discount.
- **Must show** Gross for selected item and Discount type, Preview.
- **Must allow** Apply (Enter); Remove discount; Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. The preview shows the error until the value is valid. Rs 10.00 off each of 2 units is Rs 20.00 off.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Bill discount

- **Screen** Bill discount
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Set, preview or remove a discount.
- **Must show** Bill after item discounts and Discount type, Preview.
- **Must allow** Apply (Enter); Remove discount; Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. The preview shows the error until the value is valid. 5% of Rs 980.00 is Rs 49.00.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Remove this item?

- **Screen** Remove this item?
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Confirm removal of one selected sale item.
- **Must show** Item and the current state.
- **Must allow** Remove (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. The question is skipped when confirmation is disabled.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Start a new bill?

- **Screen** Start a new bill?
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Decide whether to hold the current items before starting a new bill.
- **Must show** Bill message and the current state.
- **Must allow** Continue (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. If there are no items, New opens a clean bill immediately. Held success says “Previous bill put on hold.”
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Clear the current bill?

- **Screen** Clear the current bill?
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Confirm discarding all current bill entries.
- **Must show** Item count and the current state.
- **Must allow** Clear bill (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. An empty sale instead says “The bill is already empty.”
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Hold this bill

- **Screen** Hold this bill
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Save the current bill temporarily for recall.
- **Must show** Recall guidance and the current state.
- **Must allow** Hold bill (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Success says “Bill held. Press F9 to bring it back.” Empty current sale says “There is nothing to hold.”
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Held bills

- **Screen** Held bills
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Restore a bill saved temporarily by a cashier.
- **Must show** Held bills and the current state.
- **Must allow** Recall bill (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. “There are no held bills.” appears instead when empty. A nonempty cart must be cleared, paid or held first.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Last bill #{number}

- **Screen** Last bill #{number}
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Inspect the latest saved bill of the signed-in user and reprint it.
- **Must show** Bill identity and Items, Total / Paid / Change, Note.
- **Must allow** Reprint (COPY) (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. If none, “There is no saved bill yet.” If data disappeared, “That bill could not be found.” Voided bills are labeled “VOIDED”.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Add customer

- **Screen** Add customer
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Associate optional customer details with the current bill.
- **Must show** Guidance and the current state.
- **Must allow** Save (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. “Customer set: {name or phone}” follows a save with details. “Customer cleared.” follows clearing both fields.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Check product price

- **Screen** Check product price
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Look up a price and stock without adding the item to the bill.
- **Must show** Guidance and the current state.
- **Must allow** Look up (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Unknown input says “No product found for "{query}".”
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Price lookup

- **Screen** Price lookup
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Read a product’s current selling price and available unit count.
- **Must show** Matches and the current state.
- **Must allow** OK / Close (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Only shown when matches exist. Available offline.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Pick batch — {product}

- **Screen** Pick batch — {product}
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Choose the batch price group for a selected item.
- **Must show** Choices and the current state.
- **Must allow** Use batch (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. No batches gives “No batches available for this item.” No sellable ones gives “No sellable batches on hand.”
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Finish this bill first

- **Screen** Finish this bill first
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Protect active items when an old bill is requested for change or return.
- **Must show** Reason and the current state.
- **Must allow** OK (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Skipped when there are no current items.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Change bill {number}?

- **Screen** Change bill {number}?
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Confirm cancellation and replacement of a paid bill.
- **Must show** Original bill and the current state.
- **Must allow** Edit bill (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Voided and missing sales are blocked before this confirmation. The user continues in Billing after approval.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Return items from bill {number}?

- **Screen** Return items from bill {number}?
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Open a paid bill as an adjusted sale for an item return.
- **Must show** Original bill and the current state.
- **Must allow** Open for return (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Voided and missing sales are blocked before this confirmation. The user continues in Billing after approval.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Owner approval

- **Screen** Owner approval
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Cashier with approval from an active owner.
- **Goal of the screen** Authorize a cashier to change or reopen a paid sale.
- **Must show** Reason and the current state.
- **Must allow** Approve (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Only displayed when the signed-in user is not an owner. Cancel leaves the original bill untouched.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Add note to bill

- **Screen** Add note to bill
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Enter optional information that can be printed with the sale.
- **Must show** Current note and the current state.
- **Must allow** Save note (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Defined success text is “Bill note saved.” or “Bill note removed.”
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### {Product name}

- **Screen** {Product name}
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Inspect a selected product and its batch details.
- **Must show** Stock summary and Batches.
- **Must allow** Close / Done (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. If missing, “Product details not found.” With no batch records, “No batch records on hand.”
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Sale receipt

- **Screen** Sale receipt
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Provide evidence of a completed or voided sale and its return of change.
- **Must show** Sale and totals and Sale items, Payments and change, Shop information, Sale context, Copy or void status.
- **Must allow** Automatic print; Reprint (F10); Test print.
- **States to cover** Saved sales can print locally. Printer settings offer 58 mm and 80 mm paper. The printer may be absent, unresponsive or configured to save a text proof. An automatic print can be silently skipped if printing is off or no printer is selected.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Bill draft autosave

- **Screen** Bill draft autosave
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Keep the current unpaid cart recoverable for the signed-in user.
- **Must show** Recovery data and the current state.
- **Must allow** Recover.
- **States to cover** Save is queued 400 ms after the most recent bill recalculation. Empty cart removes the draft. Periodic save errors are logged. The background process itself has no direct user interaction.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

### Products

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Find, review and maintain products and stock status.
- **Must show** Product, barcode, selling price, available units, category, status and low-stock count.
- **Must allow** Find and open products, use stock filters, start a new product (Ctrl+N), and open the AI assistant when available.
- **States to cover** Loading where implemented, empty, errors, permissions, and long lists.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

### New product / product name

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Create or change a product, review its stock, and correct batches as permitted.
- **Must show** Product fields, stock quantities and batch receipt, price and expiry details.
- **Must allow** Save (Ctrl+S), cancel (Esc), maintain categories and barcodes, and use stock corrections according to role.
- **States to cover** Loading where implemented, empty, errors, permissions, and long lists.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

### Add this product? / Save the changes?

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Confirm the product name and selling price before saving through the Enter workflow.
- **Must show** Name and proposed selling price.
- **Must allow** Confirm with Enter or cancel with Esc.
- **States to cover** Initial values, invalid input, errors, permissions, cancel and success.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

### Replace the barcode?

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Confirm replacing an existing primary barcode in the current product draft.
- **Must show** Existing barcode and replacement question.
- **Must allow** Generate a replacement with Enter or cancel with Esc.
- **States to cover** Initial values, invalid input, errors, permissions, cancel and success.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

### New category

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Create and select a category for the current product.
- **Must show** Category name and validation.
- **Must allow** Add with Enter or cancel with Esc.
- **States to cover** Initial values, invalid input, errors, permissions, cancel and success.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

### Remove [product name]?

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner.
- **Goal** Review the effect of removing a product before confirming.
- **Must show** Product name and consequences for stock and bill history.
- **Must allow** Remove with Enter after review or cancel with Esc.
- **States to cover** Initial values, invalid input, errors, permissions, cancel and success.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

### Change expiry date

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Correct the expiry date of one batch or clear it for stock that does not expire.
- **Must show** Selected batch context and its existing expiry date.
- **Must allow** Correct or clear expiry and save with Enter, or cancel with Esc.
- **States to cover** Initial values, invalid input, errors, permissions, cancel and success.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

### Change stock of this batch

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner.
- **Goal** Correct a batch count and record why stock changed.
- **Must show** Batch, receipt date and quantity before correction.
- **Must allow** Enter a signed adjustment and reason, save with Enter or cancel with Esc.
- **States to cover** Initial values, invalid input, errors, permissions, cancel and success.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

### Stock in

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Record incoming products, quantities, prices and batch expiry as one delivery.
- **Must show** Draft items and batches, supplier and invoice, total units and cost, warnings, and recent deliveries.
- **Must allow** Search or scan, enter a delivery, create suppliers, create batches with expiry, and save with Ctrl+S.
- **States to cover** Loading where implemented, empty, errors, permissions, and long lists.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

### Stock in product matches

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Choose a matching product for Stock in.
- **Must show** Matching product names and units on hand.
- **Must allow** Choose a matching product for Stock in with the keyboard or pointer.
- **States to cover** No matches, one match, multiple matches and keyboard selection.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

### New supplier

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Create an active supplier for this and later deliveries.
- **Must show** Name, phone, address and any validation message.
- **Must allow** Add supplier with Enter or cancel with Esc.
- **States to cover** Initial values, invalid input, errors, permissions, cancel and success.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

### New price for [product name]

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Set how the current and incoming stock will price at billing.
- **Must show** Product, existing sellable units, current prices and proposed price.
- **Must allow** Choose one of the three policies using Up/Down, accept with Enter, or cancel with Esc.
- **States to cover** Initial values, invalid input, errors, permissions, cancel and success.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

### Labels

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Prepare shelf and product labels and send them to a selected printer.
- **Must show** Products, barcode, current label price, copy count, paper choice, options and the print preview.
- **Must allow** Scan or search, set copies, assign missing barcodes, and print with Ctrl+P.
- **States to cover** Loading where implemented, empty, errors, permissions, and long lists.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

### Labels product matches

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Choose a matching product for Labels.
- **Must show** Matching product names and current catalogue price.
- **Must allow** Choose a matching product for Labels with the keyboard or pointer.
- **States to cover** No matches, one match, multiple matches and keyboard selection.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

### Print labels — choose printer

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Choose the printer and submit the prepared label job.
- **Must show** Available printer choices and applicable preferences.
- **Must allow** Choose a printer, submit the job, or cancel.
- **States to cover** Initial values, invalid input, errors, permissions, cancel and success.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

### VetPOS labels

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Produce label copies for stock and scanning.
- **Must show** Enabled shop name, product name, price and barcode with the selected media.
- **Must allow** Use each printed sticker for its correct product and barcode.
- **States to cover** Empty content, optional values, multiple pages and print or file errors.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

### Reports

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Review sales, stock, changes and saved bills, and export current report data.
- **Must show** Current-period totals, product and period breakdowns, stock and expiry, changes, and searchable bill history.
- **Must allow** Choose and filter reports, use product search with Enter, open bills, reprint, request a void, and export.
- **States to cover** Loading where implemented, empty, errors, permissions, and long lists.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

### Report product matches

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Choose a matching product for Reports.
- **Must show** Matching product names and stock quantity.
- **Must allow** Choose a matching product for Reports with the keyboard or pointer.
- **States to cover** No matches, one match, multiple matches and keyboard selection.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

### Void bill #[number]?

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Record a reason for undoing a completed bill and warn that money must be returned to the customer.
- **Must show** Bill number, amount and effect on stock and refund.
- **Must allow** Enter a reason, continue with Enter and obtain Owner approval when required, or cancel with Esc.
- **States to cover** Initial values, invalid input, errors, permissions, cancel and success.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

### Owner approval — void bill

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Cashier initiates; an Owner authorizes.
- **Goal** Authorize a Cashier's bill void using an Owner PIN.
- **Must show** Void approval purpose and secret PIN entry.
- **Must allow** Approve with Owner PIN and Enter, or cancel with Esc.
- **States to cover** Initial values, invalid input, errors, permissions, cancel and success.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

### Reports — save exported report

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Choose the filename and destination for a report export.
- **Must show** Report filename, folder and file type.
- **Must allow** Save the active report locally or cancel.
- **States to cover** Initial values, invalid input, errors, permissions, cancel and success.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

### Export PDF — report

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Save an A4 printable copy of the chosen report.
- **Must show** Shop, date range, permitted summary and current report data.
- **Must allow** Open or share the saved report with appropriate access.
- **States to cover** Empty content, optional values, multiple pages and print or file errors.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

### Export Excel — report

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Save the selected report in a spreadsheet for further review.
- **Must show** Shop, date range, permitted summary and current report data.
- **Must allow** Open or share the saved report with appropriate access.
- **States to cover** Empty content, optional values, many records and file errors.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

### Bill editor

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Maintain the receipt design and verify what customers will receive.
- **Must show** Current design; Receipt preview; Check; Recovery; Design with AI
- **Must allow** Save (Ctrl+S or Save); Edit receipt components (Add, select, move, duplicate, lock, rename, change printing conditions, exclude/include or remove); Undo or redo (Ctrl+Z or Ctrl+Y); Choose template or Reset Classic (Template selection or Reset Classic); Restore a version or draft (Versions or Restore unsaved changes); Save as template, Import or Export (Named actions); Preview or test print (My latest bill, Printer view, Test print); Save paper (Named action); Choose or remove shop logo (Choose picture or Remove)
- **States to cover** Starts with saved design or Classic on first use. Empty or damaged saved content offers Restore default design, Add items and Add total. Warnings and tips may offer one-step fixes. Offline manual editing works; the connected assistant can fail independently. Invalid required components block Save and Test print.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

### Design with AI

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Describe a receipt change and review it before using it.
- **Must show** Request and reply history; Proposal; Sample requests
- **Must allow** Ask (Enter or send action; choose an example); Apply (Apply); Discard (Discard)
- **States to cover** May show ready, busy, disabled, network/service error, invalid proposal or preview available. Manual editing and checkout remain available if the service fails.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

### Reset to Classic?

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Confirm replacing the working receipt with the built-in design.
- **Must show** Explanation
- **Must allow** Reset to Classic (Confirm); Cancel (Cancel)
- **States to cover** Confirmation available offline. No changes have been saved at confirmation time.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

### Use the selected design?

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Confirm using a named receipt template.
- **Must show** Template name
- **Must allow** Use design (Confirm); Cancel (Cancel)
- **States to cover** Available offline. A missing custom template cannot be loaded.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

### Save design as template

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Save a reusable copy of a valid receipt design.
- **Must show** Instruction
- **Must allow** Save template (Confirm); Cancel (Cancel)
- **States to cover** An invalid working design fails before opening the dialog. Save failure produces “Could not save template: {reason}”.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

### Import receipt design

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Choose a file containing a receipt design.
- **Must show** File picker
- **Must allow** Open (Choose one file); Cancel (Cancel)
- **States to cover** Unavailable files or unusable content can produce “That file is not a valid receipt design.” An imported invalid design may produce “Imported with warning: {reason}”.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

### Export receipt design

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Choose a location for a copy of the working design.
- **Must show** Destination file
- **Must allow** Save (Choose destination); Cancel (Cancel)
- **States to cover** Export works offline. The export path does not run the normal Save validation first.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

### Saved receipt versions

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Pick a past receipt design to restore into the editor.
- **Must show** Version choices
- **Must allow** Select version (Choose a listed version); Cancel (Cancel)
- **States to cover** If there are no saved versions the app reports “No saved versions yet. Versions are saved automatically when you save or apply changes.” without opening the choices.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

### Choose the shop logo

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Choose a picture that identifies the shop on receipts and in the app.
- **Must show** File choices
- **Must allow** Open (Choose an existing picture); Cancel (Cancel)
- **States to cover** After saving, either entry point can report “The logo was saved but could not be shown.”
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

### AI Assistant

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Signed-in owners and cashiers. Owner-only actions require an owner.
- **Goal** Ask questions about the shop and request eligible changes to review.
- **Must show** Conversation; Suggested questions; Read sources and destinations; Proposed changes; Service and speech status
- **Must allow** Ask or choose a suggestion (Enter or Ask); Confirm or Cancel (Named action on a proposal); Confirm all changes (Named action with multiple pending proposals); New chat or Stop (Named action); Speak or Read answer (Named action); Open a destination (Choose a linked action)
- **States to cover** Empty conversation offers “Start a conversation”. While awaiting response shows “Thinking…” and Stop. If unavailable, shows the reason. Owner can go to AI settings from an eligible error; cashier can ask the owner.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

### AI Assistant (current work)

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Signed-in owners and cashiers. Owner-only actions require an owner.
- **Goal** Ask about the work already open without navigating away first.
- **Must show** Active work context; Conversation and proposals; Readiness and speech status
- **Must allow** Ask (Enter or send); Confirm changes or Cancel (Proposal’s named action); Close (Escape or Ctrl+J; Close action or double-click outside the Assistant); New chat (Named action); Speak or Read answer (Named action)
- **States to cover** Empty conversation gives example questions. Missing key, AI switched off or service failure is reported separately from the active work. Closing stops speech; it does not itself clear chat.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

### Settings

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Manage the shop, tills, accounts and optional services.
- **Must show** Shop & logo; Billing; Receipt printer; Users; Backups; AI assistant; Appearance; About, updates & uninstall
- **Must allow** Save settings (Save in the applicable section); Open or remove logo (Choose picture… or Remove logo); Test print or Open cash drawer (Named action); Add user or Change (Named action for an account); Backup now or Restore (Named action; Restore from another file… for unlisted file); Test AI or open provider instructions (Test AI or Open); Open data or logs, save support package (Named actions under About); Check now or Uninstall VetPOS… (Named actions under About)
- **States to cover** Shows saved configuration. Selected changes may report success or a plain-language validation message. Cashiers cannot open Settings via signed-in navigation. Local configuration and backups are available offline; connected AI and online update checks can fail separately.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

### Add a user

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Create a cashier or owner account.
- **Must show** Instruction; Role help
- **Must allow** Add user (Confirm); Cancel (Cancel)
- **States to cover** Validation stays in the dialog, including duplicate usernames and attempts to disable the last active owner.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

### Change {full name}

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Change an existing account, its permissions or its sign-in access.
- **Must show** Instruction; Role help
- **Must allow** Save (Confirm); Cancel (Cancel)
- **States to cover** Validation stays in the dialog, including duplicate usernames and attempts to disable the last active owner.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

### Choose a folder for a second copy (e.g. a USB drive)

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Select an optional second backup destination.
- **Must show** Folder chooser
- **Must allow** Select folder (Confirm); Cancel (Cancel)
- **States to cover** Local chooser is available offline. An empty second destination can be saved.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

### Choose a backup to restore

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Select a backup file that is not in the displayed list.
- **Must show** File picker
- **Must allow** Open (Select a backup file); Cancel (Cancel)
- **States to cover** Available locally. File validity is checked by the restore operation.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

### Restore this backup?

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Confirm replacing current shop data with a backup.
- **Must show** Backup name and consequence
- **Must allow** Restore (Confirm); Cancel (Cancel)
- **States to cover** Restore works locally. Failed verification or failed replacement reports an error; success prompts restart.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

### Data restored

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Tell the owner that restored data will be loaded after restart.
- **Must show** Completion
- **Must allow** Acknowledge (Dismiss completion)
- **States to cover** Reached only on successful data replacement.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

### Uninstall VetPOS?

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Confirm removing the app and optionally removing its shop data.
- **Must show** Consequence; Data choice
- **Must allow** Uninstall (Confirm); Cancel (Cancel)
- **States to cover** Portable copy sends the user to the system’s app list and reports that it was not installed with Setup. Unexpected files in the data folder prevent automatic deletion and a copy is kept in Documents.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

### Receipt draft autosave

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners initiate the underlying edits. No direct cashier action.
- **Goal** Preserve eligible unfinished receipt designs for recovery.
- **Must show** Recovery status
- **Must allow** Autosave (Automatic every 10 seconds while eligible); Restore unsaved changes (Bill editor action); Discard (Bill editor recovery action)
- **States to cover** Draft timer is started by the editor. Manual Save clears the draft. File access failures during autosave are ignored in the workflow.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

### Change my PIN

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Current Owner or Cashier.
- **Goal** Change the current staff member’s PIN.
- **Must show** “Your PIN is 4 to 8 digits. Nobody else can see it.”
- **Must allow** “Change PIN” validates and saves the new PIN. A successful submission shows “Your PIN is changed.”
- **States to cover** Different new PINs: “The new PINs are not the same.” Wrong current PIN: “Your current PIN is not right.” Invalid new PIN: “A PIN is 4 to 8 digits.”
- **Constraints** Keyboard-first where interactive. Visual choices are open.

### Update ready

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Signed-in Owner and Cashier.
- **Goal** Let the user restart at a safe point after an update is ready.
- **Must show** “Update ready. Restart when you finish work.” Version is available in additional help text.
- **Must allow** “Later” dismisses the prompt; it can install on exit. “Restart now” saves the current billing draft and creates a backup before applying the update and reopening.
- **States to cover** The reminder is absent before a version is ready and after dismissal. “The update installs by itself the next time VetPOS closes.” is shown after Later.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

### Unsupported system

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Anyone opening VetPOS.
- **Goal** Explain why VetPOS cannot start.
- **Must show** “VetPOS needs Windows 10 (version 1809 or newer) or Windows 11. Please update Windows.” or “VetPOS needs 64-bit Windows.”
- **Must allow** Acknowledge the notice. The application exits.
- **States to cover** A supported machine proceeds to normal startup.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

### Data folder unavailable

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Anyone opening VetPOS.
- **Goal** Tell the user why startup stopped before opening shop data.
- **Must show** “VetPOS cannot create its data folder.” followed by system details.
- **Must allow** Acknowledge. VetPOS exits.
- **States to cover** The system details depend on the failing operation.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

### Damaged shop data recovery

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Anyone opening this copy before sign-in.
- **Goal** Offer startup recovery using the most recent backup file by write time.
- **Must show** “The shop’s database file is damaged, so VetPOS cannot open it safely.” Restore offer gives backup timestamp and support reference.
- **Must allow** Yes moves damaged data aside, copies the chosen backup and tries to restart. No leads to support instructions. No backup leads directly to support instructions.
- **States to cover** Automatic restoration can fail and leave a support reference. The known damaged files are retained under a different name if moved successfully.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

### Damaged data support message

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Anyone affected at start.
- **Goal** Give the operator a support reference and available backup location.
- **Must show** Paths and reference vary. Failures can say “The backup could not be restored automatically. Call support with this number: {reference}”.
- **Must allow** Acknowledge. VetPOS exits.
- **States to cover** No sales open in this state.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

### Startup error

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Anyone affected at start.
- **Goal** Explain the failure and provide a reference for support.
- **Must show** “VetPOS could not start.” followed by recovery instructions or error details.
- **Must allow** Close the app. When offered, copy details or open the logs folder.
- **States to cover** If the normal loading surface is unavailable, a system message is used.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

### Application error

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Anyone using the affected operation.
- **Goal** Explain problems during a session.
- **Must show** Business errors use specific wording. Known failures can include a reference; unexpected errors can say “That did not work, but your data is safe. Try again; if it repeats, tell support: {reference}.”
- **Must allow** Correct the stated problem, retry, or note the support reference. Acknowledge the fallback system message if shown.
- **States to cover** AI connectivity problems use warnings. Background task failures may only be logged.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

### Automatic backup

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Runs for the shop; owners manage configuration.
- **Goal** Keep a recent verified copy of shop records.
- **Must show** Backup details and time are available to owners in Settings. An overdue verified backup can appear under Notifications.
- **Must allow** Owner can make a manual backup, configure an extra destination or restore a selected copy.
- **States to cover** First check after 20 seconds, then hourly. The scheduler waits if an automatic backup is recent. Internal failure logging may be the immediate result.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

### Automatic updates

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Runs for signed-in shop users; Settings are owner-only.
- **Goal** Check for an available version and prepare it without interrupting an active till.
- **Must show** A prepared version shows “Update ready. Restart when you finish work.” Manual checks show progress and errors.
- **Must allow** The user can restart when work is done or choose Later. The owner can check manually or cancel a manual check.
- **States to cover** About 10 seconds after sign-in if eligible, then every two hours. Automatic activity stops when the till becomes busy; next eligible retry is scheduled.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

### Session maintenance

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Owner and Cashier while signed in.
- **Goal** Save unfinished work, refresh shop notices and lock an idle session.
- **Must show** Draft restore offer on Billing, updated notices, or Lock screen when eligible.
- **Must allow** Restore or discard a stored draft. Follow notices. Unlock or switch user after idle lock.
- **States to cover** Draft changes wait 400 ms before saving. Notices first refresh after 30 seconds then every three minutes. Idle is checked every 30 seconds.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

### Test receipt

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Owner validating the setup.
- **Goal** Check a receipt before customer use.
- **Must show** Sample items, amounts, tender and applicable receipt marks.
- **Must allow** Send a test, correct the setup and try again.
- **States to cover** Device ready, missing printer, invalid design, output written locally, print failure.
- **Constraints** Keyboard access; supported paper; visual choices open.

## Self-check

| Check | Result |
|---|---|
| Inventory matches individual entries | 94 inventory entries and 94 corresponding files. No unmatched or duplicate paths. All eight required detail sections are present in every entry. |
| Inventory counts | 15 screens, 58 dialogs (two inactive Billing commands included), 4 print outputs, 7 popup menus, 1 suggestion list, 3 notification entries, 5 background-process entries and 1 spreadsheet export. |
| Data model | All 21 application record collections are documented. Internal storage bookkeeping is indexed only in Developer notes. |
| Rules and sources | 70 numbered rules, with examples. Four additional discrepancy or verification entries. IDs map to source files in Developer notes. |
| Keyboard and scanner | 62 contextual entries, with grouped keys counted once per entry. Includes overlapping and inactive declarations. Windows key routing remains untested. |
| Settings | 34 shop and computer settings, plus 10 receipt-wide values. Component options, shop logo, user records and temporary values described separately. |
| Wording | 1,687 distinct source-visible wording templates identified. Technical chooser strings are listed in Developer notes. Generated provider output and system-controlled wording vary. |
| Visual-word scan | Removed 3 incidental terms during final assembly (2 in screen prose and 1 synthetic product descriptor). Retained exact functional text, payment names and settings choices when wording is itself part of the requested evidence. The wording audit flagged 84 distinct matches before cleanup, including payment terminology. |
| Technology-word scan | Moved 5 file-name or chooser-filter strings to Developer notes. Provider names and output format names are functional choices. Inventory CSV contains source paths by request. |
| Windows and keyboard walkthroughs | The flow chapter marks each flow Not run. Automated tests: 213 passed, zero failures or skips. Windows app, startup/RAM/CPU, scanner, device printing and offline Windows walkthroughs were not run. |
| Existing test plan | Build passed. Portable logic and data tests passed. Windows cases in the project test plan remain unverified. |
| UNKNOWN and CONFLICT | Registry below; the consolidated chapters retain local context. |

### Discrepancies and open questions

| Reference | Finding |
|---|---|
| Build and Windows verification | UNKNOWN U01. First launch, minimum application dimensions, scale, keyboard-only traversal, older-laptop performance, offline walkthrough and physical hardware remain unmeasured on Windows. |
| Capacity and usage | UNKNOWN U04. No verified maximum total product or bill count and no measured workflow frequencies. The workload benchmark and estimated priorities are documented. |
| Paid bill replacement | CONFLICT. Wording suggests a difference or refund. Original void and replacement payment are independent. Quitting before paying the replacement can leave only the original void. |
| Billing draft metadata | CONFLICT. Hold and recovery restore cart detail but omit customer, note and replacement context. Hold can retain live customer or note state after moving the items out. |
| Receipt printing | CONFLICT. A reprint success notice can follow a warning in Past bills. Real receipt content omits batch and expiry values and its customer placeholder uses Walk-in. |
| Notifications | CONFLICT. Held-bill guidance suggests discard with F9, while the recall chooser has no direct discard action. |
| Inventory and stock delivery | CONFLICT. Stock in contains handlers for delivery note and clearing the supplier without corresponding visible controls found. |
| Settings and receipt editor | UNKNOWN. Device-dependent receipt features, save/recovery behavior on abrupt Windows shutdown and malformed or legacy receipt inputs require runtime exercise. |
| [Business rules](#business-rules) |  B71  /  CONFLICT  /  Sign-in behavior specifies and implements a 30-second wait after five failures. An accompanying developer comment says two minutes.  |
| [Business rules](#business-rules) |  B72  /  CONFLICT  /  Earlier backup guidance specifies retaining 14 copies. The implemented setting defaults to 30 with an adjustable range.  |
| [Business rules](#business-rules) |  B73  /  UNKNOWN  /  Exact power-cut interruption behavior during sale, hold, recall and automatic draft writes. The Billing, saved cart and backup handling were checked through source inspection.  |
| [Business rules](#business-rules) |  B74  /  UNKNOWN  /  End-to-end responsiveness on the target till with 10,000 products and 50,000 bills. The local data test met its search and bill retrieval thresholds.  |
| [AI features](#ai-features) | CONFLICT: Applying an existing receipt proposal revalidates its content and leaves the AI switch unchecked. Confirming an existing general proposal rechecks owner permission and leaves that switch unchecked. Both features check the switch when starting a new request. |
| [AI features](#ai-features) | UNKNOWN: Live provider access, generated answers, speech on target hardware and keyboard-only proposal approval. |
| [Settings](#settings) | CONFLICT: About exposes Check now, but a manually editable update source is absent from its visible controls. A stored general appearance choice exists, while current startup applies a fixed appearance. |
| [Settings](#settings) | UNKNOWN: Runtime validation of printer-specific output and the visible effect of advanced receipt values that lack manual controls. |
| [Alerts and notifications](#alerts-and-notifications) | The wording catalog contains additional action prompts, empty states, confirmations, results and validation details for each workflow. UNKNOWN Live operating-system, printer driver, speech and AI provider wording depends on the environment and response. |
| [User-visible wording](#user-visible-wording) | The interface wording is in English. The assistant offers English, Sinhala, Tamil and Singlish prompts and asks the service to reply in the user’s language. Receipt text can contain Sinhala and Tamil. Whether a specific printer renders those scripts is UNKNOWN without a test print. |
| [Functional constraints](#functional-constraints) | - Project response targets: startup under 4 seconds on HDD and 2 seconds on SSD, login to Home under 1 second, add scan under 100 ms, open Billing and Products under 300 ms, product search with 10,000 products under 100 ms, idle memory under 250 MB, billing memory under 400 MB, idle CPU under 3%. Past bills benchmark target is under 300 ms for a page from 50,000 bills. These are targets and workload references. Maximum supported catalogue and transaction counts are UNKNOWN U04. |
| [Functional constraints](#functional-constraints) | - The interface text in this working copy is English. Dedicated Sinhala and Tamil language choices and localized receipt or printer character coverage are UNKNOWN U05. |
| [Notifications](#notifications) | CONFLICT C01. Notifications advertises Esc, but the signed-in Esc handler checks Search, Help and the account menu and does not check Notifications alone. |
| [Billing](#billing) | UNKNOWN: Physical scanner handling, focus behavior with real devices, and the displayed state after an abrupt stop inside the draft-save delay were not exercised. |
| [Take payment](#take-payment) | CONFLICT: “Pay and print” is the exact action label. Actual printing depends on Auto-print and a configured printer. |
| [Past bills](#past-bills) | CONFLICT: The dialog promises a search by bill number, customer or item. Only exact bill number search is implemented. The owner approval tooltip accompanies actions that can open the approval step for cashiers. |
| [Restore the unfinished bill?](#restore-the-unfinished-bill) | UNKNOWN: Whether a particular crash falls before or after the queued write depends on timing. |
| [Pick batch — {product}](#pick-batch--product) | CONFLICT: The wording offers an exact batch. Only the chosen selling price group is carried to checkout. |
| [Change bill {number}?](#change-bill-number) | CONFLICT: Guidance refers to settling only the difference or refunding. No dedicated refund or computed difference is recorded here; checkout takes payment for the adjusted bill. |
| [Return items from bill {number}?](#return-items-from-bill-number) | CONFLICT: Guidance refers to settling only the difference or refunding. No dedicated refund or computed difference is recorded here; checkout takes payment for the adjusted bill. |
| [Sale receipt](#sale-receipt) | UNKNOWN: Actual output with a physical printer, drawer and special scripts was not checked. CONFLICT: The receipt supports batch and expiry information for items, while real sale receipts do not receive those values. |
| [Bill draft autosave](#bill-draft-autosave) | UNKNOWN: The exact last successfully persisted cart after a real interruption was not tested. |
| [New product / product name](#new-product--product-name) | UNKNOWN: Actual focus and last-field Enter sequence with every conditional medicine and expiry field has not been exercised on Windows. |
| [Stock in](#stock-in) | UNKNOWN: Keyboard-only access to Remove line was not found in authored actions. Actual keyboard navigation among date inputs was not run. |
| [Labels](#labels) | UNKNOWN: Printer behavior, barcode readability across media, and timing with consecutive scans were not tested. |
| [Print labels — choose printer](#print-labels--choose-printer) | UNKNOWN: System chooser wording, initial focus, default printer and behavior without installed printers depend on equipment and were not run. |
| [VetPOS labels](#vetpos-labels) | UNKNOWN: Physical alignment and readability for specific printer and stock combinations were not tested. |
| [Reports](#reports) | CONFLICT: The stock report binds expired quantity but reserves zero space for it, and Stock value export omits it. Use Low stock & expiry for explicit expired counts. UNKNOWN: Windows behavior for keyboard-only selection and switching periods was not exercised. |
| [Reports — save exported report](#reports--save-exported-report) | UNKNOWN: Exact system wording for name collisions and confirmation, default path, and associated app behavior were not tested. |
| [Export PDF — report](#export-pdf--report) | UNKNOWN: Opening the exported file with installed system applications was not exercised. |
| [Export Excel — report](#export-excel--report) | UNKNOWN: Opening the exported file with installed system applications was not exercised. |
| [Bill editor](#bill-editor) | CONFLICT: The checker flags an empty QR code as an Error, but the Save and Test print gate only checks for known component types and visible Items and Total. CONFLICT: draft/history snapshots hold the receipt design, with no restoration of unsaved shop or printer options. UNKNOWN: printer-specific output, exact undo behavior for printer settings, and keyboard traversal on Windows. |
| [Design with AI](#design-with-ai) | CONFLICT: Apply revalidates required content but does not reread the AI enabled setting for an already staged proposal. UNKNOWN: the selected provider’s actual response to any particular request. |
| [Reset to Classic?](#reset-to-classic) | UNKNOWN: keyboard focus order and native dialog text were not verified on Windows. |
| [Use the selected design?](#use-the-selected-design) | UNKNOWN: keyboard focus order and native dialog text were not verified on Windows. |
| [Save design as template](#save-design-as-template) | UNKNOWN: keyboard focus order and native dialog text were not verified on Windows. |
| [Import receipt design](#import-receipt-design) | UNKNOWN: keyboard focus order and native dialog text were not verified on Windows. |
| [Export receipt design](#export-receipt-design) | UNKNOWN: keyboard focus order and native dialog text were not verified on Windows. |
| [Saved receipt versions](#saved-receipt-versions) | UNKNOWN: keyboard focus order and native dialog text were not verified on Windows. |
| [Choose the shop logo](#choose-the-shop-logo) | UNKNOWN: keyboard focus order and native dialog text were not verified on Windows. |
| [AI Assistant](#ai-assistant) | Ctrl+7 opens it; question field receives focus. Enter submits and Shift+Enter permits another line. Tab can reach focusable actions, but per-proposal Confirm/Cancel and Confirm all changes are not in normal tab order. Keyboard-only reachability through other methods is UNKNOWN. |
| [AI Assistant](#ai-assistant) | CONFLICT: one Assistant entry is requested by the testing checklist, but the full and contextual entry points both exist. UNKNOWN: live provider answers and speech operation. |
| [AI Assistant (current work)](#ai-assistant-current-work) | UNKNOWN: physical scanner operation when this question field has focus and full keyboard reachability of approvals. |
| [Settings](#settings) | UNKNOWN: complete keyboard traversal and selected native dialog behavior. CONFLICT: update source is loaded and has a save operation, but it is not exposed in About. |
| [Add a user](#add-a-user) | UNKNOWN: keyboard focus order and native dialog text were not verified on Windows. |
| [Change {full name}](#change-full-name) | UNKNOWN: keyboard focus order and native dialog text were not verified on Windows. |
| [Choose a folder for a second copy (e.g. a USB drive)](#choose-a-folder-for-a-second-copy-eg-a-usb-drive) | UNKNOWN: keyboard focus order and native dialog text were not verified on Windows. |
| [Choose a backup to restore](#choose-a-backup-to-restore) | UNKNOWN: keyboard focus order and native dialog text were not verified on Windows. |
| [Restore this backup?](#restore-this-backup) | UNKNOWN: keyboard focus order and native dialog text were not verified on Windows. |
| [Data restored](#data-restored) | UNKNOWN: keyboard focus order and native dialog text were not verified on Windows. |
| [Uninstall VetPOS?](#uninstall-vetpos) | UNKNOWN: keyboard focus order and native dialog text were not verified on Windows. |
| [Receipt draft autosave](#receipt-draft-autosave) | CONFLICT: recovery is described as unsaved receipt changes, but shop and printer settings outside the receipt design are omitted. |
| [Test receipt](#test-receipt) | UNKNOWN: Physical device output, script rendering, and focus order have not been tested. |
