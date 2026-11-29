# ADR-0004: Portable core with thin per-harness adapters

- **Status:** Accepted
- **Date:** 2026-11-28
- **Decision refs:** Q7, Q8, Q13, Q22 in [design.md](../design.md)

## Context

Developers use different agent harnesses: Claude Code, Codex, Cursor, Pi, and others. Their capabilities differ:

| Capability | Claude Code | Codex | Cursor | Pi |
|---|---|---|---|---|
| Shell (can run `lente`) | ✅ | ✅ | ✅ | ✅ |
| Agent Skills (`SKILL.md`) | ✅ | ✅ | ✅ | ✅ |
| MCP | ✅ | ✅ | ✅ | ❌ in core (via extensions) |
| Hooks / permission gates | Hooks | to verify | to verify | Extensions |
| LSP plugin | ✅ | to verify | Built into the IDE | to verify |

A VS Code extension is a different kind of integration: a **host** (UI) rather than an **agent**.

## Decision

- **Portable core**, which works in any harness with a shell:
  - the `lente` CLI;
  - the `/understand` skill in the open `SKILL.md` format (a short router plus per-mode files);
  - the harness-neutral `.lente/config.json`;
  - **CLI-enforced** policies (docs gate, budgets).
- **Thin adapters**, installed with `lente init --agent <name>`, add harness extras only: hooks, LSP config, slash commands, question UIs. Skills fall back gracefully (e.g. plain-text questions where there's no question UI, and a length cap instead of a subagent).
- **v1 adapters:** Claude Code (primary) and **Pi** (the most minimal harness; if Lente works there, it should work almost anywhere).
- **Later:** Codex and Cursor adapters.
- **v2:** a VS Code extension as a **host adapter**: it renders the single-file site in a webview, adds CodeLens and a tree view, and is published to the VS Code Marketplace and Open VSX. It calls the installed `lente` and never bundles or reimplements the analysis.
- Everything lives in **one repo**, with the CLI and adapters versioned together.

## Consequences

**Positive**
- No lock-in to one vendor; the portability claim is proven by the Pi adapter.
- Enforcement doesn't depend on harness features.
- The VS Code extension can reuse the single-file site template.
- The same shape as Clean Architecture: the core doesn't depend on adapters.

**Negative**
- More adapters to maintain over time.
- Features differ by harness (e.g. a hook backstop only where hooks exist).
- Harness capabilities change quickly; the "to verify" cells must be confirmed before each adapter is built.

## Alternatives considered

- **Claude Code plugin only.** Rejected: excludes users of other harnesses.
- **Copy files into each repo's harness folder.** Rejected: the copies drift apart.
- **MCP as the universal layer.** Rejected: Pi doesn't support it in core, and it adds idle context cost (ADR-0001).
