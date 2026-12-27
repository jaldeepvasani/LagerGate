# Engineering Rules

## Environment & Stack
- Target .NET 11 (`net11.0`) natively on Apple Silicon (8GB RAM). No Docker required for local dev.
- Persist data with SQLite via EF Core. No extra background services or Node.js build steps.

## Code Style & Anti-Boilerplate Rules
- Keep abstractions minimal: avoid single-use interfaces or repository wrappers around DbContext.
- Prefer plain, direct names and explicit domain error codes (e.g. `ERR-INV-002`, `ERR-BIN-002`).
- Comments explain WHY (warehouse rules, SQLite limits, concurrency trade-offs), never WHAT the next line does.
- No emojis, no marketing words ("seamless", "robust", "cutting-edge", "comprehensive", "leverage") in code, comments, logs, docs, or UI.
- Keep the UI utilitarian like a warehouse terminal: neutral grays, 1px borders, monospace codes, high-contrast status tags.
- Leave out code you do not actually use or cannot explain line by line.
- Modify only files required for the current task. Never rewrite unrelated files.
- Document known limitations and trade-offs honestly instead of pretending the app is production-complete.
- Write concise xUnit tests for real business rules and failure cases, not trivial getters.
