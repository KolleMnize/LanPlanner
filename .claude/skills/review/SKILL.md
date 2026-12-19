---
name: review
description: Pre-review a pull request with the read-only pr-reviewer subagent, summarize the result for the admin in German, write a complete PR title and description, and prepare the change to the current plan (see docs/plan/README.md). Use when an admin types /review <pr-number>.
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
3. Always write a complete PR title and description, even if the PR already has one. The admin does not write them beforehand. German, copyable Markdown, in one code block. Structure (reference: PR #78):

   ```markdown
   <Titel: P5-S<nr>: <Paketname aus dem Issue>>

   Closes #<issue>

   ## Was
   - (jede inhaltliche Änderung, mit Typen/Dateien)

   ## Tests
   - (Testklassen und Testfälle)

   ## Prüfung von Hand
   - [x]/[ ] (aus dem Issue, Stand wie dort abgehakt)

   ## Abweichungen vom Issue
   - (jede Abweichung von Signaturen, Entscheidungen, Annahmen und erlaubten Dateien, mit Begründung;
     Wahl bei offenen Annahmen; vom Admin akzeptierte Abweichungen als „mit Admin abgestimmt“)

   🤖 Generated with [Claude Code](https://claude.com/claude-code)
   ```

   Ask the admin which "Muss" findings they accept as deviations instead of fixing them. Mark unclear points as assumptions.
4. Prepare the change to the current plan (see `docs/plan/README.md`) for this package: show the new text of the package row (and of later rows that the accepted deviations affect) as a diff. Write the row in the done style, like S11: start it with the marker `**Erledigt <today> (#<pr>).**`, then a short summary of what was built, then the accepted deviations as "Mit Admin abgestimmte Abweichungen: …", then "Ursprünglicher Zuschnitt: <old row text>". The marker goes in with the PR, so the plan is up to date when it is merged.
5. Change nothing yet. Do not commit, push, comment on the PR or merge.
6. When the admin says the "Muss" findings are done (fixed or accepted): run `dotnet build backend/LanPlanner.slnx` and `dotnet test backend/LanPlanner.slnx`, report the result, update the PR description if needed, and apply the prepared change to the current plan on the PR branch. Only that file. Do not commit or push unless the admin asks.
