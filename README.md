# Lemme jot that down real quick

A clean, Wikipedia-style Obsidian second-brain vault — warm paper & ink vibes courtesy of [Potter](https://github.com/LucasStrand/potter-theme).

Repo root **is** the Obsidian vault root. Open this folder in Obsidian and you’re in.

## Open on desktop

1. Clone the repo (or pull if you already have it):
   ```bash
   git clone https://github.com/LucasStrand/lemme-jot-that-down-real-quick.git
   ```
2. In Obsidian: **Open folder as vault** → select the cloned directory.
3. Potter should already be selected under **Settings → Appearance → Themes**. Toggle light/dark as usual.

## Open / sync on mobile

- **Obsidian Git** (community plugin): install it, point it at this repo, and sync with pull/push.
- Or clone/pull with any git client that can share a folder Obsidian can open (Working Copy, Termux, etc.).

Keep local-only workspace files out of git (see `.gitignore`). Theme, appearance, and vault notes stay shared.

## Potter flavors

| Mode | Flavor | How you get it |
|------|--------|----------------|
| Light | **Potter Parchment** | Theme = Potter + light mode |
| Dark | **Potter Quill** | Theme = Potter + dark mode (default dark) |
| Dark (optional) | **Potter Ink** | Enable the `potter-ink` CSS snippet under **Appearance → CSS snippets** for a deeper OLED-friendly black |

Accent is peach (`#e08a6a` in dark / `#d77250` in light). Ink is off by default so Quill stays the everyday dark look.

## How the vault works

Start at [[Home]]. Capture dumps in `Inbox/`, distill into atomic notes in `Notes/`, grow [[Maps of Content]] when a topic clusters, and never delete — archive instead. See [[How this vault works]] and `AGENTS.md` for the full maintenance schema.
