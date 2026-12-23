# TASKLIST

Work items still open for this repository. Any person may put in a new
item; the person who does the work marks it done (`+ [x]`) and puts the
change in as a commit.

<!-- format: v1 | fields: status, id, title, phase -->

+ [ ] TASK-002 [PHASE-XX]: Let a persona give a display name for a need or action
+ [x] TASK-003 [PHASE-XX]: Add a MockBus to check a Lock-time Bus.Publish direct
+ [x] TASK-004 [PHASE-04]: Move the true engine to netstandard2.1, for real Unity use
+ [xx] TASK-005 [PHASE-04]: Write a spec for the adapter layer — moved out, to modio
+ [xx] TASK-006 [PHASE-04]: Put that spec through a G review — moved out, to modio
+ [x] TASK-007 [PHASE-04]: Decide the public shape — settled, it is a property
+ [xx] TASK-008 [PHASE-04]: Build the adapter, by TDD — moved out, to modio
+ [x] TASK-009 [PHASE-05]: Give the goblin_scout persona a true threat action (dropped, see detail)
+ [xx] TASK-010 [PHASE-05]: Check a Germio rule can call it — moved out, to germio
+ [xx] TASK-011 [PHASE-05]: Wire one agent into stemic — moved out, to modio
+ [ ] TASK-012 [PHASE-XX]: Weigh a 100-agent, one-hour real Unity soak test
+ [x] TASK-013 [PHASE-XX]: Write the kind/persona pair for stemic's own two characters
+ [ ] TASK-014 [PHASE-XX]: Restore an Engine from a Snapshot, Needs and all
+ [ ] TASK-015 [PHASE-XX]: Restore a lock, so a held Behavior stays held
+ [ ] TASK-016 [PHASE-XX]: Turn down a Snapshot whose Needs do not match
+ [ ] TASK-017 [PHASE-XX]: Make no garbage on a Restore, the same bar as Live
+ [x] TASK-018 [PHASE-XX]: Point the contract tests at where the source files truly sit
+ [x] TASK-019 [PHASE-XX]: Bring shiori and tanukichi up to the design spec
+ [x] TASK-020 [PHASE-XX]: Run goblin_scout for a whole minute, and make all five show
+ [ ] TASK-021 [PHASE-XX]: Note that the first game's own plan asks for Needs the pair does not hold
+ [x] TASK-025 [PHASE-XX]: Put the long roadmap into Basic English
+ [x] TASK-026 [PHASE-XX]: Put the papers on the state, the changes, the measures, and the monitor into Basic English
+ [x] TASK-027 [PHASE-XX]: Build the sense of direction of a kind and a persona, for modio to read
+ [x] TASK-028 [PHASE-XX]: Hold the code, the schema, and the spec to one another by tests
+ [x] TASK-029 [PHASE-XX]: Test each rule of the Validator in one table, both ways
+ [x] TASK-030 [PHASE-XX]: Bring each message and each finding to the console of Unity
+ [x] TASK-031 [PHASE-XX]: Finish each part of the code that was only words

## Detail

### TASK-002

The Live Monitor's own dashboard chrome (its headings, its buttons)
switches between English and Japanese from a small, built-in word
set. The data itself does not: a need name such as `hunger` and an
action name such as `Socialize` come straight from a persona file's
own field names, with no display form given anywhere. So a need or
action name stays in English even when the dashboard is set to
Japanese.

A way to close it: let a persona file carry a display name for each
need and each action, in each language it wants to support (say,
`display_name: { en: "...", jp: "..." }` next to each need/action
entry). The monitor would read this at load time and fall back to
the raw key when a display name is missing, so an older persona file
with none still works with no change. This needs a small schema
addition on the persona file's own shape, and a short read path in
the monitor. See `docs/live_monitor_spec.md` for the full picture.

### TASK-003

Done on 2026-12-23. `Tests~/EditModeTests/Engine/LockBusPublishTests.cs` runs a true `Agent`, from its Update to the Bus, and checks in a Hard lock and in a Soft lock: a Threshold goes out once; it goes out again only after the Need comes down to its reset line; and a change of behavior waits till the lock ends. 1,000 signals in a lock make 0 bytes.

The Engine was right, and its code was not changed. No way in for a `MockBus` was put into the `Engine`: `Helpers/UnityBuild.cs` gives the `Agent` a stand-in `Bus`. To see that the tests can fail, the Engine was broken in two ways on purpose (no Threshold check in a lock; a switch in a lock), and they turned Red each time.

