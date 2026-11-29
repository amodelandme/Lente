# Architecture Decision Records

Only decisions that are hard to reverse and worth explaining get an ADR. Smaller choices live in [design.md](../design.md). ADRs are never edited after they're accepted. To change one, write a new ADR that supersedes it.

| ADR | Title | Status |
|---|---|---|
| [0001](0001-cli-over-mcp.md) | Expose Roslyn analysis as a CLI, not an MCP server | Accepted |
| [0002](0002-facts-vs-story-layers.md) | Keep deterministic facts separate from the AI-written story | Accepted |
| [0003](0003-code-first-docs-policy.md) | Code first; read docs only through an index, a policy and a consent gate | Accepted |
| [0004](0004-portable-core-thin-adapters.md) | Portable core with thin per-harness adapters | Accepted |
| [0005](0005-confidence-labels-on-edges.md) | Every structural edge carries a confidence label | Accepted |

**Template:** Status · Date · Decision refs · Context · Decision · Consequences (positive/negative) · Alternatives considered.
