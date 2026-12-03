# Self-check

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

## Discrepancies and open questions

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
| [Business rules](05_BUSINESS_RULES.md) |  B71  /  CONFLICT  /  Sign-in behavior specifies and implements a 30-second wait after five failures. An accompanying developer comment says two minutes.  |
| [Business rules](05_BUSINESS_RULES.md) |  B72  /  CONFLICT  /  Earlier backup guidance specifies retaining 14 copies. The implemented setting defaults to 30 with an adjustable range.  |
| [Business rules](05_BUSINESS_RULES.md) |  B73  /  UNKNOWN  /  Exact power-cut interruption behavior during sale, hold, recall and automatic draft writes. The Billing, saved cart and backup handling were checked through source inspection.  |
| [Business rules](05_BUSINESS_RULES.md) |  B74  /  UNKNOWN  /  End-to-end responsiveness on the target till with 10,000 products and 50,000 bills. The local data test met its search and bill retrieval thresholds.  |
| [AI features](08_AI_FEATURES.md) | CONFLICT: Applying an existing receipt proposal revalidates its content and leaves the AI switch unchecked. Confirming an existing general proposal rechecks owner permission and leaves that switch unchecked. Both features check the switch when starting a new request. |
| [AI features](08_AI_FEATURES.md) | UNKNOWN: Live provider access, generated answers, speech on target hardware and keyboard-only proposal approval. |
| [Settings](09_SETTINGS.md) | CONFLICT: About exposes Check now, but a manually editable update source is absent from its visible controls. A stored general appearance choice exists, while current startup applies a fixed appearance. |
| [Settings](09_SETTINGS.md) | UNKNOWN: Runtime validation of printer-specific output and the visible effect of advanced receipt values that lack manual controls. |
| [Alerts and notifications](10_ALERTS_AND_NOTIFICATIONS.md) | The wording catalog contains additional action prompts, empty states, confirmations, results and validation details for each workflow. UNKNOWN Live operating-system, printer driver, speech and AI provider wording depends on the environment and response. |
| [User-visible wording](12_ALL_TEXT_STRINGS.md) | The interface wording is in English. The assistant offers English, Sinhala, Tamil and Singlish prompts and asks the service to reply in the user’s language. Receipt text can contain Sinhala and Tamil. Whether a specific printer renders those scripts is UNKNOWN without a test print. |
| [Functional constraints](14_CONSTRAINTS.md) | - Project response targets: startup under 4 seconds on HDD and 2 seconds on SSD, login to Home under 1 second, add scan under 100 ms, open Billing and Products under 300 ms, product search with 10,000 products under 100 ms, idle memory under 250 MB, billing memory under 400 MB, idle CPU under 3%. Past bills benchmark target is under 300 ms for a page from 50,000 bills. These are targets and workload references. Maximum supported catalogue and transaction counts are UNKNOWN U04. |
| [Functional constraints](14_CONSTRAINTS.md) | - The interface text in this working copy is English. Dedicated Sinhala and Tamil language choices and localized receipt or printer character coverage are UNKNOWN U05. |
| [Notifications](02_SCREENS/08_notifications.md) | CONFLICT C01. Notifications advertises Esc, but the signed-in Esc handler checks Search, Help and the account menu and does not check Notifications alone. |
| [Billing](02_SCREENS/10_billing.md) | UNKNOWN: Physical scanner handling, focus behavior with real devices, and the displayed state after an abrupt stop inside the draft-save delay were not exercised. |
| [Take payment](02_SCREENS/14_take_payment.md) | CONFLICT: “Pay and print” is the exact action label. Actual printing depends on Auto-print and a configured printer. |
| [Past bills](02_SCREENS/15_past_bills.md) | CONFLICT: The dialog promises a search by bill number, customer or item. Only exact bill number search is implemented. The owner approval tooltip accompanies actions that can open the approval step for cashiers. |
| [Restore the unfinished bill?](02_SCREENS/16_draft_recovery.md) | UNKNOWN: Whether a particular crash falls before or after the queued write depends on timing. |
| [Pick batch — {product}](02_SCREENS/29c_pick_batch.md) | CONFLICT: The wording offers an exact batch. Only the chosen selling price group is carried to checkout. |
| [Change bill {number}?](02_SCREENS/29e_confirm_change.md) | CONFLICT: Guidance refers to settling only the difference or refunding. No dedicated refund or computed difference is recorded here; checkout takes payment for the adjusted bill. |
| [Return items from bill {number}?](02_SCREENS/29f_confirm_return.md) | CONFLICT: Guidance refers to settling only the difference or refunding. No dedicated refund or computed difference is recorded here; checkout takes payment for the adjusted bill. |
| [Sale receipt](02_SCREENS/29j_receipt.md) | UNKNOWN: Actual output with a physical printer, drawer and special scripts was not checked. CONFLICT: The receipt supports batch and expiry information for items, while real sale receipts do not receive those values. |
| [Bill draft autosave](02_SCREENS/29k_bill_draft_autosave.md) | UNKNOWN: The exact last successfully persisted cart after a real interruption was not tested. |
| [New product / product name](02_SCREENS/31_product_editor.md) | UNKNOWN: Actual focus and last-field Enter sequence with every conditional medicine and expiry field has not been exercised on Windows. |
| [Stock in](02_SCREENS/37_stock_in.md) | UNKNOWN: Keyboard-only access to Remove line was not found in authored actions. Actual keyboard navigation among date inputs was not run. |
| [Labels](02_SCREENS/41_labels.md) | UNKNOWN: Printer behavior, barcode readability across media, and timing with consecutive scans were not tested. |
| [Print labels — choose printer](02_SCREENS/43_labels_print_dialog.md) | UNKNOWN: System chooser wording, initial focus, default printer and behavior without installed printers depend on equipment and were not run. |
| [VetPOS labels](02_SCREENS/44_labels_print_output.md) | UNKNOWN: Physical alignment and readability for specific printer and stock combinations were not tested. |
| [Reports](02_SCREENS/45_reports.md) | CONFLICT: The stock report binds expired quantity but reserves zero space for it, and Stock value export omits it. Use Low stock & expiry for explicit expired counts. UNKNOWN: Windows behavior for keyboard-only selection and switching periods was not exercised. |
| [Reports — save exported report](02_SCREENS/49_report_export_location.md) | UNKNOWN: Exact system wording for name collisions and confirmation, default path, and associated app behavior were not tested. |
| [Export PDF — report](02_SCREENS/49a_report_pdf_output.md) | UNKNOWN: Opening the exported file with installed system applications was not exercised. |
| [Export Excel — report](02_SCREENS/49b_report_excel_output.md) | UNKNOWN: Opening the exported file with installed system applications was not exercised. |
| [Bill editor](02_SCREENS/50_BILL_EDITOR.md) | CONFLICT: The checker flags an empty QR code as an Error, but the Save and Test print gate only checks for known component types and visible Items and Total. CONFLICT: draft/history snapshots hold the receipt design, with no restoration of unsaved shop or printer options. UNKNOWN: printer-specific output, exact undo behavior for printer settings, and keyboard traversal on Windows. |
| [Design with AI](02_SCREENS/51_DESIGN_WITH_AI.md) | CONFLICT: Apply revalidates required content but does not reread the AI enabled setting for an already staged proposal. UNKNOWN: the selected provider’s actual response to any particular request. |
| [Reset to Classic?](02_SCREENS/52_RESET_TO_CLASSIC.md) | UNKNOWN: keyboard focus order and native dialog text were not verified on Windows. |
| [Use the selected design?](02_SCREENS/53_USE_DESIGN.md) | UNKNOWN: keyboard focus order and native dialog text were not verified on Windows. |
| [Save design as template](02_SCREENS/54_SAVE_DESIGN_AS_TEMPLATE.md) | UNKNOWN: keyboard focus order and native dialog text were not verified on Windows. |
| [Import receipt design](02_SCREENS/55_IMPORT_DESIGN.md) | UNKNOWN: keyboard focus order and native dialog text were not verified on Windows. |
| [Export receipt design](02_SCREENS/56_EXPORT_DESIGN.md) | UNKNOWN: keyboard focus order and native dialog text were not verified on Windows. |
| [Saved receipt versions](02_SCREENS/57_SAVED_RECEIPT_VERSIONS.md) | UNKNOWN: keyboard focus order and native dialog text were not verified on Windows. |
| [Choose the shop logo](02_SCREENS/58_CHOOSE_SHOP_LOGO.md) | UNKNOWN: keyboard focus order and native dialog text were not verified on Windows. |
| [AI Assistant](02_SCREENS/59_AI_ASSISTANT.md) | Ctrl+7 opens it; question field receives focus. Enter submits and Shift+Enter permits another line. Tab can reach focusable actions, but per-proposal Confirm/Cancel and Confirm all changes are not in normal tab order. Keyboard-only reachability through other methods is UNKNOWN. |
| [AI Assistant](02_SCREENS/59_AI_ASSISTANT.md) | CONFLICT: one Assistant entry is requested by the testing checklist, but the full and contextual entry points both exist. UNKNOWN: live provider answers and speech operation. |
| [AI Assistant (current work)](02_SCREENS/60_AI_ASSISTANT_IN_CURRENT_WORK.md) | UNKNOWN: physical scanner operation when this question field has focus and full keyboard reachability of approvals. |
| [Settings](02_SCREENS/61_SETTINGS.md) | UNKNOWN: complete keyboard traversal and selected native dialog behavior. CONFLICT: update source is loaded and has a save operation, but it is not exposed in About. |
| [Add a user](02_SCREENS/62_ADD_USER.md) | UNKNOWN: keyboard focus order and native dialog text were not verified on Windows. |
| [Change {full name}](02_SCREENS/63_CHANGE_USER.md) | UNKNOWN: keyboard focus order and native dialog text were not verified on Windows. |
| [Choose a folder for a second copy (e.g. a USB drive)](02_SCREENS/64_CHOOSE_BACKUP_COPY_FOLDER.md) | UNKNOWN: keyboard focus order and native dialog text were not verified on Windows. |
| [Choose a backup to restore](02_SCREENS/65_CHOOSE_BACKUP_TO_RESTORE.md) | UNKNOWN: keyboard focus order and native dialog text were not verified on Windows. |
| [Restore this backup?](02_SCREENS/66_RESTORE_THIS_BACKUP.md) | UNKNOWN: keyboard focus order and native dialog text were not verified on Windows. |
| [Data restored](02_SCREENS/67_DATA_RESTORED.md) | UNKNOWN: keyboard focus order and native dialog text were not verified on Windows. |
| [Uninstall VetPOS?](02_SCREENS/68_UNINSTALL_VETPOS.md) | UNKNOWN: keyboard focus order and native dialog text were not verified on Windows. |
| [Receipt draft autosave](02_SCREENS/69_RECEIPT_DRAFT_AUTOSAVE.md) | CONFLICT: recovery is described as unsaved receipt changes, but shop and printer settings outside the receipt design are omitted. |
| [Test receipt](02_SCREENS/91_test_receipt.md) | UNKNOWN: Physical device output, script rendering, and focus order have not been tested. |
