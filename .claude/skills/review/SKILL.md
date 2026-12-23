---
name: review
description: Pre-review a pull request with the read-only pr-reviewer subagent, summarize the result for the admin in German, and write a complete PR title and description. Use when an admin types /review <pr-number>.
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
   <Titel des Issues, unverändert>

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
4. Change nothing yet. Do not commit, push, comment on the PR or merge.
5. When the admin says the "Muss" findings are done (fixed or accepted): run `dotnet build backend/LanPlanner.slnx` and `dotnet test backend/LanPlanner.slnx`, report the result and update the PR description if needed. Accepted deviations are recorded only there; the phase plans get no new entries. Do not commit or push unless the admin asks.
