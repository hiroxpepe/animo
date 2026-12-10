# The spec names three files that are not there

> A point to make better, found on 2026-12-10 at commit `b5f72ce`.
> Nothing in the repository was changed. The master decides.

## What stands

Every path in code marks in the Markdown files was set against the
files that `git` holds. 30 paths in 9 papers name no file. 21 of them
are in papers of the past (`CHANGELOG.md`, the development log, the
old decisions, the long roadmap), where an old name is right. Four are
files of other `repositories`, named so in words. One is a paper
still to be made, and one is a folder that is there. Three are in the
spec:

| No. | Path in `docs/animo_spec.md` | What is true |
| --- | --- | --- |
| 1 | `Scripts/Data.cs` | It is `Scripts/Model/Data.cs` |
| 2 | `Scripts/Engine.cs` | It is `Scripts/Core/Engine.cs` |
| 3 | `docs/llm_cheatsheet.md` ("Distributed as") | No file of that name |

## Why it is a problem

The spec is the paper an agent reads to find the code. Row 3 sends the
reader to a guide that was not written, or was taken out.

## A way to put it right

Put right rows 1 and 2. For row 3, the master says if the guide is
still wanted; if not, the line comes out.

## Near tasks

None is open for this. `TASK-025` is about the words of the long
roadmap, where 11 of the 30 paths are.

## How it was measured

A small Node program matched every path in code marks against the list
of `git ls-files`. Each of the 30 was then read in its line.
