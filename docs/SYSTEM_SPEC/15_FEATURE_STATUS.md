# Feature status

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

The [self-check](SELF_CHECK.md) indexes specific discrepancies and open questions. Design priorities are in [Screen briefs](16_SCREEN_BRIEFS.md).
