# Save design as template

- Type: dialog
- Purpose: Save a reusable copy of a valid receipt design.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Bill editor → Save as template.
- Where the user goes next: Returns to the initiating screen unless continuation is stated.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

## Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| Instruction | Reason for naming | Give this template a short name so you can reuse it later. | Always |

## Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Save template | Confirm | Saves a reusable named template; can replace a matching name. |
| Cancel | Cancel | Leaves templates alone. |

## Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Template name | Text, blank | Required and trimmed, with no documented length limit | Use Save template. |

## States

An invalid working design fails before opening the dialog. Save failure produces “Could not save template: {reason}”.

## Keyboard

No dedicated shortcut beyond normal dialog navigation. Tab moves between available actions; Escape or Cancel may dismiss the dialog. Scanner input has no dedicated handling here.

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) and [Settings](../09_SETTINGS.md).

## Edge cases

- Invalid receipt blocks opening.
- Blank name shows “Enter a template name.”
- Existing matching name can be replaced.
- Saved template can be reused offline.
- Cancelling preserves the working receipt.

## Open questions

UNKNOWN: keyboard focus order and native dialog text were not verified on Windows.
