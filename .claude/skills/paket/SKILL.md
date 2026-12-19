---
name: paket
description: Write an agent-ready work package issue (for a contributor's Claude Code) for a given plan package, show the draft to the admin and create it only after their approval. Use when an admin types /paket S<nr> [contributor].
argument-hint: S<nr> [contributor]
disable-model-invocation: true
---

# /paket – package for a contributor

Talk to the user in German (informal, du). Make no domain decisions: mark assumptions and let the admin confirm them.

Arguments: `$ARGUMENTS` – first the package number (e.g. `S13`), optionally `contributor`. Without `contributor` the issue gets label `agent` instead.

## 1. Check the package

- Read `docs/plan/README.md` and the current plan it names (decisions and assumptions in `docs/plan/phase5.md` stay valid unless the current plan overrides them), `AGENTS.md`, `gh issue list --state open`, `gh pr list --state open`.
- Check that the dependencies are done and that no issue or PR exists for the package yet.
- Only packages whose pattern **already exists in the repo** qualify (e.g. a handler like `CreateGameHandler`, a fake like `InMemoryGameRepository`). If the package introduces a new concept, say so and stop: it belongs to `/weiter` with mode "Selbst".
- Migration packages only if no other PR with label `migration` is open.

## 2. Write the issue

The reader is a contributor's Claude Code agent without prior knowledge of the conversation. Write in German, following `.github/ISSUE_TEMPLATE/arbeitspaket.md`. It must contain:

- **Kontext**: what the package is for, links to the plan rows and decisions (F…, A…).
- **Vorlage im Repo**: concrete files to copy the pattern from (e.g. "wie `backend/src/LanPlanner.Application/Features/Games/CreateGame/CreateGame.Handler.cs`").
- **Erlaubte Dateien**: exact paths to create or change. Everything else is off limits.
- **Nicht anfassen**: `backend/src/LanPlanner.Domain/**` and migrations, unless the package explicitly needs them.
- **Signaturen**: classes, methods, commands, results.
- **Testfälle**: test names in `Method_Situation_Result` form, including pass-through tests per repository call.
- **Fertig, wenn**: Definition of Done (tests green, CI green, `Closes #<nr>` in the PR).
- **Prüfung von Hand**: step-by-step manual check (commands, Swagger calls, expected results).
- **Annahmen**: everything you decided that is not in the plan, numbered.

## 3. Draft, approval, creation

- Show the admin the complete draft as copyable Markdown. **Do not create the issue yet.**
- Apply their changes. Only after their explicit approval run:
  `gh issue create --title "P5-S<nr>: <title>" --body-file <file> --label contributor` (or `--label agent`), plus `--label migration` if applicable.
- Reply with the issue URL.
