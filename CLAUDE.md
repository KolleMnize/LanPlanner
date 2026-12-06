@AGENTS.md

# Claude Code specifics

- Skills: `/weiter` (next package for an admin), `/paket S<nr> [contributor]` (write a package issue for a contributor), `/review <pr>` (pre-review a PR with the `pr-reviewer` subagent).
- Use plan mode before every implementation. Do not edit files until the user has approved the plan.
- Remind the user to `/clear` between packages: knowledge lives in the repo files, not in the conversation.
