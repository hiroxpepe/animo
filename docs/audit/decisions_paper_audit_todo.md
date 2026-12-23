# The biggest file is an old record, and four tasks are set to write it again

> A point to make better, found on 2026-12-10 at commit `b5f72ce`.
> Nothing in the repository was changed. The master decides.

## What stands

`docs/decisions/v0.1.5_ambiguity_resolution.md` is the record of the
answers to the open questions of the plan of 2026-05. Its first lines
say that every answer in it is built and tested.

| No. | Fact | Number |
| --- | --- | --- |
| 1 | Its size | 6,371 lines, 345,448 bytes: the biggest file of the repository |
| 2 | The spec, `docs/animo_spec.md` | 266,878 bytes |
| 3 | Words of the record that do not pass the word check | 914 |
| 4 | Lines of the record with Japanese | 40 |
| 5 | The Markdown check on the record | fails |
| 6 | Open tasks to put it into simple words | 4: `TASK-001`, `TASK-022`, `TASK-023`, `TASK-024` |

Two more papers did not pass the Markdown check on that day. They pass it
since 2026-12-23 (`TASK-026`, done).

## Why it is a problem

+ Four tasks, each of up to 8 hours, are for a record of questions
  that are closed. The same hours are not for the engine.
+ The record is bigger than the spec. An agent that looks for a rule
  may read the record and not the spec.
+ A commit that touches the record is stopped by the
  hook today.

## A way to put it right

The master says which:

1. The answers are in the spec: take the record out of the repository
   (it stays in `git`), and close the four tasks as dropped.
2. The record is needed: keep it, and do the four tasks. The Japanese
   lines and the faults of the Markdown check are put right in the
   same pass.

## Near tasks

`TASK-001`, `TASK-022`, `TASK-023`, and `TASK-024`. They
are about the words, and not about the question if the record is
still needed.

## How it was measured

The size of each file, the word check and the Markdown check of the
hook on each paper under `docs/`, and a count of lines with Japanese
letters.
