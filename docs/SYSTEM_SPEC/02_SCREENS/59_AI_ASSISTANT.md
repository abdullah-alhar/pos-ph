# AI Assistant

- Type: screen
- Purpose: Ask questions about the shop and request eligible changes to review.
- Used by: Signed-in owners and cashiers. Owner-only actions require an owner.
- How to reach it: Choose AI Assistant in signed-in navigation, select it from Home, or press Ctrl+7.
- Where the user goes next: Follow a permitted destination from a reply, or navigate to another work screen.
- How often used: Occasional (workflow estimate)
- Priority for the user: Important

## Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Conversation | User questions and replies, plus any errors | How much did we sell today? | Shared with contextual Assistant in the session |
| Suggested questions | Starting points selected by role and current work | What is running low? | When conversation is empty |
| Read sources and destinations | Data lookup names and links to relevant work screens | Looked at: get sales summary | Only when result includes them |
| Proposed changes | Exact proposed operations and their confirmation state | Create product category | Owner only, when a valid proposal is returned |
| Service and speech status | Readiness, thinking, listening, speaking or failure | AI is not ready; Thinking… | When applicable |

## Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Ask or choose a suggestion | Enter or Ask | Sends the question, recent conversation, and available context |
| Confirm or Cancel | Named action on a proposal | An owner confirmation requests a save; cancelling leaves data unchanged |
| Confirm all changes | Named action with multiple pending proposals | Attempts pending operations individually, one at a time |
| New chat or Stop | Named action | Clears session conversation and draft question, or cancels current request |
| Speak or Read answer | Named action | Dictates a question for editing or reads the last answer aloud; can stop either operation |
| Open a destination | Choose a linked action | Opens the allowed screen, subject to role |

## Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Question | Text, blank at first | A sent question must be nonblank and at most 8,000 characters | Enter sends; Shift+Enter adds a line. Dictation inserts text for review. |

## States

Empty conversation offers “Start a conversation”. While awaiting response shows “Thinking…” and Stop. If unavailable, shows the reason. Owner can go to AI settings from an eligible error; cashier can ask the owner.

## Keyboard

Ctrl+7 opens it; question field receives focus. Enter submits and Shift+Enter permits another line. Tab can reach focusable actions, but per-proposal Confirm/Cancel and Confirm all changes are not in normal tab order. Keyboard-only reachability through other methods is UNKNOWN.

## Rules touched

See [AI features](../08_AI_FEATURES.md).

## Edge cases

- Empty question ignored.
- Offline hosted provider fails without interfering with sales.
- Cashier cannot save a proposed shop change.
- Stop returns the question to the input if still empty.
- A failed proposal reports its own error.
- New chat clears the shared conversation.

## Open questions

CONFLICT: one Assistant entry is requested by the testing checklist, but the full and contextual entry points both exist. UNKNOWN: live provider answers and speech operation.
