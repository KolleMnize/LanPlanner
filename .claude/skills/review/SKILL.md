---
name: review
description: Pre-review a pull request with the read-only pr-reviewer subagent and summarize the result for the admin in German. Use when an admin types /review <pr-number>.
argument-hint: <pr-number>
disable-model-invocation: true
---

# /review – pre-review a PR

Talk to the user in German (informal, du).

Argument: `$ARGUMENTS` – the PR number. If it is missing, run `gh pr list --state open` and ask which PR.

## Steps

1. Start the subagent `pr-reviewer` with the PR number. Do not review the PR yourself; the point is a fresh context.
2. Summarize its result for the admin in German, in exactly three sections. Every finding with file and line (`path:line`):

   ```markdown
   ## Muss vor dem Merge
   - …

   ## Empfohlen
   - …

   ## Übernommen
   - (was gut umgesetzt ist und den Vorgaben entspricht, kurz)
   ```

   Write "– nichts –" in an empty section. Add the CI status in one line at the top.
3. Change nothing. Do not commit, push, comment on the PR or merge.
