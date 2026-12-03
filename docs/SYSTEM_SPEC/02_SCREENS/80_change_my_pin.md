# Change my PIN

| Detail | Description |
|---|---|
| Type | dialog |
| Purpose | Change the current staff member’s PIN. |
| Used by | Current Owner or Cashier |
| How to reach it | Use signed-in account actions or Search. |
| Where the user goes next | See actions below. |
| Frequency and priority | Rare, important. |

## Information shown

- “Your PIN is 4 to 8 digits. Nobody else can see it.”

## Things the user can do

- “Change PIN” validates and saves the new PIN. A successful submission shows “Your PIN is changed.”

## Things the user can enter

- Current PIN, New PIN and New PIN again. All needed.

## States

- Different new PINs: “The new PINs are not the same.” Wrong current PIN: “Your current PIN is not right.” Invalid new PIN: “A PIN is 4 to 8 digits.”

## Keyboard

Tab moves through PINs; Enter submits under usual form behavior; Esc cancels. See [Keyboard and scanner](../06_KEYBOARD_AND_SCANNER.md).

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) for the limits, default values and examples behind this behavior.

## Edge cases

- Cancel retains old PIN.
- Blank current PIN fails verification.
- Blank matching new PINs fail validation.
- Valid new PIN can equal prior PIN.
- A change records account activity.

## Open questions

None identified in the source review.