### TASK-004

**Done 2026-09-22 (commit `8646a82`), found and checked 2026-11-07.** `Scripts/Animo.csproj` holds `<TargetFramework>netstandard2.1</TargetFramework>` and
`<LangVersion>12</LangVersion>` (the same setting `Quyno`/`Signo`'s own `Core` .csproj holds). `dotnet build Scripts/Animo.csproj` builds with 0 errors and 0 warnings.
The commit also put six lines into `Scripts/Agent.cs`, the version `0.1.5` into `package.json` (it was `0.1.5-design`), and the author name `STUDIO MeowToon`.
Every test passes: 605 in `Tests~/EditModeTests` and 5 in `Tests~/MiniUnity.SelfTests`. The task of `stemic` that waits on this (its `TASK-015`) can move.

### TASK-005

**Moved out 2026-08-21, to `modio`.** This asked for a spec of the
adapter layer, before any code.

That spec was written, and grew past what a small adapter could be. It
needs seeking, a past of its own, and a way to carry one deed out over
time. **It is now `modio`, a build of its own**, and its spec is
`modio`'s own `docs/modio_spec.md`.

`animo` is owed nothing here. Its own public shape already serves —
see TASK-007.

### TASK-006

**Moved out 2026-08-21, to `modio`.** The G review of that spec goes
with the spec (`modio`'s own TASK-005 there).

### TASK-007

**Settled 2026-08-21: a property.**

`Engine.Behavior` gives back what was last picked, and `modio` reads
it once a tick. An event was weighed and let go: `modio` already looks
at the world every tick to seek (`modio`'s own `docs/modio_spec.md`
§3), so it is there to read a property anyway. **An event would add
work to join it up, and take it apart again, for nothing.**

`modio` fires a signal only where the Behavior has **changed**
(§7.10 there), so reading every tick costs nothing further on.

### TASK-008

**Moved out 2026-08-21, to `modio`.** Building it is `modio`'s own
work, by TDD, from the spec TASK-005 speaks of.

### TASK-009

**Dropped, 2026-08-19, in a later plan talk with Master.** A real,
headless run of `examples/goblin_scout.json` through `ScenarioRunner`
(a true fear spike at t=5s, 40s total) showed `Socialize` → `Flee`
(13s straight) → `SearchFood`, switching away from `Flee` while fear
was still at 72 (still high). This persona holds no true threat/
attack action at all — only `Flee`, `SearchFood`, `Rest`, `Patrol`,
`Socialize`. A first plan (this same day) held this would call for
an `Attack`-class need/action pair, since `stemic`'s own new
character was, at that point, meant as one enemy NPC (the true
reference to `stemic`'s own TASKLIST TASK-005/006 above was itself
stale even then — `stemic`'s own true numbers for that work had
moved to TASK-015/016 by that point).

A later plan talk (this same day) dropped the "enemy" framing for
`stemic`'s own new work for good, in place of a true pair of
characters with no fixed side at all. `goblin_scout` itself is left
untouched (a true, standing example persona, not tied to any one
game); TASK-013 below holds the true kind/persona work `stemic`'s
own PHASE-04 now calls for instead.

### TASK-010

**Moved out 2026-08-21, to `germio`.** A `germio` rule reaching this
engine is now `germio`'s own TASK-018 there: a `update_need` command,
firing an event out of the `Store`, which `modio` hears and turns into
a call to `Affect`.

`animo` gains nothing and loses nothing: `Affect(need, delta)` was
always its one way in, and still is.

### TASK-011

**Moved out 2026-08-21, to `modio`** (its own TASK-015 there).

This asked for one `Agent` to be wired into `stemic` and checked by
real play. Two things moved under it since:

+ **The joining up is `modio`'s own work**, not this engine's. See
  PHASE-04 in `ROADMAP.md`.
+ **The PoC is no longer one agent with the `goblin_scout` persona.**
  It is two, `place_curious` and `company_seeking`, built as a pair so
  that Maslow's own holding-back shows as the bond between them
  (`docs/persona_design_spec.md` §6).

**What this engine still owes is TASK-013** — writing those two out as
a real `animo.json` file.

### TASK-012

Not owed at all, but worth a true weigh once PHASE-04/PHASE-05 both close:
a 100-agent, one-hour real Unity soak test (too great a real ask
for this true phase, and not this engine's own true worth right
now — held here in case a later, real need calls for it).

### TASK-013

**The one thing this engine still owes the PoC.**

`docs/persona_design_spec.md` §6 holds both personas worked out in
full — every Stage, Need, starting value, rate, exponent, Action and
suppression, plus the influence and commitment bonus for each, all
checked by real sums. **Nothing is left to decide. What is left is to
write it out** as a real `animo.json` file, and see it read.

**Done 2026-08-22**: `examples/poc_pair.json`, with 9 tests in
`Tests~/EditModeTests/Integration/PoCPairEndToEndTests.cs`.

**Running it changed three numbers.** Every value in §6 had been
worked out by hand at t=0 alone; run for a whole minute, three things
broke that no hand-sum caught — an influence that took the pair's own
round apart, a suppression that kept 4 Stages from ever winning, and rates too slow for two Stages to reach where they could
win. All three are put right, and written up in
`docs/persona_design_spec.md` §6.

Over a minute, with `modio`'s own `Affect` calls standing in, both
show all five Stages:

    place_curious    Approach → Explore → ShowFind → GoHome → Rest
    company_seeking  Approach → Give → Tend → Approach → Call → Tend → Rest

**Two builds were waiting on this**: `modio`'s own TASK-015 and
`stemic`'s own TASK-021. Both may go ahead.

The older sketch of the pair, in `docs/adapter_spec.md`, is a sketch
only; §6 of the persona spec is the real thing.

### TASK-014

`Engine.Snapshot()` reads a whole state out — every base Need, every
effective Need, the Behavior, the lock, every action score.
**Nothing reads one back in.**

So an Engine can be watched, and never picked up again where it was
left. A run cannot be carried on from the middle; a game cannot be
saved and taken up later; a character cannot walk from one level into
the next and still feel what it felt.

**This is a hole in this engine itself**, not a want of some other
build. `Snapshot()` without a way back is half a thing.

Add `Restore(EngineSnapshot)`, its own other half.

**Test first:** take a Snapshot with `hunger` at 47.3, put every Need
somewhere else, Restore, and `GetNeed("hunger")` gives back 47.3.

**Settled, the word of the master, 2026-12-23. One rule for the whole group (`TASK-014` to `017`): after a Restore, the Engine goes on just as it would have with no Snapshot and no Restore at all.** The build has not begun.

| # | Part of the state | After a Restore | In `EngineSnapshot` today |
| --- | --- | --- | --- |
| 1 | the base Needs | as they were; the effective Needs are worked out again at once, so both `GetBaseNeed` and `GetNeed` read true with no `Live` in between | yes |
| 2 | the behavior | goes on; it did not change, so no signal goes out | yes |
| 3 | the lock: the time left, and Hard or Soft | as they were | no; to be put in |
| 4 | for each Threshold, if its Need is over the line (`is_above`) | as it was; with no such mark the same signal goes out a second time, where the Need is between the reset line and the trigger line | no; to be put in |
| 5 | the word to choose again with no bonus (`_force_reset_pending`) | as it was | no; to be put in |

**The main test:** two Engines of one persona get the same Affects. One of them is put through a Snapshot, into JSON, back, and a Restore into a new Engine, part way. The behavior and the signals of the two are the same to the end. Do this at a time with no lock, in a lock, between the two lines of a Threshold, and right after an Affect with `force_reset`.

A game that wants no lock in the next level calls `Unlock()` after the Restore. The new fields go to the page of the live monitor too, since it reads the same Snapshot; see that `Monitor/dashboard.html` still reads it.

### TASK-015

A Snapshot holds `is_locked` and `locked_behavior`. A Restore must put
those back too, or a state picked up again would let go of a hold it
was under.

**Test first:** Snapshot while locked, Restore, and `IsLocked` is
true with `LockedBehavior` unchanged.

`IsLocked` is not kept: it is true while `_lock_remaining` is more than zero. So the time left and the mode go into `EngineSnapshot`, by the rule settled in `TASK-014` on 2026-12-23.

### TASK-016

A Snapshot taken off one persona, put into an Engine built on another,
names Needs that Engine does not hold.

**Test first:** a Restore with an unknown Need throws, and leaves the
Engine as it stood. **Half a Restore does more harm than none at all.**

### TASK-017

`Live()` makes no garbage on the hot path, proven over 100,000 runs.
A Restore is not on the hot path, but it must not undo that work by
holding onto what it was given.

**Test first:** a Restore run many times over makes no garbage at all.

### TASK-018

Six tests fail today, and have for some time:

    Case01_DataCs_DocumentsNeedsJsonBridgeContract
    Case01_PhysicalValidator_DocstringMentionsA040
    Case02_Engine_Declares_LockedBehaviorIndex
    Case02_EngineCs_DoesNotContainNullCoalesceForResetThreshold
    Case03_Validator_DocumentsValidationResultInternalDesign
    Case04_SpecDocumentsDeepCopyContract

**Every one fails the same way**: `Assert.That(File.Exists(path))`
gives back false. They look for `Scripts/Data.cs`,
`Scripts/Engine.cs`, `Scripts/Validator.cs` — and those files moved
into `Scripts/Model/` and `Scripts/Core/` some time back. The tests
never followed.

**Done 2026-08-22.** Three files had moved — `Data.cs` into
`Scripts/Model/`, `Engine.cs` and `Validator.cs` into `Scripts/Core/`
— and six tests across six files still looked in the old place.

Every one now points where its file truly sits, and **all 605 tests
are green.**

These are contract tests: they hold a docstring to what a spec says.
**A wrong path means nothing is held at all**, and the test passes for
no reason or fails for no reason. Six of them had been failing
quietly, long enough that they read as part of the furniture.

### TASK-019

Done on 2026-12-23, tests first (8 of the new tests were Red before the change). `examples/shiori.json` and `examples/tanukichi.json` hold the numbers of `docs/persona_design_spec.md` §6, as they are: `idle` is out, and each of the five Stages has its Need. Run for a minute, both show every one of the five in each run.

The tests are in `Tests~/EditModeTests/Integration/SampleCharactersEndToEndTests.cs`. The run of a minute is one shared part, `Tests~/EditModeTests/Helpers/MinuteRun.cs`, and the goblin sample uses it too.

### TASK-020

Done on 2026-12-23, tests first (13 of the new tests were Red before the change). `examples/goblin_scout.json` holds the numbers of `docs/persona_design_spec.md` §6, as they are.

**What the runs showed.** With nothing to quiet a Need, the old file gave `Socialize` for 15.3 seconds and `SearchFood` for 44.7: hunger went to 100 and stayed, and no other deed could win. The influences were not the cause (the same run came with them taken out). When each deed quiets its own Need, the old file gave all five in 6 runs of 9: with fear up by 40 it did not run away, since the `exponent` of `Flee` was 2.5. The new numbers give all five in 9 of 9.

The tests are in `Tests~/EditModeTests/Integration/GoblinScoutEndToEndTests.cs`.

### TASK-021

**Found 2026-09-19, by setting two real things side by side.** The
first game's own plan (`documents`, `X_ファーストゲーム企画.md`,
2026-09-14) builds its whole NPC on this: *when `Fear` and
`Frustration` climb past a mark, the character turns from quiet to
angry*. But `examples/poc_pair.json` (2026-08-20) holds neither.
`place_curious_01` keeps `fatigue`, `exposure`, `loneliness`,
`recognition`, `curiosity`; `company_seeking_01` keeps `fatigue`,
`separation`, `loneliness`, `usefulness`, `togetherness`. No `fear`,
no `frustration`, in either one.

**Neither is wrong.** The plan was written from `Const.cs`'s own
standard eight (`hunger`, `fatigue`, `fear`, `loneliness`,
`confidence`, `curiosity`, `idle`, `frustration`); the pair was
written a month before, for a wholly different job. §13.3 lets a
persona hold Needs outside the standard set, and the pair does.

**What was checked, and found right:** the pair holds no `needs_meta`,
so its five own Needs have no tier. This is not a thing left out.
`persona_design_spec.md` §5 asks that every persona be given a pair of
Stages picked on purpose to compete, by close `tier` and close
`exponent` — and the pair carries those tiers on its **Actions**
(`Rest` 1, `GoHome` 2, `Approach` 3, `ShowFind` 4, `Explore` 5), which
is where the design puts them. Nothing to fix.

**What this task is:** not to add `fear` and `frustration` to the two
personas. Doing that would break the competing pair each was built
around. The two are for the first check that `stemic`, `Modio` and
`animo` run together at all; an angry NPC is the step after. **When
that step comes, it asks for a third persona of its own, built around
`fear` and `frustration` from the start.** Write that down where the
plan can see it, so no one later tries to bend the pair into it.

### TASK-025

`docs/animo_roadmap.md` passes the Basic English check and the Markdown check. Done on 2026-12-23, with no new word in `draft_words.md`.

### TASK-026

`docs/state_of_animo_v0.3.0.md`, `CHANGELOG.md`, `docs/benchmarks_v0.3.0.md`, `docs/live_monitor_spec.md` and `README.md` pass the Basic English check and the Markdown check. Done on 2026-12-23, with no new word in `draft_words.md`.

### TASK-027

`sense_of_direction` (0.0 to 1.0) was in `docs/animo_spec.md` from 2026-11-14 (§6.3, §7.2, §8.1, rule `A041`), and not in the code. `TASK-075` of `modio` waits for it. Done on 2026-12-23, tests first (18 of the new tests were Red before the build).

What is built: `sense_of_direction` on `Kind` and `Persona` in `Scripts/Model/Data.cs`, null where it is left out; the cascade in `Scripts/Core/Composer.cs` (the last one given wins, and 0.5 where none gives it); rule `A041` in `Scripts/Core/Validator.cs`; `Schemas/animo.schema.json`; and `Engine.SenseOfDirection`, read only, set once at the start, with 0 bytes made by a read. The tests are `SenseOfDirectionCascadeTests`, `A041_SenseOfDirectionRangeTests`, and `SenseOfDirectionTests`.

### TASK-028

Done on 2026-12-23, tests first (31 of the new tests were Red before the change). One field of `animo.json` is written down in the code, in the schema, and in the spec, and nothing held the three to one another. So they had gone out of step, and no test saw it.

**What was out of step, and is put right:** `needs` on a `Kind` was thrown away with no word (`README.md` and the schema say it may be given); `persona_name` was not in the schema, so all four examples failed it; `decay_multiplier` was not in the schema and not in the spec; rule `A016` had lost its condition, and gave its Warning for every file; `source_index` and `target_index` could be set from JSON; and the spec did not name some parts of the code.

**What holds it now:** `Tests~/EditModeTests/Validator/SchemaAndCodeAgreeTests.cs`. It sets the fields of the code against the schema and against the class cards of the spec, reads each file of `examples/` and each whole sample in the spec and in `README.md` against the schema, asks that no example gives a Warning, and looks for each public part and each fixed value in the spec. `validate_examples.mjs` could not run, and was taken out.

### TASK-029

Done on 2026-12-23, tests first (6 rows of the table were Red before the change). Some rules had only a test that looks for the name of the rule in the spec (`A040`), or only a test that asks for no Error (`A013`, `A016`, `A032`), so a rule could fire for every file, or for none, and no test saw it.

**What holds it now:** `Tests~/EditModeTests/Validator/RuleTableTests.cs`. Each row takes the same good file, breaks one thing, and asks for that one rule and no other; then it goes only as far as the rule lets it, and asks that the rule says nothing. A rule of the spec or of the code with no row turns a test Red.

**What was Red, and is put right:** a value that is not a number (NaN) went past the range checks of `A006`, `A008`, `A010`, `A023` and `A028`; and `personas` set to null stopped the check itself, in place of giving `A001`.

### TASK-030

Done on 2026-12-23, tests first (6 of the new tests were Red before the change). No message of `animo` came to the console of Unity: `AnimoLog` gave each one only to a hook for tests, and `PersonaCache` kept what the Validator found in a private field no one could read.

**What is built:** `AnimoLog` writes to `Debug` in Unity, and to the error output outside it; `PersonaCache.TakeFindings` hands over each finding once; and `AnimoBootstrapper` and `Agent` write them down at the start.

**How it is tested:** `Tests~/EditModeTests/Helpers/UnityBuild.cs` builds `Scripts/` with `UNITY_5_3_OR_NEWER` set, against small stand-ins for Unity and Germio, and runs the `Awake` of each. So the files for Unity alone are built by a test too. The true console of Unity is still to be looked at once, on the PC of the master.

### TASK-031

Done on 2026-12-23, tests first (12 of the new tests were Red before the change).

**What was only words, or not true, and is put right:** a `bonus` or a `suppression` of `0` was read as a field left out, so a Persona could not write `0` over its Kind (both are now null where they are left out); the clean-up of `AnimoBootstrapper` had nothing in it (it now runs at the start of each Play, since the Editor is still in Play while it leaves Play); `package.json` did not name `com.unity.nuget.newtonsoft-json`; 16 fixed values of `Const` were read by nothing, while the same numbers stood in the code; and 33 lines of notes said a part was still to be built.

**What holds it now:** `Tests~/EditModeTests/Convention/UnfinishedCodeTests.cs` finds an empty method, a fixed value nothing reads, a note of that kind, and a `package.json` that is not the one the spec shows. The two things for Unity (the clean-up, and the package) are still to be looked at once in the true Unity.
