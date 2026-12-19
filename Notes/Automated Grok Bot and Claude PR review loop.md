---
type: idea
aliases:
  - Grok Bot and Claude review automation
  - Automated PR review fix loop
  - Grokbot Claude back-and-forth
  - AI PR review loop
tags: [github, grok-bot, claude, pr-review, automation]
created: 2026-12-18
updated: 2026-12-18
status: active
source: "[[Inbox/2026-12-18-0351]]"
---

# Automated Grok Bot and Claude PR review loop

Maps: [[Home]]

Automate the GitHub review back-and-forth: when Grok Bot finishes reviewing, Claude starts fixing automatically and keeps iterating until Grok Bot approves. Once approved, Claude merges — but only if AI merge is activated. Branch cleanup after merge stays with the reviewer under [[Grok Bot reviewer branch deletion after merge]], not the dev bot. Source dump: [[Inbox/2026-12-18-0351]]; findable from [[Index]].

## Loop

1. Grok Bot reviews the PR.
2. When review feedback is in, Claude automatically starts fixing.
3. Repeat until Grok Bot approves.
4. If AI merge is activated, Claude merges after approval.

## See also

- [[Grok Bot reviewer branch deletion after merge]]
- [[Home]]
- [[Index]]
- [[Inbox/2026-12-18-0351]]
