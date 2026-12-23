---
name: paket
description: Turn an existing issue into an agent-ready work package (for a contributor's Claude Code), show the draft to the admin and update the issue only after their approval. Use when an admin types /paket <issue-nr> [contributor].
argument-hint: <issue-nr> [contributor]
disable-model-invocation: true
---

# /paket – package for a contributor

Talk to the user in German (informal, du). Make no domain decisions: mark assumptions and let the admin confirm them.

Arguments: `$ARGUMENTS` – first the issue number (e.g. `126`), optionally `contributor`. Without `contributor` the issue gets label `agent` instead. If the number is missing, run `gh issue list --state open` and ask which issue.

## 1. Check the package

- Read the issue (`gh issue view <nr>`), `AGENTS.md`, `docs/plan/README.md`, `gh issue list --state open`, `gh pr list --state open`. Decisions (F…) and assumptions (A…) in `docs/plan/phase5.md` and `docs/plan/phase6.md` stay valid unless the issue explicitly changes them.
- Check that the issue is open, that its prerequisites ("Voraussetzung") are done and that no PR exists for it yet.
- If the issue has neither label `bug` nor a milestone, tell the admin. Never assign a milestone yourself.
- Only packages whose pattern **already exists in the repo** qualify (e.g. a handler like `CreateGameHandler`, a fake like `InMemoryGameRepository`). If the package introduces a new concept, say so and stop: it belongs to `/weiter` with mode "Selbst".
- Migration packages only if no other PR with label `migration` is open.

## 2. Write the issue

The reader is a contributor's Claude Code agent without prior knowledge of the conversation. Write in German, following `.github/ISSUE_TEMPLATE/arbeitspaket.md`. Keep the original text unchanged at the top under the heading "Ursprüngliche Beschreibung", unless the issue already follows the template. It must contain:

- **Kontext**: what the package is for, links to related issues and to decisions (F…, A…).
- **Vorlage im Repo**: concrete files to copy the pattern from (e.g. "wie `backend/src/LanPlanner.Application/Features/Games/CreateGame/CreateGame.Handler.cs`").
- **Erlaubte Dateien**: exact paths to create or change. Everything else is off limits.
- **Nicht anfassen**: `backend/src/LanPlanner.Domain/**` and migrations, unless the package explicitly needs them.
- **Signaturen**: classes, methods, commands, results.
- **Testfälle**: test names in `Method_Situation_Result` form, including pass-through tests per repository call.
- **Fertig, wenn**: Definition of Done (tests green, CI green, `Closes #<nr>` in the PR).
- **Prüfung von Hand**: step-by-step manual check (commands, Swagger calls, expected results).
- **Annahmen**: everything you decided that is not in the original issue, numbered.

## 3. Draft, approval, update

- Show the admin the complete draft as copyable Markdown. **Do not change the issue yet.**
- Apply their changes. Only after their explicit approval run:
  `gh issue edit <nr> --body-file <file> --add-label contributor` (or `--add-label agent`), plus `--add-label migration` if applicable. Keep title and milestone.
- Reply with the issue URL.
