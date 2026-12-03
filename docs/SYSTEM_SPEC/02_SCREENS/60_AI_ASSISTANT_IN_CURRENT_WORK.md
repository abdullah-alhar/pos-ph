# AI Assistant (current work)

- Type: dialog
- Purpose: Ask about the work already open without navigating away first.
- Used by: Signed-in owners and cashiers. Owner-only actions require an owner.
- How to reach it: Ctrl+J, global Ask AI, command search “Ask the AI assistant”, Billing → Ask AI, or Products → Add with AI for an owner.
- Where the user goes next: Close or return to the same work, or select a permitted destination; certain destinations close contextual chat.
- How often used: Occasional (workflow estimate)
- Priority for the user: Important

## Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Active work context | Suggestion and shopping context from the current screen | Current bill total and up to 15 items | Depends on active work |
| Conversation and proposals | Same session state as the full AI Assistant | Confirm; Cancel; Confirm all changes | Applies to both entry points |
| Readiness and speech status | Service, thinking or audio feedback | Thinking… | When relevant |

## Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Ask | Enter or send | Submits with current work context |
| Confirm changes or Cancel | Proposal’s named action | Owners confirm individually or all; Cancel rejects the proposal |
| Close | Escape or Ctrl+J; Close action or double-click outside the Assistant | Returns to the open work |
| New chat | Named action | Clears both Assistant presentations for the session |
| Speak or Read answer | Named action | Dictate for review or hear the last answer |

## Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Question | Text, optionally seeded by entry action | Nonblank; 8,000 character limit | Enter sends; Shift+Enter adds a line. |

## States

Empty conversation gives example questions. Missing key, AI switched off or service failure is reported separately from the active work. Closing stops speech; it does not itself clear chat.

## Keyboard

Ctrl+J opens or closes; Escape closes from within the Assistant. The question field receives focus. Enter sends; Shift+Enter permits another line. Several actions, including suggestions, approvals, New chat and links, are absent from normal Tab navigation.

## Rules touched

See [AI features](../08_AI_FEATURES.md).

## Edge cases

- Products seeds “Add these products: ” without sending.
- Billing notes and customer information can accompany a question.
- Closing stops speech.
- Shared conversation survives reopening.
- Lack of internet leaves the current work usable.
- Cashier lacks owner-only destinations and approvals.

## Open questions

UNKNOWN: physical scanner operation when this question field has focus and full keyboard reachability of approvals.
