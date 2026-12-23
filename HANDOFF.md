# HANDOFF

> New chat starts here. Read this file first, before anything else.

## Read this first, in every new chat

**Read `CLAUDE.md`, in this repository, before any other work.** It
holds the one command that must be run once, for each clone
(`git config core.hooksPath .githooks`), and every rule the agent
holds to, here. **Every other repository in this family holds its own
`CLAUDE.md` too — read that one, in that repository, before any work
begins there.**

## Where things stand

State on 2026-12-23, checked against the code.

| # | Part | State |
| --- | --- | --- |
| 1 | Phases | `PHASE-01` to `PHASE-04` are done; `PHASE-05` is in progress: the joining up to a real game is `modio`'s `TASK-015`, and what `animo` still owes is under "Next move" |
| 2 | The engine | `Scripts/Animo.csproj` is `netstandard2.1` with `LangVersion` 12 and builds clean (`TASK-004`, done) |
| 3 | The tests | 888 in `Tests~/EditModeTests` and 5 in `Tests~/MiniUnity.SelfTests`, all pass |

## What holds the parts to one another

A field, a rule, or a fixed value stands in the code, in the schema, and
in the spec. On 2026-12-23 many of them were found out of step, and no
test had seen it. Four tests hold them now. When one is Red, look for the
part that was forgotten; do not make the test weaker.

| # | Test, in `Tests~/EditModeTests/` | What it holds |
| --- | --- | --- |
| 1 | `Validator/SchemaAndCodeAgreeTests.cs` | the fields of the code, the schema, and the spec are the same; each sample fits the schema and gives no Warning |
| 2 | `Validator/RuleTableTests.cs` | each rule fires for its own fault alone, and says nothing for a good file; a new rule needs a row |
| 3 | `Convention/UnfinishedCodeTests.cs` | no empty method, no fixed value that nothing reads, no note that says a part is still to be built |
| 4 | `Bootstrapper/MessagesReachTheConsoleTests.cs` and `StartOfPlayTests.cs` | the files for Unity alone are built and run, by way of `Helpers/UnityBuild.cs`, against small stand-ins |

What they do not hold: if the words of the spec are true in sense, and
how the true Unity acts.

## To look at once in the true Unity

These three were built with no Unity at hand (`TASK-030`, `TASK-031`).
They wait for the PC of the master at home. One start of the Editor is
enough for all three.

| # | What to do | It is right when |
| --- | --- | --- |
| 1 | Open the game with the newest `animo` | the package is read with no error, with `com.unity.nuget.newtonsoft-json` `3.2.1` |
| 2 | Set a Need in the JSON to `101`, and press Play; then put it back | one red line with `[A005]` is in the console; with the good file there is no line from `animo` |
| 3 | In Project Settings, Editor, set `When entering Play Mode` to `Reload Scene only`, and press Play two times | the second Play gives no Warning that says `already registered` |

## Next move

There are 7 open tasks, all in `PHASE-XX` (see `TASKLIST.md`; it sets no order).

| # | Task | What it waits for |
| --- | --- | --- |
| 1 | `TASK-014` to `017`, a Restore from a Snapshot (one group; **do this first**) | the GO of the master to build; the rule is settled, in the notes of `TASK-014` |
| 2 | `TASK-002`, a display name for a need or an action | the master, on the shape of the field |
| 3 | `TASK-021`, a third persona with `fear` and `frustration` | the step in the game that asks for it |
| 4 | `TASK-012`, a long run in the true Unity | a real need for it; it is not owed |

**For `modio`:** the sense of direction is built (`TASK-027`). Read it
from `Engine.SenseOfDirection` (0.0 to 1.0, set once at the start, with
no garbage), and a Need from `Engine.GetNeed`. `TASK-075` of `modio`
waited for this.

**Settled on 2026-12-23, and not to be opened again:** an influence is
`coefficient × strength × value` (spec §8.6.2 and §18.2); a `0` in the JSON
is a value given; and the four samples hold the forms of
`docs/persona_design_spec.md` §6.

Four points to make better are in `docs/audit/`; the master decides on each.

One more, seen on 2026-12-23 and not yet put to the master: `Agent` gives a
game no way to `Lock`, since it keeps its `Engine` private. `modio` is not
held back by this, for it holds an `Engine` of its own (`EngineMind`).

## The old record of choices

The answers to the open questions (`Q1` to `Q17`, and `Q-S1` to
`Q-S151`) were in `docs/decisions/v0.1.5_ambiguity_resolution.md`. It
was taken out on 2026-12-23, after its rules were checked against
`docs/animo_spec.md` and the code. **The spec is the one place for a
rule.** The code and the tests still name the numbers, such as `Q-S42`.
To read the reason for one, or the ways not taken, read the record in `git`:

```sh
git show c9951b1:docs/decisions/v0.1.5_ambiguity_resolution.md
```

## Giving a change to the master (the ask file)

This place cannot push to GitHub. A change goes to the master as an
ask file, and Webio pushes it from the PC of the master.

1. Make the change in a copy here, and run the checks of this
   repository.
2. Give the master one commit message, with its length, and wait for
   an OK.
3. Make the ask with `webio make-push <folder> "<message>" --out
   <folder>` (the program is in `app/src/CLI` of opinio). It runs the
   hooks, and makes `webio-ask-<id>.zip` only if they pass.
4. Give the file in the chat. The master clicks it in Webio, reads
   each file on the GO screen, and says Yes. Webio pushes, and the
   answer comes back in the same chat:
   `pushed <commit id> into refs/heads/master`.
5. When this place cannot get the newest head from GitHub, give that
   id with `--parent <commit id>`, and keep a copy with the same files
   as that commit.
6. For a change to more than one repository at once, make one group
   ask with
   `webio make-group "<message>" --out <folder> <folder> <folder> ...`.
   The master says Yes one time, and the answer is a list, one for each
   repository.

The rules of the ask file are in `docs/webio_bridge.md` of opinio.
