---
paths:
  - "src/Lente.Site/**"
---

# Lente.Site rules: the single-file `understanding.html`

- Output is **one self-contained, offline HTML file**. No CDN, no network calls, no server, no build step for the user.
- Stack: HTML5 + Alpine.js (UI state) + Cytoscape.js with the chosen layered layout. Keep custom JS small and framework-free beyond Alpine.
- Data is injected as JSON into a `<script type="application/json">` block, serialized with `System.Text.Json`'s **default (HTML-escaping) encoder**. Never use `UnsafeRelaxedJsonEscaping` here.
- Render AI-written and repo-sourced text with `textContent` or a sanitizer. **Never assign untrusted strings to `innerHTML`.** Add a restrictive CSP `<meta>` tag.
- The AI never edits generated HTML. Design changes go into the template only.
- Must work in the latest Chrome, Firefox and Safari, and inside a VS Code webview (no APIs that a webview blocks).
- Accessibility: keyboard navigation for the sidebar, drawer and flow steps; don't rely on color alone (ambiguous edges are dashed *and* labeled).
- Keep the file size reasonable. Note the size in the PR when assets change.
