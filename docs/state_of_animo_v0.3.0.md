# State of Animo — v0.3.0

**Date**: end of Phase 3 (Task 3-6 Exit Gate complete)
**Author**: h.adachi (STUDIO MeowToon)
**Status**: The core engine works; the join to Unity and the package are still to be made.

This document is a snapshot of Animo at the end of Phase 3. It has two aims:

1. **Status** — what works, what is proven, what is shipped.
2. **Gap** — what is missing between "engineering done" and "product done",
   with an ordered action list for Phase 4 and on.

---

## 1. Phase Overview

```mermaid
flowchart LR
  P1["Phase 1<br/>Spec Definition<br/>v0.1.0"]
  P2["Phase 2<br/>Red Baseline +<br/>Spec Stabilization<br/>v0.2.0"]
  P3["Phase 3<br/>Core Engine +<br/>ScenarioRunner<br/>v0.3.0"]
  P4["Phase 4<br/>Unity Integration<br/>+ CLI<br/>v0.4.0"]
  P5["Phase 5<br/>Asset Store +<br/>Production Polish<br/>v1.0.0"]

  P1 --> P2 --> P3 --> P4 --> P5

  style P1 fill:#d1fae5
  style P2 fill:#d1fae5
  style P3 fill:#fef3c7,stroke:#f59e0b,stroke-width:3px
  style P4 fill:#fff,stroke-dasharray:4 4
  style P5 fill:#fff,stroke-dasharray:4 4
```

We are at the line between Phase 3 (done) and Phase 4 (next).

---

## 2. What Phase 3 Gives

### 2.1 Test and Build Status

| Measure                  | Value                 |
| ------------------------ | --------------------- |
| EditMode tests (Debug)   | **447 Green / 0 Red** |
| EditMode tests (Release) | **447 Green / 0 Red** |
| MiniUnity self-tests     | **5 Green / 0 Red**   |
| Combined                 | **452 Green / 0 Red** |
| Build warnings           | **0**                 |
| Build errors             | **0**                 |

### 2.2 Performance

| Operation                          | Result                          |
| ---------------------------------- | ------------------------------- |
| `Engine.Live(delta_time)` per call | **≈ 0.86 µs** (Release, .NET 8) |
| `Engine.Live` over 100K calls      | **0 bytes** of new memory       |
| `Engine.Affect` over 100K calls    | **0 bytes** of new memory       |
| `Engine.Lock + Unlock`             | **0 bytes** of new memory       |
| Frame budget @ 60 fps              | **0.5%** for 100 agents         |

### 2.3 Architecture

```mermaid
flowchart TB
  subgraph Core["Animo.Core (UnityEngine ZERO)"]
    Engine["Engine<br/>Live(delta_time) 5-step pipeline"]
    Composer["Composer<br/>Kind cascade + topo sort"]
    Validator["Validator<br/>A000-A040 rules"]
    PersonaCache["PersonaCache<br/>Flyweight + Stage 2"]
  end

  subgraph Model["Animo.Model (UnityEngine ZERO)"]
    Data["Data classes<br/>Persona / Kind / Influence / ..."]
  end

  subgraph Tools["Animo.Tools (UnityEngine ZERO)"]
    Runner["ScenarioRunner<br/>headless harness"]
    Trace["TraceResult<br/>CSV / JSON output"]
  end

  subgraph Unity["Animo (Unity layer)"]
    Agent["Agent<br/>MonoBehaviour"]
    Boot["AnimoBootstrapper<br/>scene init"]
    Store["Store<br/>singleton registry"]
  end

  Composer --> Engine
  PersonaCache --> Composer
  Validator --> PersonaCache
  Data --> Composer
  Data --> Engine
  Engine --> Runner
  Runner --> Trace
  Agent --> PersonaCache
  Agent --> Engine
  Boot --> PersonaCache
  Store --> Agent

  style Core fill:#dbeafe
  style Model fill:#dbeafe
  style Tools fill:#dbeafe
  style Unity fill:#fde68a
```

`Animo.Core`, `Animo.Model`, and `Animo.Tools` have **zero** UnityEngine
references; a `grep` of the code shows it. They run the same way inside Unity and in a
headless CLI.

### 2.4 How the Work Was Checked

Across 5 rounds of hard Gemini review during Phase 3:

