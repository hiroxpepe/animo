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

State on 2026-11-07, checked against the code.

| # | Part | State |
| --- | --- | --- |
| 1 | Phases | `PHASE-01` to `PHASE-04` are done; `PHASE-05` is in progress: the joining up to a real game is `modio`'s `TASK-015`, and what `animo` still owes are the persona tasks |
| 2 | The engine | `Scripts/Animo.csproj` is `netstandard2.1` with `LangVersion` 12 and builds clean (`TASK-004`, done) |
| 3 | The tests | 605 in `Tests~/EditModeTests` and 5 in `Tests~/MiniUnity.SelfTests`, all pass |

## Next move

There are 10 open tasks, all in `PHASE-XX` (see `TASKLIST.md`; it sets no order): the personas (`TASK-002`, `019`,
`020`, `021`), the restore of an Engine from a Snapshot (`TASK-014` to `017`, one group; `TASK-014` and `TASK-015` wait for the word of the master, see the notes), and a MockBus and a long soak test (`TASK-003`, `012`).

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
