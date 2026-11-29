---
paths:
  - "src/Lente.Cli/**"
---

# Lente.Cli rules

## Output contract

- **stdout** = the command's result only (JSON with `--json`, otherwise compact text). **stderr** = logs, progress, prompts.
- The output of `lente context` has **fixed fields** in a fixed order (design §5.5). Changing fields is a breaking change: update the skill files and goldens in the same PR.
- Respect `--budget`. Shorten lists with "+N more"; never cut off a field midway. Report the estimated tokens used.
- Wrap any repo-sourced text in `<<untrusted repo content>> … <</untrusted repo content>>` markers.

## Behavior

- Only `facts` loads Roslyn. Every other verb reads `.lente/facts/` and runs the staleness check first (source hash vs. the stored hash), warning on stderr if stale.
- `lente docs read` is the **only** path for docs content. It enforces the `off | ask | auto` policy and budget from `.lente/config.json`.
- Trust: on an untrusted repo, `facts` prompts Trust / Reduced-risk / Cancel. Store trust in `~/.lente/trusted.json`, never inside the repo. `--trust` skips the prompt for scripted use.
- Ambiguous symbol lookup returns a candidate list and a non-zero exit code. Never guess.

## Exit codes

`0` success · `1` usage error · `2` not found / ambiguous · `3` stale facts (`--check`) · `4` environment error (SDK/MSBuild) · `5` verification failed (`verify`).

## Style

- One command class per verb. Handlers stay thin: parse arguments → call Core → format output.
- Error messages say what happened, why, and the next command to run.
