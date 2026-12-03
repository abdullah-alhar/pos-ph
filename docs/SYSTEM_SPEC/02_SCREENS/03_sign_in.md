# Sign in

| Detail | Description |
|---|---|
| Type | screen |
| Purpose | Identify the user and open the till with that user’s permissions. |
| Used by | Active Owner and Cashier accounts |
| How to reach it | Start with stored accounts, log out, or choose “Sign in as someone else” from the locked screen. |
| Where the user goes next | See actions below. |
| Frequency and priority | Start of a shift and staff changes, critical. |

## Information shown

| Item | Meaning and source | Type and format | Example | When absent |
|---|---|---|---|---|
| Shop name | Identity from saved shop settings | Text | Happy Paws Vet Shop | May be blank in incomplete setup |
| Account names and roles | Active users only, ordered by role then name; initial choice can be latest prior login | List of full name and role | Nimal · Cashier | Typed mode or more than eight active users |
| PIN prompt | Signed-in identity choice and current mode | Text | Enter the PIN for Nimal | Changes to Enter your PIN when the username is typed |
| Failure notice | Local sign-in validation or waiting period | Text | Too many wrong PINs. Wait 30 seconds. | Until failure |

## Things the user can do

| Action | Key or pointer | Result | Confirmation and stored effect |
|---|---|---|---|
| Choose user | Pointer, or horizontal arrows when PIN has focus | Changes the staff identity and clears typed PIN | No change to account |
| Use typed username | Choose the available mode | Shows username input | No change to account |
| Sign in | Enter from PIN or choose Sign in | Opens Home when valid | Records sign-in time and activity |

## Things the user can enter

| Field | Type and required | Default | Limits and validation | Enter |
|---|---|---|---|---|
| Username | Required text unless supplied by selection | Selected or blank | Choose your name. / Type your username. | Focus PIN |
| PIN | Required secret | Blank | Type your PIN. Wrong username or PIN reports remaining attempts. | Sign in |

## States

- Invalid attempts show remaining tries. Five failed attempts lock that username for 30 seconds. Disabled account can produce “This account is switched off. Ask the owner.” Offline sign-in uses local accounts.

## Keyboard

Digits and Backspace edit PIN; Enter submits; Esc clears a nonempty PIN; horizontal arrows switch account while PIN has focus. See [Keyboard and scanner](../06_KEYBOARD_AND_SCANNER.md).

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) for the limits, default values and examples behind this behavior.

## Edge cases

- No selected account prompts for one.
- Empty PIN prompts for a PIN.
- More than eight active accounts uses typed usernames.
- Failed attempts are remembered within the running app.
- Successful login records the sign-in time.

## Open questions

None identified in the source review.
