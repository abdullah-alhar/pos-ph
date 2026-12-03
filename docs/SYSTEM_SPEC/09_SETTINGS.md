# Settings

An owner opens Settings with Ctrl+6. Each section with a Save action saves independently. Appearance choices and shop logo changes apply immediately. The owner can also edit related receipt and printer options in **Bill editor**. Cashiers have no Settings access, but can change their own PIN using the account menu. The signed-in navigation preference can be changed by either role.

The **34 shop and computer settings** are counted in the first seven sections below. This count includes internal defaults, legacy values and the saved key hint. User accounts, the shared logo, receipt design, and temporary job options are documented separately so they are not counted twice.

## Shop (5)

| Setting | What it does and allowed values | Default | Who changes it |
| --- | --- | --- | --- |
| Shop name | Shop identity used on receipts and reports. Required text. Space around it is removed. | My Vet Shop, usually replaced during initial setup | Owner |
| Address | Text used on receipts and in the shop’s contact details. Optional. | Blank | Owner |
| Phone | Text used on receipts and in the shop’s contact details. Optional. | Blank | Owner |
| Email | Text available on receipts. Optional. | Blank | Owner |
| Currency | Sri Lankan rupee with cents. Single supported currency. | LKR (Rs) | No edit action |

The logo is a separate shared shop asset. It accepts PNG, JPEG and BMP files, starts absent, and is changed or removed immediately by the owner in Shop & logo or Bill editor.

## Billing (4)

| Setting | What it does and allowed values | Default | Who changes it |
| --- | --- | --- | --- |
| Allow selling more than the stock shows | On allows an above-stock sale with a warning and records it. Off blocks such sales. | Off | Owner |
| Print the receipt after every sale | Requests a receipt automatically after a successful sale. | On | Owner |
| Ask before removing an item from the bill | Requires a confirmation for the standard remove-item action. | On | Owner |
| Idle minutes before lock | Whole number 0–240. Zero disables automatic locking. | 0 | Owner |

Discount limits and discount approval PINs have no setting. The same sale calculation checks continue to apply.

## Receipt printer (9)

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

Test print in Settings uses the entered connection and paper settings before saving. Open cash drawer uses the saved printer settings. See [Printing and hardware](07_PRINTING_AND_HARDWARE.md).

## Backups (3)

| Setting | What it does and allowed values | Default | Who changes it |
| --- | --- | --- | --- |
| Make a backup every day automatically | Enables automatic daily backup. Manual backup remains available. | On | Owner |
| Backups to keep | Whole number 3–365. Normal automatic and manual backup retention. | 30 | Owner |
| Second-copy destination | Optional accessible folder, for example on a removable drive. | Blank | Owner |

Manual creation, opening the backups folder and restoring an existing backup are separate actions. See [Offline, updates and backups](11_OFFLINE_UPDATES_BACKUP.md).

## AI service (6)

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

Provider guidance and test outcomes can vary. The app shows the current provider’s getting-started instructions and optionally opens its service page. Test AI checks entered values without saving. A custom service needs an explicit model. See [AI features](08_AI_FEATURES.md).

## Appearance and performance (5)

| Setting | What it does | Default | Who changes it |
| --- | --- | --- | --- |
| Appearance preset | Immediately applies one of seven named presets. | First preset | Owner |
| Lite mode | Auto, On or Off. Auto enables Lite mode on a computer reporting at most two processors or approximately 4 GB of memory. | Auto | Owner |
| Navigation preference | Saves either presentation choice for signed-in work when the user changes it. | Reduced navigation presentation | Signed-in staff |
| Operating-system appearance preference | Retained setting. Current startup applies a single fixed presentation. | System | No exposed edit action |
| Legacy collapsed navigation preference | Retained setting. Current controls use the saved navigation preference instead. | Off | No current edit action |

## Updates (2)

| Setting | What it does | Default | Who changes it |
| --- | --- | --- | --- |
| Update source | Release folder or address configured outside the visible Settings controls. No custom source uses the built-in source. | Blank | Installation or support only |
| Check automatically | Allows the normal background check after sign-in. Check now is a separate action. | On | No exposed edit action |

About shows version, data location and update status. It offers manual update checks, data folder, logs, a support file, and Uninstall VetPOS. Uninstall offers optional data removal separately and retains a safety copy under the conditions described in the [uninstall specification](02_SCREENS/68_UNINSTALL_VETPOS.md).

## Receipt design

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

### Component inputs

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

## Other configurable work

Users save a name, unique username, role, PIN and active status per account. These are account data rather than shop settings. See [Users, roles and permissions](01_USERS_ROLES_PERMISSIONS.md). Label stock, copies and which details to include apply to the current label job. Report filters and live Billing choices apply to the current work.

**CONFLICT:** About exposes Check now, but a manually editable update source is absent from its visible controls. A stored general appearance choice exists, while current startup applies a fixed appearance.

**UNKNOWN:** Runtime validation of printer-specific output and the visible effect of advanced receipt values that lack manual controls.
