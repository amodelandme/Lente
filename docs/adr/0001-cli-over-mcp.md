# ADR-0001: Expose Roslyn analysis as a CLI, not an MCP server

- **Status:** Accepted
- **Date:** 2026-11-28
- **Decision refs:** Q2, Q8, Q21 in [design.md](../design.md)

## Context

Lente needs an AI agent to ask the C# compiler (Roslyn) questions about a whole solution: endpoints, DI registrations, call flows, and rule checks. There are three ways to make that capability available to an agent:

1. **Our own CLI** (`lente`, a dotnet tool) that prints compact JSON or text and is called through the shell.
2. **Our own MCP server** wrapping Roslyn.
3. **An existing community Roslyn MCP server or language-server plugin.**

Forces at play:

- **Context cost.** An MCP server's tool schemas stay in the agent's context for the whole session, whether used or not. A CLI costs nothing until it's called, and its output size is under our control (`--budget`).
- **Portability.** Every agent harness has a shell. Not every harness supports MCP: Pi deliberately ships without MCP in its core and recommends CLI tools instead.
- **Testability.** A CLI can be tested like any program (golden output, exit codes), with no AI in the loop.
- **Single lookups vs. whole-solution questions.** Language servers (LSP) are excellent at one-symbol questions ("go to definition," "find references"). They don't answer whole-solution questions such as "list every endpoint and its route through the layers."

## Decision

- Build **`lente` as a dotnet global tool CLI**. It's the only interface to Lente's analysis.
- Use an **off-the-shelf C# language-server plugin** for single interactive lookups. Lente doesn't reimplement those.
- Keep the CLI's output contract (facts JSON and `lente context` fields) stable, so an MCP wrapper *could* be added later as a thin adapter without changing the core.

## Consequences

**Positive**
- Zero idle context cost; output is budgeted per call.
- Works in every harness with a shell: Claude Code, Codex, Cursor, Pi.
- Normal unit and golden testing; easy to demo outside any AI tool.
- A strong portfolio artifact: a NuGet-published tool built on `Microsoft.CodeAnalysis`.

**Negative**
- Agents must be *told* (by the skill) to call the CLI; there's no automatic tool discovery as with MCP.
- Each call is a process start. Mitigated by design decision Q21: only `lente facts` loads Roslyn, and everything else reads JSON in milliseconds.

## Alternatives considered

- **Our own MCP server.** Rejected for v1 because of idle context cost and because it would exclude Pi. It remains possible later as an adapter.
- **A community Roslyn MCP server.** Rejected: no control over output size or determinism, and it gives up the portfolio value.
- **LSP only.** Rejected: it can't answer whole-solution questions.
