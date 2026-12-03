# Receipt draft autosave

- Type: background process
- Purpose: Preserve eligible unfinished receipt designs for recovery.
- Used by: Owners initiate the underlying edits. No direct cashier action.
- How to reach it: Automatically while Bill editor is open with unpublished receipt work.
- Where the user goes next: Return to Bill editor and Restore unsaved changes if a distinct draft is found.
- How often used: During active receipt editing (workflow estimate)
- Priority for the user: Important

## Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Recovery status | Whether an earlier unsaved receipt design is available | You have unsaved receipt changes from an earlier session. | On editor initialization when a distinct draft exists |

## Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Autosave | Automatic every 10 seconds while eligible | Stores working receipt design on the computer. |
| Restore unsaved changes | Bill editor action | Loads draft into editor without saving it for future receipts. |
| Discard | Bill editor recovery action | Deletes draft. |

## Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Draft content | Working receipt design | Requires dirty design and no pending AI proposal | No data entry in the process. |

## States

Draft timer is started by the editor. Manual Save clears the draft. File access failures during autosave are ignored in the workflow.

## Keyboard

No shortcut for the automatic process. Ctrl+5 opens the editor to access recovery.

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) and [Settings](../09_SETTINGS.md).

## Edge cases

- No changes → no new draft.
- Pending AI proposal → periodic draft writes skipped.
- Save clears recovery state.
- Different draft can be applied after reopening.
- Unreadable file may suppress recovery or report an error.

## Open questions

CONFLICT: recovery is described as unsaved receipt changes, but shop and printer settings outside the receipt design are omitted.
