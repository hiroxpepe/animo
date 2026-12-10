# Some core lines are never run by a test

> A point to make better, found on 2026-12-11 at commit `50c9ced`.
> Nothing in the repository was changed. The master decides.

## What stands

The tests of `Tests~/EditModeTests` run 1,406 of 1,574 lines in the
16 files of `Scripts/` that they build in (89.3 in every 100). In 6
files, the lines that no test runs are these:

| No. | File | Lines a test runs | Not run | Methods with lines not run |
| --- | --- | --- | --- | --- |
| 1 | `Core/Validator.cs` | 393 of 412 | 19 | `validateBinding` 6, `ValidateStage2` 3, and 5 more |
| 2 | `JSON.cs` | 30 of 47 | 17 | both `WriteJson` of `NeedsConverter` and `RatesConverter` (all of them), `Parse` 2, `Serialize` 1 |
| 3 | `Core/Engine.cs` | 295 of 310 | 15 | the way to make one 11, `Lock`, `GetBaseNeed`, `GetEffectiveNeed`, `AgentID` |
| 4 | `Tools/TraceResult.cs` | 51 of 62 | 11 | `ToJSON` (all of it) |
| 5 | `Model/Data.cs` | 127 of 137 | 10 | `Binding.DeepCopy` (all of it), `Persona.DeepCopy` 3, `Needs.Get`, `Needs.Normalized` |
| 6 | `Store.cs` | 22 of 30 | 8 | `Affect` (all of it), `Unregister` 2 |

Together: 80 lines. `Tools/MonitorServer.cs` is a separate point, in
`monitor_server_audit_todo.md`.

A line a test runs is a line that holds a step the program takes, and
that the tests did take.

## Why it is a problem

The lines that are never run are the ones that write the data out
(`WriteJson`, `ToJSON`, `DeepCopy`) and the checks of rare cases in the
validator. A fault in them would not be seen by the tests.

## A way to put it right

Add a test for each method of the table that is not run at all. The
master says if it is worth the work: a test that only runs a line does
not prove the line is right.

## Near tasks

None. No open task in `TASKLIST.md` is about these lines.

## How it was measured

The tests of `Tests~/EditModeTests` were run once with a line counter
(`coverlet`) on a copy outside the repository. The counter was added to
the copy only. The 605 tests passed.
