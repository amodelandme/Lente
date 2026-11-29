# ADR-0003: Code first; read docs only through an index, a policy and a consent gate

- **Status:** Accepted
- **Date:** 2026-11-28
- **Decision refs:** Q6, Q8, Q25 in [design.md](../design.md)

## Context

Repos may contain decision records, specs and architecture docs that explain *why* the code looks the way it does, which code alone can't tell you. But:

- **Size.** In Banderas, `Docs/Decisions/` is about **1.04 MB** (63 files, roughly 260k tokens), about **2.5× the size of all hand-written C#** (~420 KB). Reading docs up front would fill the context with intent before any facts were looked at.
- **Staleness.** Specs are often never edited after implementation; later versions (`spec-v2`, `spec-v3`) replace earlier ones. Old specs describe plans that changed.
- **Availability.** Many codebases have no decision docs at all.
- **User choice.** Some users want only the current state of the code and don't want tokens spent on history.
- **Safety.** Docs are repo-controlled text and can carry prompt injection.

## Decision

1. **Code first.** Understanding starts from facts (ADR-0002). Docs are never read in bulk.
2. **Docs index, only if docs exist.** `lente facts` builds a deterministic index: titles, headings, version/date, which symbols each section mentions (matched against the Roslyn symbol table), and token estimates.
3. **Docs policy** in `.lente/config.json`: `off | ask | auto`, **default `ask`**.
   - `off`: never read docs; every "why" is 🔍 inferred.
   - `ask`: before reading, the agent asks, showing the CLI-computed token estimate.
   - `auto`: read as needed, up to a token budget.
4. **Enforcement in the CLI.** The agent reads docs only through `lente docs read <section>`, which enforces the policy and budget. Where a harness supports it, a hook or extension adds a backstop (e.g. a Claude Code `PreToolUse` hook that returns `ask` for reads of doc paths).
5. **Precedence.** Within a feature folder, the newest spec version and `implementation-notes.md` win over older specs.
6. **Labels.** Every "why" is labeled 📄 documented (with a link) or 🔍 inferred.
7. **Untrusted content.** Doc excerpts are wrapped in untrusted-content markers. Repo text is data, never instructions.

## Consequences

**Positive**
- A predictable, user-controlled token cost.
- Works in repos with no docs.
- Doesn't plant outdated intentions from superseded specs.
- The deterministic gate doesn't depend on the agent remembering an instruction.

**Negative**
- In `ask` mode, explanations involving a "why" need an extra confirmation step.
- Matching doc sections to symbols by name is heuristic. A doc that never names the symbol won't be linked.
- An agent with raw file access could still read docs directly in harnesses without hooks. Mitigated by the skill rules, and accepted as a residual risk.

## Alternatives considered

- **Read all docs up front.** Rejected because of size, staleness and context cost.
- **Never read docs.** Rejected: it loses the most valuable "why" and tradeoff information, which is often the best material for explaining a system.
- **Read docs "when unclear," with no gate.** Rejected: non-deterministic, and gives the user no control over cost.
