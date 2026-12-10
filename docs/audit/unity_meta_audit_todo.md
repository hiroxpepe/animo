# The package holds no `.meta` file at all

> A point to make better, found on 2026-12-10 at commit `b5f72ce`.
> Nothing in the repository was changed. The master decides.

## What stands

This repository is a Unity package (`package.json`,
`com.meowtoon.animo`). Unity keeps a `.meta` file beside every file
and folder of a package, and the `.meta` file holds the id by which a
scene knows a script.

| No. | Fact | Number |
| --- | --- | --- |
| 1 | `.meta` files in `git` | 0 |
| 2 | C# files under `Scripts/` | 19 |
| 3 | `germio`, for comparison | 72 `.meta` files in `git` |

No game takes this package today (`HANDOFF.md`: the joining up to a
real game is `TASK-015` of `modio`).

## Why it is a problem

The day a game takes the package, Unity makes all the `.meta` files
on that PC, with new ids. If they are not put in `git` from that PC, the
next machine makes its own, and a scene that points to a script by id
breaks. `germio` has three open tasks for this kind of fault in the
games (`TASK-064`, `TASK-097`, `TASK-098`).

## A way to put it right

Make it one step of the task that first puts the package in a game:
the master opens the package in Unity on his PC one time, and puts the
`.meta` files that Unity made into a commit.

By the rule of the family the agent does not make or commit a `.meta`
file (opinio, `docs/webio_bridge.md`, part 18.6, row 4).

## Near tasks

None is open here. `TASK-015` of `modio` is the join to a game.

## How it was measured

`git ls-files` for files that end in `.meta`.
