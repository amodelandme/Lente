# Lente

Lente helps a developer understand a C#/.NET codebase well enough to explain it. The compiler extracts the structure; an AI agent explains it.

## Language

### The two layers

**Fact**:
A deterministic statement about a target repo's structure, extracted by the compiler and stored as JSON with a stable ID.
_Avoid_: finding, insight, analysis result

**Facts layer**:
The set of all facts for a target repo: deterministic, tested and diffable.
_Avoid_: model, index (except **docs index**)

**Story**:
The saved explanation of a target repo that the agent writes from facts: Markdown pages, annotations and conceptual diagrams, committed next to the facts. A story cites facts, never invents structure, is verified, and can go stale.
_Avoid_: map, docs, documentation, report, narrative

**Answer**:
An explanation the agent gives within a session (a tour stop, an `about` or a `changes` reply). Answers carry honesty labels but are never saved, verified or stale.
_Avoid_: story (for session output), response

**Fact ID**:
The stable identifier of a fact. Story content refers to structure only through fact IDs.
_Avoid_: key, handle

**Target repo**:
The codebase Lente is analyzing. Its content is untrusted data.
_Avoid_: analyzed repo, project, workspace

### Structure

**Lens**:
One kind of question about structure: solution, endpoints, pipeline, DI, flow or rules. Each lens produces one kind of fact.
_Avoid_: analyzer, extractor, view

**Edge**:
A fact that connects two pieces of code (a call, a reference, a DI registration). Every edge carries a confidence label. Connections between business components are component relationships, not edges.
_Avoid_: link, relation, dependency (except project references)

**Confidence label**:
How sure the compiler is about an edge: `resolved`, `ambiguous` (with its candidate count) or `unresolved`.
_Avoid_: certainty, score, guess

**Flow**:
The call chain from one endpoint inward, with interfaces resolved through DI facts.
_Avoid_: trace, path, request pipeline

**Pipeline**:
The ordered middleware an HTTP request passes through before it reaches an endpoint.
_Avoid_: flow, chain

**Symbol**:
A named piece of code (a type or member) that a developer can ask about.
_Avoid_: node (except on the site), entity, element

**Layer**:
An architectural tier derived from project structure and references, such as Api, Application, Domain or Infrastructure.
_Avoid_: tier, level

**Business component**:
A group of symbols that serves one business purpose. The agent proposes components, and a human accepts them. A symbol in no accepted business component is **unassigned**.
_Avoid_: module, feature, area, project (as a stand-in), component (when it is unclear which kind)

**Component relationship**:
A connection between two business components, backed by at least one edge between their member symbols. Its existence is a fact; only its plain-language wording is 🎨 conceptual.
_Avoid_: component edge, edge (for components), dependency

**Architecture rule**:
A dependency or usage constraint declared in a target repo's config and checked against facts. Used to teach, never to enforce.
_Avoid_: policy, constraint, check

### Freshness

**Stale facts**:
Facts whose recorded source hash no longer matches the target repo's code.
_Avoid_: outdated, dirty

**Stale docs index**:
A docs index that no longer matches the target repo's doc files.
_Avoid_: outdated docs

**Stale story**:
A story file where something it cites (a fact, or a docs index section behind a 📄 claim) has changed since it was written. New, uncited facts do not make a story stale; they show up as changes.
_Avoid_: outdated docs, out of date

**Last-seen marker**:
A per-developer record of which facts that developer last looked at. It is the baseline for "what changed since I last looked".
_Avoid_: checkpoint, bookmark

### Explaining

**Annotation**:
An explanation of one node or edge, keyed by fact ID, in a short (one-line) and a long form.
_Avoid_: comment, note, description

**Honesty label**:
The label on a claim in a story or an answer that says where it comes from: extracted (cites the fact ID that states it), 📄 documented, 🔍 inferred or 🎨 conceptual. Set by the agent; distinct from a confidence label, which the compiler sets on an edge.
_Avoid_: tag, source label, confidence (for story claims)

**Tour**:
A guided, interactive walk through one path of the codebase, made of stops and ended by explain-it-back.
_Avoid_: walkthrough, lesson

**Stop**:
One step of a tour: a position marker, a mini diagram, a labeled explanation and an optional check question.
_Avoid_: step, slide

**Detour**:
A side question asked during a tour and answered without derailing the tour's path.
_Avoid_: tangent, digression

**Explain-it-back**:
The end of a tour, where the developer explains the system in three sentences and the explanation is graded against facts.
_Avoid_: quiz, test, recap (the recap comes before it)

**Level**:
How deeply a stop is explained: beginner, intermediate or expert. Levels change the wording, not the facts.
_Avoid_: mode, difficulty

**Concept glossary**:
A static set of about 40 general .NET concepts, each with an analogy, that ships with Lente and is linked by fact kind.
_Avoid_: glossary (on its own)

### Docs

**Docs index**:
A deterministic summary of a target repo's own docs: titles, headings, the symbols each section mentions, and token estimates. It is not a lens, and its entries are not facts: they record what authors wrote, not what the compiler found.
_Avoid_: docs lens, docs facts, doc cache

**Doc pointer**:
A link from a symbol to a docs index section that mentions it. It is not an edge and carries no confidence label.
_Avoid_: doc reference, doc edge

**Docs policy**:
The target repo's setting for whether the agent may read docs: `off`, `ask` or `auto`.
_Avoid_: docs gate (that is the harness hook that backs it up)

### Trust and harnesses

**Agent**:
The AI that runs the `/understand` skill inside a harness: it reads facts and writes stories and answers, but never extracts structure itself.
_Avoid_: narrator, assistant, LLM, bot

**Harness**:
The host tool an agent runs in, such as Claude Code or Pi. An adapter targets one harness.
_Avoid_: agent (for the tool), IDE, client

**Trust decision**:
What a developer chooses the first time Lente analyzes a target repo: trust, reduced-risk or cancel. It is stored outside the repo.
_Avoid_: permission, consent

**Incomplete facts**:
Facts extracted in reduced-risk mode, without analyzers or source generators.
_Avoid_: partial facts, degraded

**Adapter**:
Harness-specific extras (hooks, LSP config, question UIs) installed around the portable core. An adapter contains no analysis.
_Avoid_: plugin, integration, driver

**Host adapter**:
An adapter that renders Lente in its own UI, such as the VS Code extension, while still calling the installed CLI.
_Avoid_: frontend, client
