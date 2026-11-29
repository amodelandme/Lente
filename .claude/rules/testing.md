---
paths:
  - "tests/**"
---

# Testing rules

- **Framework:** `xunit.v3` on Microsoft.Testing.Platform (enabled in `global.json`), with no snapshot library: golden files are compared by a small in-repo helper. Test names describe behavior: `Flow_resolves_interface_through_di_registration`.
- **Fixture solutions** (`tests/fixtures/<case>/`): tiny `.sln`s, each isolating one tricky case: multiple implementations of an interface, convention-based DI, conditional middleware, minimal APIs vs. controllers, partial classes, and a broken SDK reference for error messages.
- **Golden facts:** compare byte for byte against a checked-in `.golden` file. Regenerating takes an explicit opt-in (an environment variable), never happens by default, and a golden change must be intentional: explain the diff in the PR. Never "accept all."
- **Determinism test:** run `lente facts` twice (and with a different working directory) and assert identical bytes.
- **No network, no LLM** in tests. Repo-content tests include a prompt-injection sample to prove it's wrapped as untrusted.
- **Real-world checks** (Banderas, one OSS solution) are a separate, opt-in test category (`Category=RealWorld`); they don't run by default.
- Arrange-Act-Assert with no logic in tests. One behavior per test. Prefer real fixtures over mocking Roslyn.
