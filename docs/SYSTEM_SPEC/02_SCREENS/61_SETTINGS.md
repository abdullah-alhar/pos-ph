# Settings

- Type: screen
- Purpose: Manage the shop, tills, accounts and optional services.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Choose Settings, press Ctrl+6, follow a permitted AI Assistant destination, or open a backup alert.
- Where the user goes next: Use one of eight settings sections, open a chooser or confirmation, or return to another signed-in screen.
- How often used: Occasional (workflow estimate)
- Priority for the user: Important

## Information shown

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

## Things the user can do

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

## Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Shop details | Text, saved shop values | Name required; other values optional | Enter the shop name. |
| Stock sale, automatic receipt and removal prompt | On/off | Defaults off/on/on | Save applies |
| Auto-lock minutes | Whole number; 0 | 0–240 | Auto-lock minutes must be a number from 0 to 240. |
| Printer options | Connection choice, printer name, address, port, paper, cut, drawer, copies | Port 1–65535 and copies 1–3 | Port must be a number from 1 to 65535.; Copies must be a number from 1 to 3. |
| Backup options | On/off, retained count, second location | 3–365 backups, optional second location | Backups to keep must be a number from 3 to 365. |
| AI provider/model/address/key | Choice and text; masked key input | Key required for hosted choices that require it; custom provider requires a model and acceptable address | Save or Test AI checks current values. |
| Preferences | Named preset and Lite mode choice | Immediate save | Choose a value. |

## States

Shows saved configuration. Selected changes may report success or a plain-language validation message. Cashiers cannot open Settings via signed-in navigation. Local configuration and backups are available offline; connected AI and online update checks can fail separately.

## Keyboard

Ctrl+6 opens Settings. Tab, arrows on choice fields, and normal activation keys are expected; individual sections have no explicit shortcut found. Some actions use a separate operating system chooser. No special scanner handling or specific initial focus was found.

## Rules touched

See [Settings](../09_SETTINGS.md), [Users and permissions](../01_USERS_ROLES_PERMISSIONS.md), and [Backups](../11_OFFLINE_UPDATES_BACKUP.md).

## Edge cases

- Blank shop name → Save blocked.
- Out-of-range copy count → validation message.
- Change AI provider → current key can be replaced or cleared on Save.
- No backup files → no entries; Restore from another file remains available.
- No installed printer → no local printer to select.
- Last active owner cannot be turned off.

## Open questions

UNKNOWN: complete keyboard traversal and selected native dialog behavior. CONFLICT: update source is loaded and has a save operation, but it is not exposed in About.
