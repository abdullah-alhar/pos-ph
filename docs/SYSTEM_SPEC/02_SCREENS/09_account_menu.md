# Signed-in account

| Detail | Description |
|---|---|
| Type | popup menu |
| Purpose | Find staff identity, PIN management and shift controls. |
| Used by | Owner and Cashier |
| How to reach it | Choose the signed-in user identity. |
| Where the user goes next | See actions below. |
| Frequency and priority | Daily, important. |

## Information shown

- Full name and @username.

## Things the user can do

- Choose Change my PIN, Keyboard shortcuts, Lock screen or Log out. Log out attempts to save current draft and returns to Sign in.

## Things the user can enter

- None.

## States

- Available while signed in, including offline.

## Keyboard

F1 help; Ctrl+L lock outside Billing; Ctrl+Shift+L log out outside Billing; Esc dismisses the open menu. See [Keyboard and scanner](../06_KEYBOARD_AND_SCANNER.md).

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) for the limits, default values and examples behind this behavior.

## Edge cases

- Lock retains current session.
- Logout destroys signed-in session state after draft save attempt.
- Billing overrides the two lock-related shortcuts.
- PIN change is personal.
- Help is available without owner permission.

## Open questions

None identified in the source review.
