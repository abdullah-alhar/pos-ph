# Set up your shop

| Detail | Description |
|---|---|
| Type | screen |
| Purpose | Create the shop identity and first owner account. |
| Used by | First owner during initialization |
| How to reach it | Open VetPOS when there are no stored accounts. |
| Where the user goes next | See actions below. |
| Frequency and priority | Once per new store, critical. |

## Information shown

| Item | Meaning and source | Type and format | Example | When absent |
|---|---|---|---|---|
| The shop | Prompts for shop identity | Text | The shop | Always present during setup |
| The owner’s account | Prompts for the initial account | Text | Your name, Username, PIN | Always present during setup |
| Sample catalogue option | Requests optional training data | Yes/no | Add 24 sample products | Always present during setup |

## Things the user can do

| Action | Key or pointer | Result | Confirmation and stored effect |
|---|---|---|---|
| Create and start | Choose action or Enter from confirmation PIN | Opens Home as the new owner when fields pass | PIN confirmation required; creates owner, saves shop name and conditionally creates sample data |

## Things the user can enter

| Field | Type and required | Default | Limits and validation | Enter |
|---|---|---|---|---|
| Shop name | Required text | Blank | Enter the shop's name. | Next field |
| Your name | Required text | Blank | Enter your name. Maximum 80 after trimming. | Next field |
| Username | Required text | owner | 2–40 letters, digits, periods, underscores or hyphens. | Next field |
| PIN (4–8 digits) | Required secret | Blank | A PIN is 4 to 8 digits. | Next field |
| Same PIN again | Required secret | Blank | The two PINs are not the same. | Create and start |
| Add 24 sample products | Optional choice | Off | Applied only if catalogue is empty. | Next control |

## States

- Errors include “Enter the shop’s name.” (source uses a straight apostrophe), “Enter your name.”, “A PIN is 4 to 8 digits.” and “The two PINs are not the same.” Offline setup uses local data.

## Keyboard

Enter advances focus and submits from Same PIN again. Tab moves between controls. See [Keyboard and scanner](../06_KEYBOARD_AND_SCANNER.md).

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) for the limits, default values and examples behind this behavior.

## Edge cases

- An existing account prevents first-owner creation.
- Empty shop is rejected.
- Empty owner name is rejected.
- Different PINs are rejected.
- An existing catalogue prevents optional sample insertion.

## Open questions

None identified in the source review.
