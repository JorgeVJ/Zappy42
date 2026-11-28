# UIState

History of `/ui-review` sessions for this project. One folder per session, named
`<YYYY-MM-DD_HHmm>-<slug>`, produced by three skills working together:

- `ui-state` captures the screenshots and writes `journey.json`.
- `ui-review` judges design-system conformance into `UI-REPORT.md`.
- `ux-review` runs in parallel, code-blind, and judges comprehension into `UX-REPORT.md`.

- `*.png` inside every session folder are **gitignored** — local captures only.
- `UI-REPORT.md`, `UX-REPORT.md`, `journey.json`, and every `proposals/*/prompt.json` **are
  versioned** — the findings history and the exact prompts behind every mockup survive in git and are
  reviewable in PRs.
- Screenshot filenames (`NN-<screen-slug>.png`) are stable across sessions on purpose — both reports
  diff sessions by matching filename.

See the `ui-state`, `ui-review`, and `ux-review` skills (global, `~/.claude/skills/`) for how a session
is produced and judged.

In this repo the captures come from the local `ui-journey` skill (`.claude/skills/ui-journey/`), which
runs `Tools/zappy-mcp/capture.py` against the Monitor in mock mode — see
[`Context/Automation.md`](../Context/Automation.md).
