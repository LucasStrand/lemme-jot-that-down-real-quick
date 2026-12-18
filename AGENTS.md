# AGENTS — vault maintenance schema

Follow this exactly on every ingest, organize, or lint pass. Consistency beats cleverness.

## Folder roles

| Folder | Role |
|--------|------|
| `Inbox/` | Raw verbatim dumps only. Filename: `YYYY-MM-DD-HHMM.md`. Do not rewrite voice here. |
| `Notes/` | Flat atomic notes — one idea per file, Wikipedia-style titles (`How this vault works.md`). No nested topic folders. |
| `Maps/` | Maps of Content (MOCs). Create when a topic has ~5+ related notes. |
| `Archive/` | Stale or completed notes. Move here; never delete (links must keep resolving). |
| `Attachments/` | Images, PDFs, and other binary files. |
| `Templates/` | Note / MOC / Inbox templates matching the frontmatter schema below. |

Root evergreen files: `Home.md`, `Index.md`, `Log.md`. Do not bury them.

## YAML frontmatter schema

Every note (except bare `.gitkeep`) gets frontmatter:

```yaml
---
type: note          # note | idea | person | project | reference | moc | inbox
aliases: []         # Swedish/English variants & shorthand
tags: []
created: YYYY-MM-DD
updated: YYYY-MM-DD
status: active      # active | someday | done | archived
source: "[[Inbox/...]]"  # wikilink to Inbox capture when distilled; omit if born in Notes
# Optional reminders:
# remind: YYYY-MM-DD
# remind_note: short why
# remind_status: open | snoozed | done
---
```

- `type: inbox` for Inbox dumps; promote to a real type when distilled into `Notes/` or `Maps/`.
- Keep `aliases` bilingual/shorthand-friendly so search and wikilinks stay forgiving.
- When `remind` is set, also tag `#reminder` so Graph View color groups light up.

## Linking & MOC rules

1. Weave **2–5 natural `[[wikilinks]]`** into prose — not a dump of brackets at the bottom only.
2. Near the top (after the lead paragraph): a `Maps:` line listing parent MOC(s), e.g. `Maps: [[Second brain]]`.
3. Bottom of every note: a `## See also` section with related notes.
4. MOCs are **curated and grouped** (by subtopic, status, or relationship) — never a flat alphabetical dump of every linked note.
5. **No orphan notes.** Every note links to at least one other note or MOC, and appears on `Index.md`.
6. **No deep nesting.** Flat `Notes/` + `Maps/`; use links and MOCs for hierarchy.

## Ingest flow

1. Drop raw capture into `Inbox/YYYY-MM-DD-HHMM.md` (use `Templates/Inbox.md`).
2. Distill into one or more atomic notes in `Notes/` (use `Templates/Note.md`).
3. Link notes; add/update a MOC in `Maps/` when the cluster hits ~5 notes (`Templates/MOC.md`).
4. Set `source` on distilled notes back to the Inbox file.
5. Leave Inbox files in place (or move to `Archive/` once fully processed) — do not delete.

## Maintenance on every ingest

1. Update **`Index.md`**: one-line summary per note, grouped by type (`Maps`, `Projects`, `Ideas`, `People`, `References`, `Notes`). Keep `[[Home]]` and `[[How this vault works]]` listed.
2. Append to **`Log.md`** (append-only):
   ```markdown
   ## [YYYY-MM-DD] <action> | <summary>
   ```
   Actions include: `init`, `capture`, `distill`, `moc`, `archive`, `lint`, `remind`.
3. Bump `updated` on every edited note.

## Weekly lint checklist

- [ ] Orphans (notes with no inbound/outbound wikilinks)
- [ ] Broken `[[wikilinks]]` and missing files
- [ ] Contradictions between related notes (flag in Log; don’t silently overwrite)
- [ ] Unprocessed Inbox items older than a few days
- [ ] Open reminders (`remind_status: open`) past due
- [ ] Index/Log drift vs actual notes
