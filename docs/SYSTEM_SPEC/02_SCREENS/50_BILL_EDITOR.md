# Bill editor

- Type: screen
- Purpose: Maintain the receipt design and verify what customers will receive.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Choose Bill editor or press Ctrl+5. An owner can also follow the AI Assistant’s Bill editor action.
- Where the user goes next: Go to another signed-in screen, review a proposal, open a file chooser, or open saved versions.
- How often used: Occasional (workflow estimate)
- Priority for the user: Important

## Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Current design | Saved state and ordered list of receipt components, including selected, excluded and locked entries | Saved or Not saved; Items; Total | From saved design or edits in the current session |
| Receipt preview | Rendered test receipt, estimated paper use and optional printer text | About 17 cm of paper; 80 or 58 mm | Uses sample data initially; My latest bill uses the latest eligible bill or falls back to sample |
| Check | Errors, warnings and tips with applicable fixes | The receipt does not show the items bought. | Recomputed for each design or pending AI proposal |
| Recovery | Previous unsaved design and recovery actions | You have unsaved receipt changes from an earlier session. | When a differing saved draft is found |
| Design with AI | Sample requests, conversation and change summary | AI preview ready | When asking the receipt helper; see its own brief |

## Things the user can do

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

## Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Shop name, address, phone, email | Text, existing shop details | Name required; all values trimmed on save | Enter the shop name. |
| Receipt options | Two receipt messages, two exposed paper feed allowances, paper width, copy count, automatic cut, drawer on cash, COPY mark | Defaults from saved receipt/printer options; copies clamped to 1–3 on save | Ctrl+S saves |
| Component options | Depends on selected component; see Settings reference | Thirteen component types; reusable fields available for text | Changes affect preview |
| Preview options | Sample or latest bill; printer text on/off; magnification | Display defaults to sample; magnification range 75–250% | Ctrl plus or minus adjusts |
| AI request | Free text; starts blank | Nonblank to ask; pending proposal separately approved | Enter asks; Shift+Enter does not submit |

## States

Starts with saved design or Classic on first use. Empty or damaged saved content offers Restore default design, Add items and Add total. Warnings and tips may offer one-step fixes. Offline manual editing works; the connected assistant can fail independently. Invalid required components block Save and Test print.

## Keyboard

Ctrl+5 opens it. Ctrl+S saves; Ctrl+Z/Ctrl+Y undo and redo; Ctrl+D duplicates; Alt+Up/Down moves; Ctrl plus/minus changes preview magnification. Escape clears component selection outside a choice control; Delete removes a selected unlocked component outside text entry. Initial selection is the first component if there is no retained selection. No editor scanner handler was found.

## Rules touched

See [Receipt settings](../09_SETTINGS.md#receipt-design), [Printing and hardware](../07_PRINTING_AND_HARDWARE.md), and [Business rules](../05_BUSINESS_RULES.md).

## Edge cases

- No sales yet → sample preview and “There is no bill yet; showing a sample.”
- Final required component removed or excluded → validation fails.
- Template unwanted → decline; accepted change is undoable.
- Locked component → cannot move or remove it through the normal commands.
- No configured printer → “Set up the printer first (Settings → Printer).”
- Empty imported design → may remain in editor with warning, but Save is blocked.
- Exiting with a pending AI proposal suppresses the draft autosave.

## Open questions

CONFLICT: The checker flags an empty QR code as an Error, but the Save and Test print gate only checks for known component types and visible Items and Total. CONFLICT: draft/history snapshots hold the receipt design, with no restoration of unsaved shop or printer options. UNKNOWN: printer-specific output, exact undo behavior for printer settings, and keyboard traversal on Windows.
