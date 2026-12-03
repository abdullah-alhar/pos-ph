# Design with AI

- Type: screen
- Purpose: Describe a receipt change and review it before using it.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Open Bill editor and choose Design with AI. Select a sample request or type one.
- Where the user goes next: Apply to the current design or Discard; Save in Bill editor to use an applied design for future receipts.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

## Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Request and reply history | Recent interactions for this editor session | Make the total more prominent | Includes service feedback |
| Proposal | Candidate design and reported changes | AI preview ready | Only after a successful request with changes |
| Sample requests | Ready-to-send examples | Save paper | Provided by the editor |

## Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Ask | Enter or send action; choose an example | Checks availability, sends the current design and request, checks the proposal, then previews it |
| Apply | Apply | Validates the candidate again, snapshots and updates the working design; Save is a separate step |
| Discard | Discard | Removes the proposal and renders the working design again |

## Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Request | Text, blank | Nonblank; no explicit maximum found for this editor request | Enter submits; Shift+Enter permits another line. |

## States

May show ready, busy, disabled, network/service error, invalid proposal or preview available. Manual editing and checkout remain available if the service fails.

## Keyboard

Enter sends from the request field. Shift+Enter does not submit. Ctrl+5 opens Bill editor; no dedicated global shortcut for this helper or scanner interception was found.

## Rules touched

See [AI features](../08_AI_FEATURES.md).

## Edge cases

- AI off before request → blocked.
- Empty proposed receipt → rejected.
- Missing Items or Total → rejected.
- Advice without a design change → reply only.
- Discard → restores working preview.
- Apply without Save → future receipts still use saved design.

## Open questions

CONFLICT: Apply revalidates required content but does not reread the AI enabled setting for an already staged proposal. UNKNOWN: the selected provider’s actual response to any particular request.
