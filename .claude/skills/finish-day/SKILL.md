---
name: finish-day
description: Finish an Advent of Code day - complete its notes and stars, verify the build, and land its branch on main with a rebase and fast-forward merge.
argument-hint: [day]
disable-model-invocation: true
---

# Finish a day

Wrap up a solved day and land its branch on `main`, following CLAUDE.md section 7.

Arguments: `$ARGUMENTS`, optionally the day number. Otherwise use the current `day-NN-*`
branch. Below, `day-02-bridge-repair` stands for that branch.

## Steps

1. **Check the state.** You must be on the day's branch. Ask the user how many stars they
   earned (1 or 2); never assume an answer was accepted. If there are uncommitted changes
   to the solution, ask whether to commit them first.
2. **Verify:** `dotnet build` succeeds without warnings, and
   `dotnet run --project src/Day02-BridgeRepair` prints the answers.
3. **Complete the notes.** Make sure the day's `README.md` has the question and accepted
   answer of every solved part in its Puzzle table, and its Algorithm, In practice, Approach,
   Complexity and Lessons learned filled in for every solved part. Fill in the stars in the root
   `README.md` puzzles table, written as escaped asterisks so Markdown shows them as stars:
   `\*` for one star or `\*\*` for two. Update the star total above the table too.
   Commit: `docs(day02): complete notes and progress`.
4. **Land the branch** with a linear history; never create a merge commit:

   ```powershell
   git rebase main
   dotnet build
   git switch main
   git merge --ff-only day-02-bridge-repair
   git branch -d day-02-bridge-repair
   ```

   If the fast-forward is refused, switch back to the branch, rebase again and retry.
   If a rebase conflicts, stop and show the conflict instead of resolving it on your own.
5. **Push** `main` if the repository has an `origin` remote: `git push origin main`.
   If the day's branch was pushed earlier, delete it there too:
   `git push origin --delete day-02-bridge-repair`.

Finish with a short summary: the commits that landed on `main`, the stars recorded, and
whether `main` was pushed.
