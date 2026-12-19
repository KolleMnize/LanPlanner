---
name: weiter
description: Pick the next work package for an admin from the current plan (see docs/plan/README.md), ask clarifying and comprehension questions, propose the mode ("Selbst" or "Agent") and create the issue after the admin's answers. Use when an admin types /weiter.
disable-model-invocation: true
---

# /weiter – next package for an admin

Talk to the user in German (informal, du). Explain new concepts briefly before using them. Make no domain decisions: mark assumptions and let the admin confirm them.

## 1. Read the current state

- Read `docs/plan/README.md` to find the current plan, then read the current plan (decisions, assumptions, order of packages) and `AGENTS.md`. Decisions and assumptions in `docs/plan/phase5.md` stay valid unless the current plan overrides them.
- If the current plan file does not exist yet, say so and stop: the plan for that phase has to be written first.
- Run `gh issue list --state open`, `gh pr list --state open` and `gh pr list --state merged --limit 30`.
- A package is done when its PR is merged (match by branch name from the plan or by `Closes #…`). `/review` normally sets the marker in the PR itself. If a merged package is still not marked in the plan, propose marking it `**Erledigt <date> (#<pr>).**` in the current plan. Only edit the plan after the admin agrees, and only that marker.

## 2. Choose the next package

- Take the first package in plan order whose dependencies ("Hängt ab von") are all done and that has no open issue or PR yet.
- If the package needs a migration and another PR with label `migration` is open, skip it and say why.
- Tell the admin which package you picked and why, in two or three sentences.

## 3. Ask the admin 2–4 questions

- Open decisions of the package: things the plan or `AGENTS.md` do not settle.
- Comprehension of the concept behind it (e.g. "Was passiert mit den Events, wenn `SaveChanges` scheitert?").
- Ask, then **stop and wait**. Do not create an issue before the admin has answered.

## 4. Propose the mode

Rule:
- First occurrence of a concept in the repo → "Selbst".
- Repetition of a pattern the admin has already built themselves **and** they answered the comprehension questions confidently → "Agent".

Give your proposal with one sentence of reasoning. The admin decides.

## 5. Create the issue

- Write the issue in German following `.github/ISSUE_TEMPLATE/arbeitspaket.md`. Fill in every section; write "–" where a section does not apply.
- Include the admin's answers as decisions and anything still open as "Annahmen".
- Show the admin the title and labels, then run:
  `gh issue create --title "P5-S<nr>: <title>" --body-file <file> --label <selbst|agent> [--label migration]`

## 6. Next step

- "Selbst": write a card for the admin (as reply, copyable Markdown) with sections "Hintergrund" and "Verständnis-Check". Code only as signatures and short snippets for new APIs (plan rule R2). Do not implement.
- "Agent": offer to start the implementation in plan mode on a fresh branch from `main`.
