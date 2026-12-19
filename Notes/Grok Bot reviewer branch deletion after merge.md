---
type: idea
aliases:
  - Reviewer Grok Bot deletes branch after merge
  - Grokbot branch delete after merge
  - Reviewer bot branch cleanup
tags: [github, grok-bot, branch-deletion, review]
created: 2026-12-18
updated: 2026-12-18
status: active
source: "[[Inbox/2026-12-18-0351]]"
---

# Grok Bot reviewer branch deletion after merge

Maps: [[Home]]

After a pull request merges, the **reviewer** Grok Bot should delete the head branch — not the dev bot. That keeps cleanup with the reviewer role and avoids the implementing agent tearing down its own branch. This policy pairs with the [[Automated Grok Bot and Claude PR review loop]], where Grok Bot owns review/approval and Claude owns fixes (and merge when AI merge is on). Captured in [[Inbox/2026-12-18-0351]]; listed on [[Index]].

## Policy

- **Do:** reviewer Grok Bot deletes the branch after merge.
- **Do not:** have the dev bot delete the branch after merge.

## See also

- [[Automated Grok Bot and Claude PR review loop]]
- [[Home]]
- [[Index]]
- [[Inbox/2026-12-18-0351]]
