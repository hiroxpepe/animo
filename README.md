# Animo

> **A Maslow-Driven Utility AI for Game Agents**
>
> The WHY layer of the STUDIO MeowToon game stack.

[![.NET](https://img.shields.io/badge/.NET-8-blueviolet?logo=dotnet)](https://dotnet.microsoft.com/)
![Package](https://img.shields.io/badge/package-0.1.5-orange)
[![License](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)

---

## In thirty seconds

1. **What it is.** A Utility AI engine for a game's own agents: enemies,
   non-player characters, anything that needs to *want* something.
2. **How you use it.** You write a JSON file that says what an agent
   *cares about*. The engine works out the inner needs as time passes, and
   decides what the agent does next.
3. **What it leaves out.** No behavior tree, no state machine, and no
   search by name in the hot path.
4. **What is true today.** The numbers are in "Where it stands today". Each
   one was measured by running the tests in this repository.

> **Germio asks "what." Briko asks "where." Animo asks "why."**
> **Modio asks "how."**

---

## The questions of the stack

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
flowchart TB
    classDef normal fill:#EEF0F4,stroke:#343A4A,color:#343A4A
    classDef here fill:#FFE0C2,stroke:#F7893B,color:#343A4A

    GERMIO["germio: WHAT<br/>what happens, the game logic"]:::normal
    BRIKO["briko: WHERE<br/>where it happens, the level"]:::normal
    ANIMO["animo: WHY<br/>why an agent acts, its inner state"]:::here
    MODIO["modio: HOW<br/>how the deed is carried out"]:::normal

    GERMIO --> ANIMO
    BRIKO --> ANIMO
    ANIMO --> MODIO
```

Most game AI mixes *what* the agent does in with *why* it does it. Animo
keeps the two apart, and that is the whole point of it.

---

## Why Animo?

Most game AI uses a Behavior Tree, or a Finite State Machine. Both put *what
to do* into words, but force *why* to be put in too, in an indirect way:
through the order of points, the conditions for a change, or a shared set of
variables on a blackboard.

Animo turns this around. **You state the needs.** The engine works out the
rest, on its own.

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
flowchart TB
    classDef normal fill:#EEF0F4,stroke:#343A4A,color:#343A4A
    classDef yes fill:#CFF0D6,stroke:#343A4A,color:#343A4A
    classDef no fill:#FBD0D5,stroke:#DD4656,color:#343A4A

    BT["Behavior Tree: Sequence → Selector → Condition → Action"]:::no
    BTWHY["WHY is hidden inside the transition logic"]:::no
    NEED["Animo: Needs (hunger, fear, curiosity)"]:::yes
    SCORE["Utility score for each action"]:::yes
    PICK["Pick the best"]:::yes
    ANIMOWHY["WHY is data: JSON that an LLM can write"]:::yes

    BT --> BTWHY
    NEED --> SCORE --> PICK
    NEED --> ANIMOWHY
```

You write this:

```json
{
  "agent_id": "goblin_01",
  "kind_ids": ["goblin", "scout"],
  "needs": {
    "hunger": 40, "fear": 55, "curiosity": 45
  }
}
```

The engine takes it from there: decay, holding a need back, working out a
score, switching between acts, locking to an animation, all of it.

---

## Where it stands today

Measured on 2026-12-21, on the master branch.

| No. | What | Result |
| --- | --- | --- |
| 1 | `Tests~/EditModeTests`, run with `dotnet test` | 605 passed, 0 failed |
| 2 | `Tests~/MiniUnity.SelfTests` | 5 passed, 0 failed |
| 3 | C# files in `Scripts/` (not `bin` or `obj`) | 19 |
| 4 | Different Validator codes (`A…`) that appear in `Scripts/Core/Validator.cs` | 35, from A000 to A040 |
| 5 | Sample personas in `examples/` | 4 |

The phases, from `ROADMAP.md`:

| No. | Phase | State |
| --- | --- | --- |
| 1 | PHASE-01: fix the spec, build the schema and the test base | done |
| 2 | PHASE-02: build the core engine, with zero GC proved | done |
| 3 | PHASE-03: build the Unity layer and a stand-alone tool | done |
| 4 | PHASE-04: build a true, public interface that Germio can call | done |
| 5 | PHASE-05: prove that a real Germio game can call this engine (a PoC) | in progress |

Not measured today: speed, and memory use. The zero-GC claim stands on the
test in `Tests~/` and on `docs/benchmarks_v0.3.0.md`, which was taken on a
Windows machine for an older build. It was not run again for this page.

---

## The build, at a glance

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
flowchart TB
    classDef normal fill:#EEF0F4,stroke:#343A4A,color:#343A4A

    JSON["animo.json<br/>kinds[] and personas[]"]:::normal
    MODEL["Animo.Model<br/>Root · Kind · Persona · Needs · Rates<br/>Influence · Action · Binding"]:::normal
    COMPOSER["Composer<br/>deep copy and cascade"]:::normal
    VALIDATOR["Validator<br/>the rules A000 to A040"]:::normal
    ENGINE["Engine<br/>the five steps of Live(delta_time)"]:::normal
    AGENT["Agent (Unity MonoBehaviour)"]:::normal
    STORE["Store<br/>the one and only copy"]:::normal
    BUS["Germio.Bus (outside this package)"]:::normal

    JSON -->|deserialize| MODEL
    MODEL -->|raw Persona| COMPOSER
    MODEL -->|validate| VALIDATOR
    COMPOSER -->|composed Persona| ENGINE
    ENGINE -->|behavior change| AGENT
    AGENT -->|Register and Unregister| STORE
    STORE -->|Affect relay| ENGINE
    AGENT -->|Bus.Publish, cached strings| BUS
```

### Where one layer ends (a strict rule)

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
flowchart TB
    classDef normal fill:#EEF0F4,stroke:#343A4A,color:#343A4A

    ANIMO["Animo: Agent · Store · Const<br/>the Unity layer"]:::normal
    CORE["Animo.Core: Engine · Composer · Validator<br/>the logic layer"]:::normal
    MODEL["Animo.Model: Root · Kind · Persona · Needs<br/>the pure data layer"]:::normal

    ANIMO -->|uses| CORE
    ANIMO -->|uses| MODEL
    CORE -->|uses| MODEL
```

A higher layer may use a lower one. A lower layer **must not** know of a
higher one at all. This is what lets `Animo.Core` be tested with no Unity at
all: it has no `UnityEngine` reference.

---

## How one frame works (`Engine.Live(delta_time)`)

Every Animo agent runs the same five steps, each frame. The Lock part lets
an animation's own state freeze a decision, with no freeze on the simulation
itself.

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
flowchart TB
    classDef normal fill:#EEF0F4,stroke:#343A4A,color:#343A4A
    classDef yes fill:#CFF0D6,stroke:#343A4A,color:#343A4A
    classDef no fill:#FBD0D5,stroke:#DD4656,color:#343A4A

    START(["Live(delta_time) is called"]):::normal
    S1["Step 1: natural decay<br/>update each Need with its Rates, clamp 0 to 100"]:::normal
    S2["Step 2: effective needs<br/>apply the influences in order, clamp after each edge"]:::normal
    S3["Step 3: threshold check<br/>compare with the last frame, Bus.Publish"]:::normal
    S4["Step 4: score of each action<br/>Maslow holds a need back, a bonus for the current act"]:::normal
    LOCK{"Is the agent locked?"}:::normal
    S5["no: Step 5, pick the best score"]:::yes
    SKIP["yes: skip Step 5, keep the locked behavior"]:::no
    END(["the behavior is updated"]):::normal

    START --> S1 --> S2 --> S3 --> S4 --> LOCK
    LOCK -->|no| S5 --> END
    LOCK -->|yes| SKIP --> END
```

---

## Maslow, and holding a need back

The one part that makes Animo *Maslow*. A low-tier need (survival) holds a
high-tier one (rising to your own full self) back, but only while it is, in
fact, unmet.

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
flowchart TB
    classDef normal fill:#EEF0F4,stroke:#343A4A,color:#343A4A

    T1["Tier 1: Physiological<br/>hunger, thirst, sleep"]:::normal
    T2["Tier 2: Safety<br/>fear, shelter"]:::normal
    T3["Tier 3: Social<br/>belonging, affection"]:::normal
    T4["Tier 4: Esteem<br/>status, recognition"]:::normal
    T5["Tier 5: Self-actualization<br/>curiosity, creativity"]:::normal

    T1 -.->|holds back, while Tier 1 is high| T2
    T2 -.->|holds back, while Tier 2 is high| T3
    T3 -.->|holds back, while Tier 3 is high| T4
    T4 -.->|holds back, while Tier 4 is high| T5
```

A goblin that is near starving will not go out to explore. A safe, well-fed
goblin will. This comes straight out of the formula. Nowhere do you write "if
in need of food, then no exploring."

---

## Cascading: Kind × Persona

Much like CSS, Animo lets you set a type (`kinds`), then change it per
single agent (`personas`). The cascade is **last-wins**, and copied deep, to
keep clear of a shared-reference bug.

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
flowchart TB
    classDef normal fill:#EEF0F4,stroke:#343A4A,color:#343A4A
    classDef yes fill:#CFF0D6,stroke:#343A4A,color:#343A4A

    K1["kind: goblin<br/>hunger 40, fear 70"]:::normal
    K2["kind: scout<br/>curiosity 80"]:::normal
    P["persona: goblin_01<br/>fear 55"]:::normal
    RESULT["composed<br/>hunger 40 from goblin<br/>fear 55 from the persona<br/>curiosity 80 from scout"]:::yes

    K1 -->|merge| K2
    K2 -->|merge| P
    P -->|deep copy| RESULT
```

`kind_ids: ["goblin", "scout"]` means *be a goblin, but also a scout*. The
persona's own JSON lists only what is different.

---

## The check of a file: schema, then Validator

Every `animo.json` is checked against `Schemas/animo.schema.json` (JSON
Schema **Draft-07**) before the runtime Validator is run. The schema checks
types, structure, ranges, and patterns. The Validator handles meaning across
fields, cycle checks, and fill-in points.

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
flowchart TB
    classDef normal fill:#EEF0F4,stroke:#343A4A,color:#343A4A
    classDef yes fill:#CFF0D6,stroke:#343A4A,color:#343A4A
    classDef no fill:#FBD0D5,stroke:#DD4656,color:#343A4A

    JSON["animo.json"]:::normal
    SCHEMA["Schema: type, structure, range, pattern"]:::normal
    V1{"Validator, stage 1: the raw JSON. Any error?"}:::normal
    COMPOSE["Composer.Compose"]:::normal
    V2{"Validator, stage 2: the composed graph. Any error?"}:::normal
    BAD["yes: the engine does not take the file"]:::no
    GOOD["no: the engine takes the file"]:::yes

    JSON --> SCHEMA --> V1
    V1 -->|yes| BAD
    V1 -->|no| COMPOSE --> V2
    V2 -->|yes| BAD
    V2 -->|no| GOOD
```

Some rules are a Warning, not an Error. A Warning is for review, and it does
not stop the file. The full list is in the spec (section 13). Four sample
personas live under `examples/`:

| No. | Sample | Style |
| --- | --- | --- |
| 1 | `goblin_scout.json` | a monster; more than one kind (`goblin` + `scout`) |
| 2 | `tanukichi.json` | an NPC who runs a small store; one Need for each of the five stages |
| 3 | `shiori.json` | a quiet heroine; its own Needs (`insecurity`, `longing`, `expression`) |
| 4 | `poc_pair.json` | a pair of characters, for the proof of concept with a real game |

---

## The tools beside the engine

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
flowchart TB
    classDef normal fill:#EEF0F4,stroke:#343A4A,color:#343A4A

    ENGINE["Engine"]:::normal
    RUNNER["ScenarioRunner<br/>runs a scenario and gives a TraceResult"]:::normal
    MONITOR["Monitor<br/>watches a running engine live, and lets a person change it"]:::normal
    TESTS["EditModeTests<br/>plain C#, driven by MiniUnity"]:::normal

    ENGINE --> RUNNER
    ENGINE --> MONITOR
    ENGINE --> TESTS
```

`Animo.Core` and `Animo.Model` are fit for a test in **plain C# alone**. The
`Animo.Tests.MiniUnity` test frame gives Unity-shaped stand-ins
(`MockGameObject`, `MockMonoBehaviour`, `MockBus`, `MockTime`, `MockScene`),
so a test can drive `Awake → Update → OnDestroy` straight from a `dotnet
test` run. Its own 5 tests must pass before any test built on it can be
trusted.

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
sequenceDiagram
    participant Test as NUnit test
    participant Scene as MockScene
    participant Obj as MockGameObject
    participant Comp as Agent under test
    participant Bus as MockBus

    Test->>Scene: Tick(delta_time)
    Scene->>Obj: Update()
    Obj->>Comp: Update()
    Comp-->>Bus: Publish(signal_id)
    Test->>Bus: Assert the published signals
```

---

## What it does

+ **Driven only by a need.** Every act rises from an inner need, never from a
  small program.
+ **Maslow, holding needs back, on its own.** A low-tier need holds a
  high-tier one back.
+ **A cascade, much like CSS.** The `kind_ids` array gives more than one line
  of descent, with a merge that always gives the same, one answer.
+ **Built for the hot path.** No search by name, no waste of memory, values
  kept in an indexed `float[]`.
+ **LLM-first.** Its own JSON schema is made to be edited by an LLM.
+ **A Behavior Lock, in its own API.** It keeps an animation's own state in
  step with a decision.
+ **A word back from failure.** An agent fails, learns from it, and switches.
+ **Commitment, that holds steady.** It holds off chattering, with no decay
  over time at all.
+ **The engine is free of Unity.** `Animo.Core` and `Animo.Model` can be
  tested in plain C# alone.

---

## Where to read next

+ [`ROADMAP.md`](ROADMAP.md): the phases
+ [`TASKLIST.md`](TASKLIST.md): the open work
+ [`HANDOFF.md`](HANDOFF.md): where things stand now
+ [`CHANGELOG.md`](CHANGELOG.md): the release notes
+ [`docs/animo_spec.md`](docs/animo_spec.md): the reference spec
+ [`docs/adapter_spec.md`](docs/adapter_spec.md): how Animo talks with Germio
+ [`docs/live_monitor_spec.md`](docs/live_monitor_spec.md): the live monitor
+ [`docs/benchmarks_v0.3.0.md`](docs/benchmarks_v0.3.0.md): how the zero-GC claim was measured
+ [`docs/animo_development_log.md`](docs/animo_development_log.md): the record of the hard review

---

## License

The MIT License. See [LICENSE](LICENSE).

Copyright (c) STUDIO MeowToon. All rights held.

## Author

**h.adachi** ([STUDIO MeowToon](https://github.com/hiroxpepe))

## See also

+ [Germio](https://github.com/hiroxpepe/germio): the game's own logic (**WHAT**)
+ [Briko](https://github.com/hiroxpepe/briko): the building of a level (**WHERE**)
+ **Animo**: an agent's own, inner drive (**WHY**), you are here
+ [Modio](https://github.com/hiroxpepe/modio): the carrying out of a deed (**HOW**)
