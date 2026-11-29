# ADR-0005: Every structural edge carries a confidence label

- **Status:** Accepted
- **Date:** 2026-11-28
- **Decision refs:** Q9, Q17, Q18 in [design.md](../design.md)

## Context

Static analysis can't always resolve what happens at runtime:

- **Multiple implementations.** In Banderas, `FeatureEvaluator` calls `IRolloutStrategy`, which has several implementations. Which one runs depends on the flag's strategy type **stored in Postgres**, so it's a runtime decision driven by data that isn't knowable at compile time.
- **Convention-based DI** (e.g. assembly scanning) and reflection.
- **Conditional middleware** (`if (env.IsDevelopment()) app.Use…`).

If the facts showed these as definite edges, the story would state guesses as facts. If they were dropped, the flow would have gaps.

## Decision

Every edge in the facts (dependency, DI mapping, call, middleware step) has a `confidence` field:

| Value | Meaning | Example |
|---|---|---|
| `resolved` | Exactly one target, determined statically | `IBanderasService` → `BanderasService` |
| `ambiguous` | Several candidates; they're listed | `IRolloutStrategy.Evaluate` → Percentage, Targeting, None |
| `unresolved` | The target can't be determined statically | Reflection-based invocation |

Edges may also carry a `reason` (`runtime-data`, `multiple-implementations`, `conditional`, `reflection`, `convention-di`).

The story and the UI must reflect confidence: "one of three strategies, chosen at runtime by stored data," never "calls PercentageStrategy." The site renders ambiguous or unresolved edges differently (e.g. dashed), and `lente context` shows confidence next to every relationship.

## Consequences

**Positive**
- Honest output; the AI can't present a guess as a fact.
- Ambiguous edges are good teaching moments (they feed the "where are the tricky parts?" tour).
- Gives the agent a clear signal for when to dig further (e.g. read configuration or seed data).

**Negative**
- More complex facts schema and analysis code.
- Some flows will look less complete than a guessing tool would make them look.

## Alternatives considered

- **Show the best guess as resolved.** Rejected: hides uncertainty.
- **Drop edges that aren't resolved.** Rejected: leaves gaps exactly where understanding matters most.
