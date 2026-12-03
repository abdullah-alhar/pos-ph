# VetPOS startup

| Detail | Description |
|---|---|
| Type | screen |
| Purpose | Report startup progress until first setup or sign-in is ready. |
| Used by | Anyone opening VetPOS |
| How to reach it | Open the application. |
| Where the user goes next | See actions below. |
| Frequency and priority | Each launch, critical. |

## Information shown

| Item | Meaning and source | Type and format | Example | When absent |
|---|---|---|---|---|
| Starting services… | App services are starting | Status text | Starting services… | Once startup advances |
| Opening database… | Opens and verifies saved shop records | Status text | Opening database… | After opening finishes |
| Preparing sign-in… | Chooses existing sign-in or first setup | Status text | Preparing sign-in… | Once the destination opens |
| Opening the till for {full name}… | Signed-in person is entering the till | Status text | Opening the till for Nimal… | Except during sign-in transition |

## Things the user can do

| Action | Key or pointer | Result | Confirmation and stored effect |
|---|---|---|---|
| Wait for startup | None | Set up your shop or Sign in opens | No confirmation |
| Open a second copy | Windows launch | Existing active copy can receive focus | No confirmation and no new work session |

## Things the user can enter

- None.

## States

- New data opens first setup. Existing accounts lead to Sign in. Offline startup is supported.

## Keyboard

No entry during normal load. See [Keyboard and scanner](../06_KEYBOARD_AND_SCANNER.md).

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) for the limits, default values and examples behind this behavior.

## Edge cases

- Second launch activates the running copy.
- Missing data folder is created when accessible.
- Setup is opened when there are no accounts.
- Low disk space warns after start.
- Startup failures can end the session.

## Open questions

None identified in the source review.
