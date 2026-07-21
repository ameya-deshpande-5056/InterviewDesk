# Git interview workflows

## Daily feature workflow

```bash
git clone <repository-url>
git switch -c feature/ticket-filter
git status
git add <exact-files>
git diff --cached
git commit -m "feat: add ticket filtering"
git fetch origin
git rebase origin/main
git push -u origin feature/ticket-filter
```

`clone` creates a local repository. `fetch` downloads remote references without changing the working tree. `pull` is fetch plus integration; choose its merge or rebase behavior explicitly. `push` publishes commits.

## Merge versus rebase

```text
merge:  A---B---M
             / 
        C---D   keeps branch history

rebase: A---B---C'---D'  rewrites local feature commits
```

Merge preserves the real branch topology and is safe for shared commits. Rebase creates a linear history but changes commit identities. Do not rebase commits other people already consume. Never use force push on a shared branch; if a private rebased branch requires it, prefer `git push --force-with-lease`.

## Conflict resolution

1. Run `git status` and open each unmerged file.
2. Understand both changes; do not blindly keep "ours" or "theirs".
3. Remove conflict markers and preserve the combined intent.
4. Build the affected projects.
5. `git add` resolved files, then continue with `git merge --continue` or `git rebase --continue`.
6. Abort safely with `git merge --abort` or `git rebase --abort` when the resolution is wrong.

## Cherry-pick

`git cherry-pick <commit>` copies one commit onto the current branch. Use it for a targeted hotfix or release backport, not as the normal way to synchronize long-lived branches. Resolve conflicts, validate, and record why the duplicated commit was needed.

## Interview traps

- `reset --hard` can discard uncommitted work; inspect first.
- `revert` creates a compensating commit and is normally safer on shared history.
- A commit is local until pushed.
- `.gitignore` does not untrack a file already committed.
- Small, focused commits are easier to review, revert, and cherry-pick.
