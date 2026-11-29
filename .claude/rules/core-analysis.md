---
paths:
  - "src/Lente.Core/**"
---

# Lente.Core rules: Roslyn analysis and facts

## Boundaries

- No `Console`, no process exit, no argument parsing. Core returns results; the CLI formats them.
- No LLM, network or telemetry calls.
- File-system and workspace access go through narrow abstractions so fixture tests can run without a real SDK where possible.

## Loading solutions

- Use `MSBuildWorkspace` only inside the facts pipeline. Subscribe to workspace diagnostics and turn load failures into clear, typed errors (e.g. "SDK 10.0.1xx requested by global.json is not installed").
- Respect the target repo's `global.json` when locating MSBuild.
- Honor the trust decision passed in from the CLI. With `--no-analyzers`, don't load analyzers or source generators, and mark the facts `"complete": false`.

## Lenses

- One lens per folder/namespace (`Lenses/Endpoints`, `Lenses/Di`, …). Each lens: `ILens` → produces its own facts section. Lenses don't call each other; shared lookups go through a symbol index built once per run.
- Prefer `SemanticModel` / `ISymbol` APIs over syntax-text matching. Syntax walking is fine for *locating* things; meaning comes from symbols.
- Every edge sets `confidence` (`resolved | ambiguous | unresolved`) and, when not resolved, a `reason` (`runtime-data | multiple-implementations | conditional | reflection | convention-di`). List candidates for `ambiguous`.
- Support both controllers and minimal APIs in the endpoints lens.

## Determinism (non-negotiable)

- Paths: repo-relative, `/` separator, never absolute.
- Ordering: sort every collection with `StringComparer.Ordinal` on a stable key before serializing.
- IDs: derived from fully qualified symbol names (e.g. documentation comment IDs), never from hash codes, GUIDs or iteration order.
- No timestamps, machine names, usernames or environment values in facts.
- Serialization: `System.Text.Json` source-generated context, indented, LF newlines, trailing newline, `schemaVersion` at the root.
- Every lens change needs a golden test (see `.claude/rules/testing.md`).

## Untrusted input

- Text pulled from the analyzed repo (comments, docs, string literals) is stored as data only. Never interpret it.
- Cap excerpt sizes; record token estimates alongside excerpts.
