# The check of the example files cannot run

> A point to make better, found on 2026-12-10 at commit `b5f72ce`.
> Nothing in the repository was changed. The master decides.

## What stands

`validate_examples.mjs`, in the top folder, checks the JSON files of
`examples/` against the schema. Its first lines call it the gate
at the end of a phase.

| No. | Fact | Detail |
| --- | --- | --- |
| 1 | Line 12 of the file | It takes the library from one fixed place: `/home/claude/.npm-global/lib/node_modules/ajv/dist/ajv.js` |
| 2 | A run on 2026-12-10 | `node validate_examples.mjs` stops: the module is not found |
| 3 | Who runs it | No one. The hook does not, and no test does |
| 4 | Who names it | One file, `project_all_code.ps1`, which only copies code |
| 5 | The example files | 4: `goblin_scout.json`, `poc_pair.json`, `shiori.json`, `tanukichi.json` |

The path of row 1 is a folder of a work place of the past. It is not on
the work place of today, and not on a PC.

## Why it is a problem

The examples are what a new user copies. Nothing checks them against
the schema today, so an example can go out of step with the schema
and no one sees it. Two open tasks are about these files (`TASK-019`,
`TASK-020`).

## A way to put it right

The master says which:

1. The C# tests are the check: see that a test reads each of the four
   files against the schema, and take `validate_examples.mjs` out.
2. The Node check stays: take the library from the project (a
   `package.json` line), and run the check in the hook.

Not checked: how much of the four files the C# tests read today. One
test file names the folder `examples/`.

## Near tasks

`TASK-019` and `TASK-020` are about what the examples hold, and not
about this check.

## How it was measured

A reading of the file, one run of it, and `git grep` for its name and
for `examples/`.
