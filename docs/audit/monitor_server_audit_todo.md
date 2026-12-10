# No test runs the monitor server

> A point to make better, found on 2026-12-11 at commit `50c9ced`.
> Nothing in the repository was changed. The master decides.

## What stands

`Scripts/Tools/MonitorServer.cs` is a server that uses
`System.Net.WebSockets`. The tests of `Tests~/EditModeTests` build it
into the test program, but never run one of its lines.

| No. | Fact | Number |
| --- | --- | --- |
| 1 | Lines of code in `MonitorServer.cs` | 87 |
| 2 | Lines a test runs | 0 of 70 |
| 3 | Methods not run | all: the two ways to make one, `setOfOne`, `RunAsync`, `handleAsync`, `readLoopAsync`, `closeQuietly` |
| 4 | `Monitor/Program.cs` | 44 lines of code, in no test project |

A line of code is a line that is not blank and not a comment. A line a
test runs is a line that holds a step the program takes, and that the
tests did take.

## Why it is a problem

The server is the way the monitor gets its data. If it breaks, the
tests stay green.

## A way to put it right

The master says which:

1. A test that starts the server on a local port and joins it with a
   client. This is a real test of the lines, but it uses a port and
   takes time. The test rule of the master says a test is at most 100
   ms and builds its own material, and a real socket is hard to keep
   inside it.
2. Split out the part that reads and answers one message, so that a
   test can run it without a socket, and leave the socket part as it
   is.

Not checked: whether the file can be split in that way.

## Near tasks

None. No open task in `TASKLIST.md` names `MonitorServer`.

## How it was measured

The tests of `Tests~/EditModeTests` were run once with a line counter
(`coverlet`) on a copy outside the repository. The counter was added to
the copy only. The 605 tests passed.
