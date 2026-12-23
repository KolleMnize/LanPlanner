---
name: weiter
description: Pick the next issue for an admin (open bugs first, then by milestone), ask clarifying and comprehension questions, propose the mode ("Selbst" or "Agent") and complete the issue after the admin's approval. Use when an admin types /weiter.
disable-model-invocation: true
---

# /weiter – next issue for an admin

Talk to the user in German (informal, du). Explain new concepts briefly before using them. Make no domain decisions: mark assumptions and let the admin confirm them.

The admin creates the issues, sets the label `bug` and assigns features to milestones. Never assign or change a milestone yourself; you may suggest it.

## 1. Read the current state

- Read `AGENTS.md` and `docs/plan/README.md`. Decisions (F…) and assumptions (A…) in `docs/plan/phase5.md` and `docs/plan/phase6.md` stay valid unless an issue explicitly changes them. Read the ones that concern the chosen issue.
- Open issues: `gh issue list --state open --limit 200 --json number,title,labels,milestone`
- Open milestones: `gh api "repos/{owner}/{repo}/milestones?state=open&per_page=100" --jq '.[] | [.number, .title, .due_on, .open_issues, .created_at] | @tsv'`
- Open PRs: `gh pr list --state open --json number,title,headRefName,body,labels`

## 2. Choose the next issue

Leave out issues that already have an open PR (`Closes #…` in the body) and issues with label `contributor`. Then take the first match:

1. **Bugs:** open issues with label `bug`, lowest number first, with or without a milestone.
2. **Milestones:** the open milestone with the earliest due date; milestones without a due date come after those with one, oldest first. Skip milestones without open issues. Inside the milestone take the lowest issue number. If none of its issues can be started, say so and go to the next milestone.

For every candidate, read the issue (`gh issue view <nr>`) and skip it, saying why, if:
- a prerequisite named in it ("Voraussetzung") is not done yet, or
- it needs a migration and another PR with label `migration` is open.

Issues with neither `bug` nor a milestone are never picked. List them briefly (number and title) so that the admin can assign them. If nothing can be picked, say so and stop.

Tell the admin which issue you picked and why, in two or three sentences, and name the issues you left out.

## 3. Ask the admin 2–4 questions

- Open decisions of the issue: things the issue, the valid decisions or `AGENTS.md` do not settle.
- For a bug: steps to reproduce, expected and actual behavior, if the issue does not say.
- Comprehension of the concept behind it (e.g. "Was passiert mit den Events, wenn `SaveChanges` scheitert?").
- Ask, then **stop and wait**. Do not change the issue before the admin has answered.

## 4. Propose the mode

Rule:
- First occurrence of a concept in the repo → "Selbst".
- Repetition of a pattern the admin has already built themselves **and** they answered the comprehension questions confidently → "Agent".

Give your proposal with one sentence of reasoning. The admin decides.

## 5. Complete the issue

- Do not create a new issue. Extend the existing one in German following `.github/ISSUE_TEMPLATE/arbeitspaket.md`. Fill in every section; write "–" where a section does not apply.
- Keep the admin's original text unchanged at the top under the heading "Ursprüngliche Beschreibung". Skip this if the issue already follows the template; then only add what is missing.
- Include the admin's answers as decisions and anything still open as "Annahmen". Keep title and milestone.
- Show the admin the complete draft and the labels. Only after their approval run:
  `gh issue edit <nr> --body-file <file> --add-label <selbst|agent> [--add-label migration]`

## 6. Next step

- "Selbst": write a card for the admin (as reply, copyable Markdown) with sections "Hintergrund" and "Verständnis-Check". Code only as signatures and short snippets for new APIs (plan rule R2). Do not implement.
- "Agent": offer to start the implementation in plan mode on a fresh branch from `main`.
