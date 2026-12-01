# TESTING.md — test cases

Write automated tests where the code allows (unit tests for services and queries, simple UI tests for keyboard flows). Do the rest by hand. Each case: steps -> expected result. Report pass/fail in the final report.

## Login and update
1. Start with no internet -> login shows, no update box, no error; PIN works.
2. Start with internet and an update available -> no box on login; after login a small "Update ready" message; billing not interrupted.
3. Type the PIN with keyboard digits, Backspace, Enter -> works without the mouse.
4. Wrong PIN -> shake + message; 5 wrong -> 30 s wait.
5. Update download fails -> nothing shown to the cashier; error is in the log.

## UI and keyboard
6. Every screen works with keyboard only (Tab, Enter, Esc, arrows).
7. Focus ring is visible everywhere.
8. All menu icons visible (AI Assistant icon too), at least 28 px, each with a label.
9. Home has no empty big blocks and no "up to date" filler line.
10. Only one AI entry point exists.
11. Text at 125% scale does not break the layout.
12. Lite mode on -> no animations and still looks fine.

## Billing
13. Scan a barcode -> item added in under 100 ms; second scan makes quantity +1.
14. Change qty, price, discount, remove item -> total correct to 2 decimals.
15. Bill discount larger than total -> rejected with a clear message.
16. Pay cash -> change correct; bill number +1; stock reduces.
17. Kill the app in the middle of a sale -> on restart the draft bill is offered.
18. Right-click empty space -> menu opens in under 100 ms with all actions from `BILLING_CONTEXT_MENU.md`; each shortcut works.
19. Open last bill (Ctrl+L) and Reprint last bill (F10) work; reprint shows COPY.
20. Hold a bill, start a new one, recall the held one -> items intact.
21. Clear bill asks to confirm.

## Offline
22. Disconnect internet -> whole sale flow works, including printing.
23. AI feature offline -> quiet message; billing unaffected.

## Database
24. Delete a product that is on an old bill -> old bill still opens and prints with the saved name and price.
25. Bill with a missing customer/user row -> still appears in Past bills and reports.
26. Search the code: no INNER JOIN left on bill/receipt/report queries (or a comment says why).
27. Run a migration twice -> second run does nothing, no data loss.
28. A daily backup file is created and can be restored.
29. 10,000 products / 50,000 bills -> search under 100 ms, past bills page under 300 ms.

## Bill editor
30. Ask the AI "change logo position to left and place shop name next to that" -> preview shows logo left and shop name on its right in a two-column row; Apply works; Discard works.
31. AI returns an empty design -> rejected, design unchanged, clear warning.
32. AI returns a design with no Items or Total -> rejected, warning.
33. AI switched off in Settings -> message shown, nothing changes.
34. Load an empty design on purpose -> red banner + "Restore default design"; "Add items" and "Add total" work; manual add works.
35. Save an invalid design -> blocked with reason and fix button.
36. Undo/redo 20 steps -> never blank, never resets to Classic by itself.
37. Versions list: restore an older version -> design returns exactly.
38. Close the app with unsaved changes -> restore offer on next start.
39. Each editable feature in `BILL_EDITOR.md` changes the preview and the test print correctly (58 mm and 80 mm).
40. "Save paper (remove empty lines)" never removes Items or Total.

## Performance (old laptop)
41. Measure startup, idle RAM, billing RAM, idle CPU -> compare with targets and with the Task 0 numbers.
42. 2 core / 4 GB virtual machine: 30 minutes of billing, no freeze, memory growth under 20%.

## Final report must include
Before/after numbers, list of passed and failed tests, remaining problems.
