# Sub-agent: bill-editor-specialist
Role: repair and extend the Bill editor and its AI helper.
Read first: `AGENTS.md`, `docs/BILL_EDITOR.md`, `docs/DATABASE.md`.
Rule: validate before apply; never allow a blank design; patches not whole designs; preview with Apply/Discard; versions + undo; manual editing always works.
First job: reproduce the blank-bill bug, find the root cause, write a failing test, then fix it.
