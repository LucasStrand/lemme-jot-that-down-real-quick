---
type: note
aliases:
  - Vault workflow
  - How the vault works
  - Hur valvet fungerar
tags: [evergreen, meta]
created: 2026-12-18
updated: 2026-12-18
status: active
---

# How this vault works

Maps: [[Home]]

This vault is a Wikipedia-style second brain: capture raw, distill atomic, map clusters, remind when needed. Start from [[Home]]; find everything in [[Index]].

## Capture → notes → maps → reminders

1. **Capture** — Drop a verbatim dump into `Inbox/` as `YYYY-MM-DD-HHMM.md`. Do not tidy the voice; that comes later.
2. **Notes** — Distill into flat atomic notes under `Notes/`, one idea per file, titled like a Wikipedia article. Weave 2–5 natural `[[wikilinks]]` into the prose.
3. **Maps** — When ~5+ notes cluster around a topic, create a curated Map of Content in `Maps/` (grouped sections, not a flat dump).
4. **Reminders** — Optional frontmatter (`remind`, `remind_note`, `remind_status`) plus a `#reminder` tag surface nudges on [[Home]] and in Graph View.

Stale or finished work goes to `Archive/` — never delete, so links stay honest. Every ingest updates [[Index]] and appends to [[Log]]. The full schema lives in `AGENTS.md`.

## See also

- [[Home]]
- [[Index]]
- [[Log]]
