# PERFORMANCE_LOW_END.md

Target machine: Intel 5th/6th gen Core i3/i5/i7 **U-series** (2 cores, 4 threads), 4 GB or 8 GB RAM, often a hard drive (HDD), integrated graphics, Windows 10/11.
Write all numbers in `STACK_NOTES.md` (before and after).

## Targets
| Measure | Target |
|---|---|
| Cold start to login screen | under 4 s (HDD), under 2 s (SSD) |
| Login to Home | under 1 s |
| Add item to bill (scan) | under 100 ms |
| Open Billing / Products | under 300 ms |
| Memory idle | under 250 MB |
| Memory while billing | under 400 MB |
| CPU idle | under 3% |
| Product search (10,000 items) | under 100 ms |

## Rules
1. **Start fast.** Show the loading screen first. Load only what login needs. Load the rest after login in the background.
2. **Lazy load** heavy screens (Reports, Bill editor, AI, Labels). Free them when closed.
3. **Animations:** only `opacity` and `transform`, 150 ms max. No blur, no backdrop filters, no big shadows, no animated gradients, no endless animation on working screens.
4. **Lite mode:** turn on automatically when RAM is 4 GB or less, the CPU has 2 cores, or frame time is bad. Lite = no animations, flat styling, no shadows. A switch in Settings lets the owner change it.
5. **Lists:** virtualize or page. Never draw 10,000 rows.
6. **Images:** resize the logo once (for example 256 px) and cache it. No big PNGs. Use SVG icons.
7. **No polling.** Use events. Few and slow timers. Only the clock ticks every second.
8. **Background work** (update check, backup, sync) runs at low priority and pauses during a payment.
9. **Memory:** do not keep old screens alive, release big objects, never load all products into memory.
10. **Disk:** SQLite in WAL mode, short transactions, release builds log warnings and errors only, no writing on every keystroke.
11. **Libraries:** check the cost before adding one. Remove unused ones. Avoid heavy chart libraries.
12. **Single instance:** only one copy of the app may run.
13. **Printing and PDF** build on a background thread.
14. If any part of the UI is web-based (WebView or similar), use one window, turn off dev tools in release, avoid many iframes, and test with hardware acceleration on AND off (some old graphics drivers are slower with it on).

## How to measure
- Task Manager: memory and CPU at idle and during billing.
- A stopwatch log for startup steps written to the log file.
- Test on a real old laptop, or a virtual machine limited to 2 cores and 4 GB RAM.
- Use a test database with 10,000 products and 50,000 bills.

## Done when
All targets are met on the test machine, or the report says exactly which are not and why.