```mermaid
pie title "Gemini critiques (28 total)"
  "Adopted (real bugs / quality)" : 22
  "Rejected (hallucination)" : 5
  "Deferred (Phase 4 spec)" : 1
```

Each note was settled by a real `grep` of the code, not by argument or by an
AI agreeing with itself.

---

## 3. Where Animo Stands as a Product

### 3.1 An Honest Score per Part

| Part                       | Stars | What it says                            |
| -------------------------- | ----- | --------------------------------------- |
| Quality of the build       | ★★★★★ | Ready for real use                      |
| Tests                      | ★★★★★ | 452 Green, each one run for real        |
| Performance                | ★★★★★ | 10 times better than the 10 µs target   |
| How exact the spec is      | ★★★★★ | 151 Q-S changes, each with its record   |
| How complete a product     | ★★★☆☆ | The core works, but has no product skin |
| Ready for the market       | ★★☆☆☆ | No start guide, no example, no package  |
| Money from it (today)      | ★★☆☆☆ | Almost none until Phase 4 and on        |
| Value for learning, method | ★★★★★ | A worked example of LLM-led OSS         |

### 3.2 What Animo IS today

+ A **proven, zero-GC Utility AI core** that takes care of 100s of agents at
  60 fps, with more than 99% of the frame budget still free.
+ A **headless simulator** (`ScenarioRunner`) that can check the JSON of a designer
  outside of Unity. It gives CSV and JSON records, so a test can see if something broke.
+ A **method that can be used again**: the spec comes first, a hard review looks for
  faults, and `grep` gives the proof. Other small OSS engines could use it.

### 3.3 What Animo is NOT yet

+ **Not a Unity Asset Store package.** There is no `.unitypackage` and no example scene,
  so a user cannot put it in and start at once.
+ **Not easy to start with.** The spec is more than 6,000 lines of internal design notes. A
  Quick Start for users is not there.
+ **Not seen by people.** There is no site, no video, and no blog post.
+ **Not tried by real users.** The 452 tests check the behavior against
  the spec. They do not say if a designer is happy with writing the JSON,
  or if a game maker is happy with the API.

---

## 4. The Gap for Phase 4 and On (open points)

Only the points that keep Animo from being a product people can use are here. The first in the
order is the one that gives the most for the least work.

```mermaid
flowchart LR
  G1["G-1<br/>Unity Integration<br/>(Phase 4 official)"]
  G2["G-2<br/>Quick Start docs<br/>README + sample"]
  G3["G-3<br/>Demo scene<br/>+ short video"]
  G4["G-4<br/>CLI tool<br/>animo-runner~"]
  G5["G-5<br/>Asset Store<br/>package"]
  G6["G-6<br/>Q-S54 spec<br/>extension"]
  G7["G-7<br/>Non-Engine test<br/>depth audit"]

  G1 --> G2 --> G3 --> G5
  G1 --> G4
  G6 -.optional.-> G1
  G7 -.optional.-> G1

  style G1 fill:#fecaca,stroke:#dc2626,stroke-width:2px
  style G2 fill:#fed7aa
  style G3 fill:#fed7aa
  style G4 fill:#fef3c7
  style G5 fill:#fef3c7
  style G6 fill:#e0e7ff
  style G7 fill:#e0e7ff
```

### G-1: Joining to Unity (the main work of Phase 4) — 🔴 needed first

+ **Status**: not started
+ **What**: Join `Agent` and `AnimoBootstrapper` to a real Unity scene; check
  how an agent made from a `prefab` starts; make a `*.unitypackage`.
+ **Why needed first**: till this is done, Animo cannot be used in any real game.
+ **Work**: middle size (the Unity layer is thin by design: see `Agent.cs` and
  `AnimoBootstrapper.cs`).

### G-2: A Quick Start for users — 🟠 high

+ **Status**: missing
+ **What**: A `docs/quick_start.md` that gives the 5-minute way from
  "I have the Animo files" to "an NPC is running on my screen".
+ **Why high**: the current spec (`animo_spec_v0.1.5_EN.md`) is 6,000+ lines
  of *internal design notes*, and not a guide for users. A new user goes away.
+ **Work**: small (the engine works; only the guide is needed).

### G-3: Example scene and short video — 🟠 high

