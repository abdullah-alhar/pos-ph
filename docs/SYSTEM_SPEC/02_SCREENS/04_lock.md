# Lock screen

| Detail | Description |
|---|---|
| Type | screen |
| Purpose | Suspend access while preserving the current till session. |
| Used by | Current signed-in Owner or Cashier |
| How to reach it | Use Lock screen or wait for the configured inactivity period. |
| Where the user goes next | See actions below. |
| Frequency and priority | Breaks and shift changes, critical. |

## Information shown

| Item | Meaning and source | Type and format | Example | When absent |
|---|---|---|---|---|
| Account | Current session identity | Text | Nimal | No session means lock is not shown |
| PIN notice | Unlock hint or validation | Text | Wrong PIN. 4 tries left. | No failure notice before attempt |

## Things the user can do

| Action | Key or pointer | Result | Confirmation and stored effect |
|---|---|---|---|
| Unlock | Type PIN and press Enter | Resumes the current account and cart | Successful verification required |
| Switch user | Sign in as someone else | Attempts to save draft and returns to Sign in | Former account’s draft stays separate |

## Things the user can enter

| Field | Type and required | Default | Limits and validation | Enter |
|---|---|---|---|---|
| PIN | Required current user secret | Blank | Active account verification; 5 failures trigger 30-second wait. | Unlock |

## States

- Wrong PIN reports tries remaining. Five failures cause a 30-second wait. Switching accounts stays available. No network is needed.

## Keyboard

Enter submits PIN. Esc clears a nonempty PIN. Ctrl+L from signed-in screens except Billing. Ctrl+Shift+L in Billing. See [Keyboard and scanner](../06_KEYBOARD_AND_SCANNER.md).

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) for the limits, default values and examples behind this behavior.

## Edge cases

- Zero configured inactivity minutes disables auto-lock.
- Repeated requests while locked do nothing.
- Unlock does not replace the cart.
- Disabled account cannot unlock.
- Switching users does not transfer the former user’s draft.

## Open questions

None identified in the source review.
