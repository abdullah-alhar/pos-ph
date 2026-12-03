---
name: vetpos-low-end-performance
description: Use whenever a change could affect speed or memory in VetPOS (animations, images, lists, queries, startup, background tasks). Keeps the app fast on 5th/6th gen U-series laptops with 4 GB RAM.
---

# Low-end laptop skill
Read `docs/PERFORMANCE_LOW_END.md`. Short version:
- Animate only `opacity` and `transform`, 120–180 ms. No blur, no big shadows, no animated gradients.
- Bigger icons and bigger buttons must NOT add weight: inline SVG only, bundle used icons only, one bundled font subset, no large images.
- Lists over 50 rows are paged or virtualized.
- Heavy screens load only when opened and free memory when closed.
- Background tasks (updates, backups) run at low priority and pause during payment.
- Measure startup, idle RAM and CPU before and after every UI task. Lite mode must switch off animations and shadows.
- A new design is rejected if idle memory grows by more than 10% or startup by more than 0.5 s without a written reason.
