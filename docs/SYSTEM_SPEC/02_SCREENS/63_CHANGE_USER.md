# Change {full name}

- Type: dialog
- Purpose: Change an existing account, its permissions or its sign-in access.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Settings → Users → Change on the selected account.
- Where the user goes next: Returns to the initiating screen unless continuation is stated.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

## Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Instruction | Entry requirements | People sign in with their username and PIN. | Always |
| Role help | Summary of available permissions | Owner: everything. Cashier: billing, stock in, products, reports (no profit, no settings). | When Role is explained |

## Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Save | Confirm | Validates and saves, then shows “User saved.” |
| Cancel | Cancel | Makes no change. |

## Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Full name | Text; entered or prefilled | Required; at most 80 trimmed characters | Enter the person’s name. |
| Username | Text; entered or prefilled | 2–40; letters, numbers, period, underscore or hyphen; unique | Validated on submission. |
| Role | Owner or Cashier; new defaults to Cashier | Required | Selected role controls permissions. |
| PIN | Masked numeric field; initially empty | Four to eight digits; required on create, optional on edit | A PIN is 4 to 8 digits. |
| Can sign in | On/off; new defaults to on | Required state | Prevents sign-in when off. |

## States

Validation stays in the dialog, including duplicate usernames and attempts to disable the last active owner.

## Keyboard

Full name receives focus. Tab traverses inputs, ordinary activation submits, and Escape or Cancel dismisses. No scanner-specific handling was found.

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) and [Settings](../09_SETTINGS.md).

## Edge cases

- Duplicate username is rejected.
- Invalid name or PIN is rejected.
- Cancel does not save.
- Last active owner cannot be removed from the active owner role.
- A blank replacement PIN on edit preserves the current PIN.

## Open questions

UNKNOWN: keyboard focus order and native dialog text were not verified on Windows.
