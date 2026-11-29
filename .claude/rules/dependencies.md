---
paths:
  - "**/*.csproj"
  - "**/Directory.Packages.props"
  - "**/Directory.Build.props"
  - "**/packages.lock.json"
  - ".config/dotnet-tools.json"
  - "src/Lente.Site/assets/**"
---

# Dependency rules

Every dependency is code we ship, trust, and maintain. Lente is MIT-licensed and runs on developers' machines.

## Before adding a package

1. **Justify it.** Can the BCL or an existing dependency do this in under ~50 lines? If yes, don't add the package. Put the justification in the PR description.
2. **Check the license.** It must be compatible with MIT: MIT, Apache-2.0, BSD or MS-PL are fine. No GPL/AGPL/LGPL, and nothing "non-commercial." Ask before adding anything else.
3. **Check maintenance.** A release within the last ~12 months, an active repo, a reasonable number of downloads. Avoid single-maintainer packages for core functionality.
4. **Check vulnerabilities and footprint:**
   ```bash
   dotnet list package --vulnerable --include-transitive
   dotnet list package --outdated
   ```
   Note how many transitive packages it adds. A large transitive tree needs a strong reason.
5. **Check AOT and trimming.** Prefer packages that don't depend on reflection-heavy serialization.

## How to add it

- Versions live **only** in `Directory.Packages.props` (central package management). `.csproj` files use `<PackageReference Include="X" />` without a version.
- Commit the updated `packages.lock.json` files.
- `Microsoft.Build.*` packages: `ExcludeAssets="runtime"` (the SDK provides them, via MSBuildLocator).
- Test-only packages go only in `tests/` projects.

## Already approved

| Package | Purpose |
|---|---|
| `Microsoft.CodeAnalysis.CSharp.Workspaces`, `Microsoft.CodeAnalysis.Workspaces.MSBuild` | Roslyn semantic analysis |
| `Microsoft.Build.Locator` | Locate the SDK's MSBuild |
| `System.CommandLine` | CLI parsing (3.0.0 stable as of 2026-11-28) |
| `xunit.v3` (tests only) | Unit tests, on Microsoft.Testing.Platform |
| CSharpier (local tool) | Formatting gate |

## Rejected

| Package | Why |
|---|---|
| `Verify` / `Verify.XunitV3` | From v33 a build-time maintenance-fee check fails the build unless an exemption is declared and renewed at least yearly (2026-11-28). Golden tests need only a byte comparison, so a small in-repo helper replaces it |

## Front-end assets (`src/Lente.Site/assets/`)

- Vendored, pinned and inlined at build time. **No CDN references.** Record each asset's version, license and source URL in `assets/THIRD-PARTY-NOTICES.md`.
- Approved: Alpine.js, Cytoscape.js, one layered-layout plugin (dagre or ELK, chosen once), Mermaid (for Markdown preview only, if needed), a Markdown sanitizer.