+ **Status**: missing
+ **What**: A Unity scene with 3-5 NPCs, where anyone can see that each one acts
  in its own way, and a 60-second video of the screen.
+ **Why high**: words cannot say "the NPCs feel alive". For OSS, only a thing people can
  see makes them take it up.
+ **Work**: middle size (it needs simple NPC art and movement; the basic shapes of
  Unity and the state names of the Animator could stand in for them at first).

### G-4: CLI tool (`animo-runner~/`) — 🟡 middle

+ **Status**: not started; the spec is in §6 of the roadmap
+ **What**: A thin `dotnet` command-line tool over `ScenarioRunner`:
  `animo-runner persona.json --duration 10 --delta_time 0.1 --out trace.csv`.
+ **Why middle**: a designer sees the result of a change without starting Unity.
  It is a great help for tuning, and less so for someone who uses Animo for the first time.
+ **Work**: small (Core has no Unity in it, so the CLI is thin).

### G-5: Asset Store package — 🟡 middle

+ **Status**: not started; it needs G-1, G-2, G-3
+ **What**: Send it to the Unity Asset Store. It could be free (to get to the most people) or paid.
+ **Why middle**: it is the common place for people to get Unity tools.
+ **Work**: middle size (the package data, pictures of the screen, the review by the store).

### G-6: Q-S54 in the spec — what `GetNeed` gives after `Affect` — 🟢 low

+ **Status**: put off from Phase 3 (Gemini round 4, #6)
+ **What**: Spec how `_effective_needs` should behave between an `Affect`
  call and the next `Live(delta_time)`. Today the code writes the new base value over it,
  so the effect of an Influence in the middle of a frame is lost.
+ **Why low**: no bug can be seen today (the tests cover this without an Influence); it
  will be of weight for later tools that read the needs between two frames.
+ **Work**: small (a talk on the spec, a 1-line change of the Engine, and new tests).

### G-7: A deeper look at the tests outside the Engine — 🟢 low

+ **Status**: done in part
+ **What**: The tests of the hot path of the Engine were looked at in depth in Phase_3_4_2 (Step1-5,
  Commitment, Maslow, and Threshold all went from `Is.Not.Null` to a check of the
  number). This was not done for `Store`, `Bus`, and a small number
  of tests that only check that a thing is there (`ApplyNonTierMetadataDeclarationTests`,
  `EnginePreviousBehaviorFieldTests`, and others).
+ **Why low**: those parts are simpler, and nothing in them that worked has broken.
  But the same method should be used in every part.
+ **Work**: small for each file, about 10-20 files in all.

---

## 5. Recommended Path to v1.0.0

```mermaid
gantt
  title Path from v0.3.0 to v1.0.0
  dateFormat YYYY-MM
  axisFormat %b
  section Phase 4
    G-1 Unity Integration    :crit, p4a, 2026-06, 2M
    G-4 CLI runner           :p4b, 2026-06, 1M
  section Phase 5
    G-2 Quick Start docs     :p5a, after p4a, 2w
    G-3 Demo scene + video   :p5b, after p5a, 1M
    G-5 Asset Store submit   :p5c, after p5b, 2w
  section Optional
    G-6 Q-S54 spec ext       :p4c, after p4a, 1w
    G-7 Test depth audit     :p4d, after p4a, 2w
```

The dates above are only a rough shape, not a promise.

---

## 6. Comparison Against Existing Solutions

| Product               | Tests run      | Speed it gives      | Spec papers     | Price     |
| --------------------- | -------------- | ------------------- | --------------- | --------- |
| **Animo v0.3.0**      | 452 Green      | Live 0.86 µs / 0 GC | 151 Q-S changes | OSS (MIT) |
| `Apex Utility AI`     | not made known | not made known      | API papers only | $75       |
| Behavior Designer Pro | not made known | not made known      | API papers only | $95       |
| `NodeCanvas`          | not made known | not made known      | mostly guides   | $95       |

The care that goes into building Animo, and how **open** it is, go past the paid tools. The gap
now is **product finish**, not build quality.

---

## 7. One-Line Summary

> Animo v0.3.0 is **a very well made engine with no product around
> it**: a zero-GC Utility AI core, proven against its spec and ready for real
> games. Only three things keep people from using it: there is no Unity package,
> no Quick Start, and nothing to see on a screen.

Phase 4 closes that gap.
