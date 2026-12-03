# Choose the shop logo

- Type: dialog
- Purpose: Choose a picture that identifies the shop on receipts and in the app.
- Used by: Owners. Cashiers have no navigation access.
- How to reach it: Settings → Shop & logo → Choose picture… or Bill editor → Choose picture.
- Where the user goes next: Returns to the initiating screen unless continuation is stated.
- How often used: Occasional (workflow estimate)
- Priority for the user: Occasional

## Information shown

| Item | Meaning | Example / format | Origin and when available |
| --- | --- | --- | --- |
| File choices | Supported picture files available on the computer | PNG, JPEG or BMP | Provided by the operating system |

## Things the user can do

| Action | How / shortcut | Result and confirmation |
| --- | --- | --- |
| Open | Choose an existing picture | Saves the shared logo immediately. |
| Cancel | Cancel | Leaves saved logo unchanged. |

## Things the user can enter

| Field | Type and default | Required and limits | Validation and Enter |
| --- | --- | --- | --- |
| Logo picture | Uploaded image file | Required to replace or add the logo | Open accepts the selected file. |

## States

After saving, either entry point can report “The logo was saved but could not be shown.”

## Keyboard

No dedicated shortcut beyond normal dialog navigation. Tab moves between available actions; Escape or Cancel may dismiss the dialog. Scanner input has no dedicated handling here.

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) and [Settings](../09_SETTINGS.md).

## Edge cases

- No existing logo → choose one.
- Cancel leaves existing logo.
- New logo replaces current shared logo.
- File that cannot be decoded produces an error or could not be shown.
- Change can affect both shop settings and receipt work without an additional Save.

## Open questions

UNKNOWN: keyboard focus order and native dialog text were not verified on Windows.
