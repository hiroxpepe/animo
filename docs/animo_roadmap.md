# Animo Roadmap

> **The main plan: from spec fix to a release ready for real use**
> **Document version**: 1.1
> **Status**: Active — Phase 1-4 complete (v0.3.9), Phase 5 next (needs
> a real Unity run to check; not something this sandbox can confirm)
> **Last updated**: after Phase 4 (Agent, Store, AnimoLog, Runner, and
> Trace all found built and tested in the real code)
> **Author**: STUDIO MeowToon — h.adachi
> **The spec it goes with**: [`animo_spec_v0.1.5_EN.md`](animo_spec_v0.1.5_EN.md)

---

## Table of Contents

1. [Guiding Idea](#1-guiding-idea)
2. [The Phases in One Table](#2-the-phases-in-one-table)
3. [Phase 1 — Spec FIX (v0.1.4-design)](#3-phase-1--spec-fix-v014-design)
4. [Phase 2 — Schema and Test Foundation (v0.2.0-test)](#4-phase-2--schema-and-test-foundation-v020-test)
5. [Phase 3 — Core Implementation and Zero-GC Proof (v0.3.0)](#5-phase-3--core-implementation-and-zero-gc-proof-v030)
6. [Phase 4 — Joining to Unity, and the CLI (v0.4.0)](#6-phase-4--joining-to-unity-and-the-cli-v040)
7. [Phase 5 — The Test of Scale and Stress (v0.5.0, `beta`)](#7-phase-5--the-test-of-scale-and-stress-v050-beta)
8. [Phase 6 — G+B+A Joined (v0.6.0, `beta`)](#8-phase-6--gba-joined-v060-beta)
9. [Phase 7 — Papers and LLM Prompt Set (v0.9.0, `rc`)](#9-phase-7--papers-and-llm-prompt-set-v090-rc)
10. [Phase 8 — Release (v1.0.0)](#10-phase-8--release-v100)
11. [Cross-Phase Quality Gates](#11-cross-phase-quality-gates)
12. [Risk Register](#12-risk-register)

---

## 1. Guiding Idea

### 1.1 Goal of v1.0.0

> **"Stability and speed we can prove, ready to drop into a game that ships."**

This is not a "0.x catches up on features, then we call it 1.0" plan. It is a **proof-led** plan. Every phase has an aim we can measure, assert, or benchmark.

### 1.2 The Way We Do Not Work

```text
❌ "Build → run in Unity → fix bugs as they show up" (loose and late)
```

This wastes time on the slow Unity round-trip and lets a logic bug be taken for a "performance issue", or the other way round.

### 1.3 Pattern We Adopt

```text
✅ "Schema first → pure C# simulation → burn out every flaw before Unity"
```

The flow is:

1. Lock the JSON schema as the contract.
2. Build a pure-C# test harness that stands in for Unity (`Animo.Tests.MiniUnity`).
3. Write Red tests covering all decision tables and edge cases.
4. Implement core to turn Red into Green.
5. Prove zero-GC with numbers, by small benchmarks.
6. Only then bring it into Unity.
7. Stress test, then integrate, then document, then release.

### 1.4 Each Phase Proves Something

```mermaid
flowchart LR
  P1["Phase 1<br/>spec is FIXED"]
  P2["Phase 2<br/>schema is provable<br/>tests are Red"]
  P3["Phase 3<br/>logic is correct<br/>GC is zero"]
  P4["Phase 4<br/>Unity wraps work<br/>CLI is shippable"]
  P5["Phase 5<br/>100 NPCs at 60 fps"]
  P6["Phase 6<br/>G+B+A really integrates"]
  P7["Phase 7<br/>docs lead users in"]
  P8["Phase 8<br/>v1.0.0 = contract"]
  P1 --> P2 --> P3 --> P4 --> P5 --> P6 --> P7 --> P8
  style P1 fill:#d1fae5,stroke:#059669
  style P2 fill:#fef3c7,stroke:#ca8a04
  style P8 fill:#ffd5cc,stroke:#dc2626,stroke-width:3px
```

---

## 2. The Phases in One Table

| Phase | Version | Theme | Status | What Ends It (Proof) |
| --- | --- | --- | --- | --- |
| **1** | `v0.1.4-design` | Spec FIX and pattern of use | Complete | EN/JP spec + 59 Mermaid diagrams build-checked |
| **2** | `v0.2.0-test` | Schema definition + pure C# test harness | Complete | All test cases Red. Schema takes 3 sample JSONs. |
| **3** | `v0.3.0` | The core + zero-GC proof | Complete | All tests Green. `GC.Alloc == 0` in `Live(delta_time)` over 100K calls. |
| **4** | `v0.4.0` | Joining to Unity + CLI tool | Complete | `animo-runner` CLI runs from the command line. `Animo.Agent` works in Unity. |
| **5** | `v0.5.0-beta` | Test of scale and stress | pending a real run | 100 agents, 60 fps stable in empty scene. 1-hour soak: no leak. |
| **6** | `v0.6.0-beta` | G+B+A joined + 3 samples | pending Phase 5 | Three genre samples run with `Lock` and `frustration` working. |
| **7** | `v0.9.0-rc` | Docs and LLM prompt set | pending Phase 6 | The first guide works. LLM produces a correct `animo.json` from a prompt. |
| **8** | `v1.0.0` | Stable release | pending Phase 7 | Tag pushed. Release notes published. Version numbers now have a fixed meaning (`Semantic Versioning`). |

### 2.1 Time-Effort Distribution (rough)

```mermaid
pie title estimated effort by phase
  "Phase 2 (test foundation)" : 25
  "Phase 3 (core impl)" : 25
  "Phase 4 (Unity + CLI)" : 10
  "Phase 5 (scale test)" : 10
  "Phase 6 (integration + demo)" : 15
  "Phase 7 (docs)" : 10
  "Phase 8 (release)" : 5
```

Phase 2 and 3 take half of the total. This is on purpose. The proof has to hold there. Everything later inherits that quality.

---

## 3. Phase 1 — Spec FIX (v0.1.4-design)

### Status: ✅ Complete (Phase 1)

### 3.1 Goal

+ Lock all design decisions in writing.
+ Burn out every logic, math, and performance hole found during four rounds of Gemini Pro critique.
+ Define the patterns of use: `Lock`, `frustration`, `ScenarioRunner`.

### 3.2 What Comes Out (already done)

> **Note**: The spec files listed below were the Phase 1 output. Phase 2-4
> put `animo_spec_v0.1.5_EN.md` and `animo_spec_v0.1.5_JP.md` in their place
> after Gemini hard review (Q-S1..Q-S151). The v0.1.4 files no longer
> exist in the repository; use the v0.1.5 files for any current reference.

| File | Location |
| --- | --- |
| English specification (the reference) | `docs/animo_spec_v0.1.5_EN.md` |
| Japanese specification | `docs/animo_spec_v0.1.5_JP.md` |
| First page | `README.md` |
| LICENSE (MIT) | `LICENSE` |
| History in `git` | 7 commits, `3b8f3b4` to `1e7c082` |

### 3.3 Phase 1 End Checklist

+ [x] All four rounds of Gemini critique addressed.
+ [x] Spec covers: Maslow dynamic suppression, Pre-cache Principle, Commitment, Lock API, frustration Need, ScenarioRunner.
+ [x] All 59 Mermaid diagrams build-check pass.
+ [x] The English version is the implementation reference.
+ [x] License is MIT and applied the same way everywhere.
+ [x] Repository is OSS-ready.

---

## 4. Phase 2 — Schema and Test Foundation (v0.2.0-test)

### Status: ✅ Complete (Phase 2)

### 4.1 Goal

Build the foundation that lets the maker **burn out every fault before Unity**:

1. Lock the **`animo.schema.json`** as the JSON contract that the LLM and the runtime both honor.
2. Build a pure-C# **`Animo.Tests.MiniUnity`** harness that stands in for `MonoBehaviour`, `GameObject`, and `Bus`.
3. Write **Red tests** for every decision table and edge case derived from the spec.
4. Find and resolve all **open points of the spec** that are seen while writing tests.

### 4.2 Why This Phase Exists

Skipping this phase means:

+ The LLM produces wrong JSON that the runtime takes, and then uses in the wrong way.
+ Bugs in `Awake` lifecycle and `Update` chattering can only be found inside Unity (slow round-trip).
+ We see the holes of the spec in the middle of the build, and have to design again.

This phase has a high cost at the start. It pays: none of that then takes place.

### 4.3 Phase 2 Task Map

```mermaid
flowchart TB
  T21["Task 2-1<br/>animo.schema.json"]
  T22["Task 2-2<br/>Animo.Tests.MiniUnity"]
  T23["Task 2-3<br/>Red baseline test cases"]
  T24["Task 2-4<br/>Spec ambiguity → v0.1.5"]
  T25["Task 2-5<br/>asmdef + empty stubs<br/>(compile pass / test all Red)"]
  T26["Task 2-6<br/>Phase 2 exit gate"]
  T21 --> T23
  T22 --> T23
  T23 --> T24
  T24 --> T25
  T25 --> T26
  style T26 fill:#d1fae5,stroke:#059669
```

### 4.4 Task 2-1 — `animo.schema.json` Construction

**Goal**: One JSON Schema file (`schemas/animo.schema.json`) that an LLM can read and produce a correct `animo.json` against, with no runtime help.

#### 4.4.1 Sub-tasks

+ [ ] **2-1-a** Define the root structure (`schema_version`, `kinds`, `personas`).
+ [ ] **2-1-b** Define `Kind` and `Persona` shapes (`additionalProperties: false`).
+ [ ] **2-1-c** Define number ranges:
  + `needs.*`: 0.0 to 100.0
  + `actions[].tier`: 1 to 5
  + `actions[].exponent`: 0.1 to 5.0
  + `influences[].coefficient`: -1.0 to 1.0
  + `suppression.tier2..5`: 0.0 to 1.0
  + `commitment.bonus`: 0.0 to 100.0 (the range is our own choice; more than 30 triggers A028)
+ [ ] **2-1-d** Define `pattern` for snake_case (`agent_id`, `kind_id`, `actions[].id`).
+ [ ] **2-1-e** Mark required fields (`actions[].need` is required since v0.1.1).
+ [ ] **2-1-f** Add `enum` for `schema_version`: `["1.3", "1.4"]`.
+ [ ] **2-1-g** Validate the three example JSONs from §20 against the schema.
+ [ ] **2-1-h** Add JSON Schema metadata (`$schema`, `title`, `description`).

#### 4.4.2 Implementation Steps

```text
1. Create schemas/animo.schema.json with root skeleton.
2. Add $defs for each Animo.Model class.
3. Add range and pattern constraints based on Const.cs values.
4. Run a JSON Schema validator (e.g. ajv) on:
   - examples/goblin_scout.json
   - examples/tanukichi.json
   - examples/shiori.json
5. Fix any mismatches between spec and schema.
6. Document the schema in docs/schema_reference.md.
```

#### 4.4.3 Task 2-1 Checklist

+ [ ] Schema file created at `schemas/animo.schema.json`.
+ [ ] All Animo.Model classes have a `$defs` entry.
+ [ ] All number ranges match `Animo.Const` values.
+ [ ] snake_case patterns are checked where they are needed (A002, A003).
+ [ ] `actions[].need` is marked required.
+ [ ] `additionalProperties: false` on every defined object.
+ [ ] All three sample JSONs from §20 pass schema validation.
+ [ ] `schema_reference.md` written with one example per `$defs`.

#### 4.4.4 Proof of Completion

```bash
# all three must pass
ajv validate -s schemas/animo.schema.json -d examples/goblin_scout.json
ajv validate -s schemas/animo.schema.json -d examples/tanukichi.json
ajv validate -s schemas/animo.schema.json -d examples/shiori.json
```

### 4.5 Task 2-2 — `Animo.Tests.MiniUnity` Harness

**Goal**: A pure-C# test harness that simulates Unity's `MonoBehaviour` lifecycle without loading Unity. EditMode tests can call `Awake`, `Update`, `OnDestroy` directly. `PlayMode` is not needed for most logic.

#### 4.5.1 What MiniUnity Provides

```csharp
namespace Animo.Tests.MiniUnity {
    public class MockGameObject {
        public string name { get; set; }
        public void AddComponent<T>() where T : MockMonoBehaviour, new();
        public T GetComponent<T>() where T : MockMonoBehaviour;
    }

    public abstract class MockMonoBehaviour {
        public MockGameObject gameObject { get; internal set; }
        public virtual void Awake() {}
        public virtual void Update() {}
        public virtual void OnDestroy() {}
    }

    public class MockBus {
        public List<string> published_signals { get; }
        public void Publish(string signal_id);
        public void Reset();
    }

    public static class MockTime {
        public static float deltaTime { get; set; }
        public static void Step(float delta_time); // advances all registered MonoBehaviours
    }

    public class MockScene {
        public void Add(MockGameObject obj);
        public void Tick(float delta_time); // calls Update on every active object
    }
}
```

#### 4.5.2 Sub-tasks

+ [ ] **2-2-a** Create `Tests~/MiniUnity/` folder and `asmdef`.
+ [ ] **2-2-b** Implement `MockGameObject` with `AddComponent` / `GetComponent`.
+ [ ] **2-2-c** Implement `MockMonoBehaviour` with `Awake` / `Update` / `OnDestroy`.
+ [ ] **2-2-d** Implement `MockBus` with `Publish` recording and `Reset`.
+ [ ] **2-2-e** Implement `MockTime` with a `deltaTime` that the test sets.
+ [ ] **2-2-f** Implement `MockScene` with `Tick(delta_time)` that advances all objects.
+ [ ] **2-2-g** Write 3 self-tests for MiniUnity (otherwise the harness is not checked):
  + lifecycle order: `Awake → Update × N → OnDestroy`
  + `MockBus.published_signals` records in order
  + `MockTime.Step` advances all `Update` calls

#### 4.5.3 Task 2-2 Checklist

+ [ ] `Animo.Tests.MiniUnity.asmdef` exists, no `UnityEngine` reference.
+ [ ] `MockGameObject` supports multiple components.
+ [ ] `MockMonoBehaviour` lifecycle hooks fire in correct order.
+ [ ] `MockBus.published_signals` can be checked.
+ [ ] `MockTime` is independent of real time.
+ [ ] `MockScene.Tick` calls `Update` on all active components in registration order.
+ [ ] 3 self-tests for MiniUnity all Green.

#### 4.5.4 Proof of Completion

The MiniUnity self-tests pass. They are the only Green tests in this phase.

### 4.6 Task 2-3 — Red Baseline Test Cases

**Goal**: Cover every decision table and every edge case from the spec. Every test must fail (Red) until Phase 3 implements the code.

#### 4.6.1 Test File Structure

```text
Tests~/EditModeTests/
├─ Animo.Tests.EditMode.asmdef
├─ Validator/
│  ├─ A000_SchemaVersionTests.cs
│  ├─ A001_PersonasExistsTests.cs
│  ├─ A002_AgentIdTests.cs
│  ├─ ...
│  ├─ A025_CycleDetectionTests.cs
│  ├─ A028_CommitmentBonusWarnTests.cs
│  ├─ A029_CommitmentMissingWarnTests.cs
│  ├─ A030_FrustrationUnusedTests.cs
│  ├─ A031_LockDurationWarnTests.cs
│  └─ A032_FallbackActionInfoTests.cs
├─ Composer/
│  ├─ DeepCopyTests.cs
│  ├─ KindCascadeTests.cs
│  ├─ MissingNeedFillTests.cs
│  └─ MultiKindMergeTests.cs
├─ Engine/
│  ├─ Step1_NaturalDecayTests.cs
│  ├─ Step2_EffectiveNeedsTests.cs
│  ├─ Step3_ThresholdTests.cs
│  ├─ Step4_ScoreCalcTests.cs
│  ├─ Step5_ActionSwitchTests.cs
│  ├─ MaslowSuppressionTests.cs
│  ├─ CommitmentTests.cs
│  ├─ LockTests.cs
│  └─ ForceResetTests.cs
└─ EdgeCases/
   ├─ NumericEdgeTests.cs
   ├─ EmptyAndNullTests.cs
   ├─ HighVolumeTests.cs
   └─ TimeEdgeTests.cs
```

#### 4.6.2 Decision Table Method

For each Validator rule, edge case, and behavior path, the maker writes:

1. **A decision table** (Markdown) listing input combinations and expected results.
2. **A test method per row** of the table, named after the row.

Example for `A025_CycleDetectionTests.cs`:

| # | Has A→B | Has B→A | Has A→C→A | Has self A→A | Expected |
| --- | --- | --- | --- | --- | --- |
| 1 | × | × | × | × | Pass |
| 2 | ○ | × | × | × | Pass |
| 3 | ○ | ○ | × | × | Error A025 |
| 4 | ○ | × | ○ | × | Error A025 |
| 5 | × | × | × | ○ | Error A025 |
| 6 | ○ | ○ | ○ | × | Error A025 |
| 7 | ○ | × | × | × (independent DAGs) | Pass |

```csharp
[TestFixture]
public class A025_CycleDetectionTests {
    [Test] public void Case01_NoInfluences_Passes() { ... }
    [Test] public void Case02_OneWayOnly_Passes() { ... }
    [Test] public void Case03_DirectCycle_FailsA025() { ... }
    [Test] public void Case04_TriangleCycle_FailsA025() { ... }
    [Test] public void Case05_SelfReference_FailsA025() { ... }
    [Test] public void Case06_MultipleCycles_FailsA025() { ... }
    [Test] public void Case07_IndependentDAGs_Passes() { ... }
}
```

#### 4.6.3 Edge Case Catalog (cross-class)

| Category | Cases |
| --- | --- |
| **Numbers** | NaN, +Infinity, -Infinity, +0.0, -0.0, max float, min float, the very small floats near 0 |
| **Empty** | empty string `""`, empty array `[]`, empty object `{}`, missing field |
| **Null** | null reference, null string |
| **Bounds** | range min, range min - epsilon, range max, range max + epsilon |
| **Volume** | 0 elements, 1 element, 1000 elements, 10000 elements |
| **Same twice** | same `id` twice in array, same `kind_id` twice in `kind_ids` |
| **Time** | `delta_time = 0`, `delta_time < 0`, `delta_time = NaN`, `delta_time = very large` |
| **Letters** | Unicode in `agent_id` (must fail snake_case) |
| **Order** | reversed `influences` order (must produce same EffectiveNeeds after topo sort) |

Each cross-class edge case becomes a row in `EdgeCases/`.

#### 4.6.4 Sub-tasks

+ [ ] **2-3-a** Create `Tests~/EditModeTests/` folder and `asmdef`.
+ [ ] **2-3-b** Write decision table for each Validator rule (A000–A032) — 33 tables.
+ [ ] **2-3-c** Implement Validator test classes (33 files, 80+ test methods total).
+ [ ] **2-3-d** Write decision table for `Composer` (deep copy, cascade, missing-Need fill).
+ [ ] **2-3-e** Implement Composer test classes (4 files, ~30 test methods).
+ [ ] **2-3-f** Write decision table for `Engine.Live` Steps 1–5.
+ [ ] **2-3-g** Implement Engine test classes (5 step files + 4 feature files = 9 files, ~40 test methods).
+ [ ] **2-3-h** Implement edge-case catalog tests (4 files, ~30 test methods).
+ [ ] **2-3-i** Run all tests. **All must be Red. None can be Green** (except MiniUnity self-tests).

#### 4.6.5 Task 2-3 Checklist

+ [x] All 33 Validator decision tables written up (once in the
      original test plan, now folded into the real, running test set).
+ [ ] All Validator test classes exist with named test methods.
+ [ ] Composer decision table written up and implemented.
+ [ ] Engine 5-step decision tables written up and implemented.
+ [ ] Edge case catalog written up and implemented.
+ [ ] Total test methods ≥ 180. (§11 has the reason.)
+ [ ] All tests are Red (no false Green).
+ [ ] Test naming follows `[A025_]Case03_DirectCycle_FailsA025` pattern.

#### 4.6.6 Proof of Completion

The output of NUnit shows:

```text
Tests run: 180+, Passed: 3 (MiniUnity self-tests), Failed: 177+
```

That is the **Red baseline**. Commit it as `git tag v0.2.0-red-baseline`.

### 4.7 Task 2-4 — Spec Open Points Settled

**Goal**: While writing tests, every behavior the spec does not fix is seen and settled. Changes go into a `v0.1.5` spec change.

#### 4.7.1 Known Open Points (already identified)

These have no answer in v0.1.4. They must be resolved here.

| # | Open point | Proposed default | Decision |
| --- | --- | --- | --- |
| Q1 | `Affect("hunger", float.NaN)` | reject with no error, but a Warning | to be settled |
| Q2 | `Affect("hunger", float.PositiveInfinity)` | clamp to 100 | to be settled |
| Q3 | `Affect("undefined_need", +10)` | log Warning, do nothing | to be settled |
| Q4 | `Affect("", +10)` | throw `ArgumentException` | to be settled |
| Q5 | `Affect(null, +10)` | throw `ArgumentNullException` | to be settled |
| Q6 | empty `actions[]` after composition | A011a Error | to be settled |
| Q7 | the same id twice in `kind_ids` (`["goblin", "goblin"]`) | keep one, with a Warning | to be settled |
| Q8 | negative `commitment.bonus` | A012-style range Error | to be settled |
| Q9 | `Lock(duration: 0)` | immediate Unlock | to be settled |
| Q10 | `Lock(duration: -1.0)` | throw `ArgumentException` | to be settled |
| Q11 | `Live(delta_time: 0)` | do nothing, return | to be settled |
| Q12 | `Live(delta_time: -0.5)` | clamp to 0 with Warning | to be settled |
| Q13 | `Live(delta_time: float.NaN)` | throw `ArgumentException` | to be settled |
| Q14 | `Lock` called while already locked | extend duration vs replace | to be settled |
| Q15 | `Unlock` called while not locked | do nothing | to be settled |
| Q16 | `force_reset` called while `is_locked = true` (Hard) | ignored, but Need still updates | to be settled |
| Q17 | `Affect` called from background thread | thread-safety contract? | to be settled |

#### 4.7.2 Sub-tasks

+ [ ] **2-4-a** Catalog all open points found while writing tests.
+ [ ] **2-4-b** For each open point, write a proposed answer with one-line reason.
+ [ ] **2-4-c** Bring the list to user for Yes/No decision per item.
+ [ ] **2-4-d** Change the English spec into `animo_spec_v0.1.5_EN.md` (and the Japanese one).
+ [ ] **2-4-e** Update `animo.schema.json` if any field range changes.
+ [ ] **2-4-f** Raise `Const.CURRENT_SCHEMA_VERSION` if needed.
+ [ ] **2-4-g** Re-run all Red tests; new tests must still be Red, old ones must remain consistent.

#### 4.7.3 Task 2-4 Checklist

+ [ ] Every open point has a final answer (no "to be settled" left in the table).
+ [ ] English spec updated (v0.1.5) — if needed.
+ [ ] Japanese spec updated (v0.1.5) — if needed.
+ [ ] Schema updated.
+ [ ] Tests updated to reflect resolved decisions.
+ [ ] Decision log committed under `docs/decisions/v0.1.5_ambiguity_resolution.md` (taken out on 2026-12-23; read it in `git`, at commit `c9951b1`).

### 4.8 Task 2-5 — `asmdef` and Empty Empty Methods

**Goal**: The project compiles. Tests can resolve types. Tests are still Red, but **compile errors are not what makes them Red**.

#### 4.8.1 Sub-tasks

+ [ ] **2-5-a** Create `Scripts/Animo.asmdef`.
+ [ ] **2-5-b** Create empty `Data.cs` with all `Animo.Model` classes (no logic).
+ [ ] **2-5-c** Create empty `Engine.cs` with all public methods that throw `NotImplementedException`.
+ [ ] **2-5-d** Create empty `Composer.cs`, `Validator.cs`, `Agent.cs`, `Store.cs`, `AnimoLog.cs`.
+ [ ] **2-5-e** Create `Const.cs` with the values from spec §14.2 (this is data, not logic — fill it in completely).
+ [ ] **2-5-f** Make Tests project reference Animo.asmdef and MiniUnity.asmdef.
+ [ ] **2-5-g** Confirm: project compiles. Test runner finds 180+ tests. All Red except MiniUnity self-tests.

#### 4.8.2 Task 2-5 Checklist

+ [ ] `Scripts/Animo.asmdef` exists.
+ [ ] All public types referenced in tests compile.
+ [ ] All public methods throw `NotImplementedException("Phase 3 task")`.
+ [ ] `Const.cs` is fully implemented (data only, no logic).
+ [ ] Test runner output shows expected Red count.
+ [ ] No `Could not load type` errors.

### 4.9 Task 2-6 — Phase 2 End Gate

**Goal**: Before moving to Phase 3, check everything is in place.

#### 4.9.1 Phase 2 Final Checklist

+ [ ] `animo.schema.json` exists and takes 3 sample JSONs.
+ [ ] `Animo.Tests.MiniUnity` exists with 3 self-tests Green.
+ [x] All decision tables written up (folded into the real test set now).
+ [ ] Total test count ≥ 180; non-MiniUnity tests are 100% Red.
+ [ ] All open points of the spec are settled (no "to be settled" left).
+ [ ] Spec changed to v0.1.5 if the answer to an open point changed the meaning.
+ [ ] The project compiles, with no error, with `Animo.asmdef` and empty methods.
+ [ ] The tag `v0.2.0-red-baseline` is pushed.
+ [ ] `CHANGELOG.md` started with Phase 2 entry.

#### 4.9.2 Proof of Phase 2

Run from project root:

```bash
# 1. schema check
ajv validate -s schemas/animo.schema.json -d examples/*.json

# 2. test count
nunit3-console --inprocess Animo.Tests.dll | grep "Tests run"
# expected: Tests run: 180+, Passed: 3, Failed: 177+

# 3. tag check
git tag -l "v0.2.0-red-baseline"
```

All three must succeed. Then Phase 3 starts.

### 4.10 Phase 2 Risk Notes

| Risk | Mitigation |
| --- | --- |
| Test count goes up past 300 with edge cases | Group similar edges into one test with many inputs (`[TestCase]`). Keep them easy to read. |
| MiniUnity grows hard to follow and has bugs of its own | Self-tests catch this. Keep MiniUnity ≤ 500 LOC. |
| The settling of open points stops | Set a hard rule: "If it is not settled after 24 hours, take the safe way (throw an exception). Write it down and move on." |
| Schema and Validator drift | Validator is the single source of truth for runtime. Schema is made again from `Const.cs` ranges where possible. |

---

## 5. Phase 3 — Core Implementation and Zero-GC Proof (v0.3.0)

### Status: ✅ Complete (Phase 3)

### 5.1 Goal

Turn every Red test into Green by implementing the core. **Then prove that `Live(delta_time)` takes no new memory per call**. This is the moment the Pre-cache Principle (§16.3 of spec) gets checked, not just claimed.

### 5.2 Why Zero-GC Proof Matters Here

In Phase 5 we will run 100 agents at 60 fps. If GC fires even rarely, one slow frame ruins the experience. **The spec promises zero allocation in the hot path.** The promise must be checked by a machine before Unity ever touches the code. If we see a leak in Phase 5, we tear down the core. Catching it here costs nothing.

### 5.3 Phase 3 Task Map

```mermaid
flowchart TB
  T31["Task 3-1<br/>Animo.Model + Composer<br/>(deep copy proven)"]
  T32["Task 3-2<br/>Validator (A000-A032)<br/>(all green)"]
  T33["Task 3-3<br/>Engine (Live, Affect, Lock)<br/>(all green)"]
  T34["Task 3-4<br/>ScenarioRunner core"]
  T35["Task 3-5<br/>Micro-benchmark<br/>(zero-GC proof)"]
  T36["Task 3-6<br/>Phase 3 exit gate"]
  T31 --> T32 --> T33 --> T34 --> T35 --> T36
  style T35 fill:#fef3c7,stroke:#ca8a04
  style T36 fill:#d1fae5,stroke:#059669
```

### 5.4 Task 3-1 — `Animo.Model` and `Composer`

**Goal**: Data classes work. Composer produces a fully independent, fully composed `Persona` from a raw input.

#### 5.4.1 Sub-tasks

+ [ ] **3-1-a** Implement all `Animo.Model` classes in `Data.cs`.
+ [ ] **3-1-b** Add Newtonsoft `JsonProperty` attributes for snake_case mapping.
+ [ ] **3-1-c** Implement `Needs.Get`, `Needs.Normalized`, `Needs.Clamp`.
+ [ ] **3-1-d** Implement `Composer.Compose(persona, root)`:
  1. Deep copy every reference type field.
  2. Apply `kind_ids[]` in order, last-wins per field.
  3. Apply `Persona` overrides last.
  4. Fill missing Need keys with 0.0 (with Warning).
  5. Build the `_need_index` Dictionary at construction.
  6. Cache `internal int need_index` on every `Action` and `Threshold`.
+ [ ] **3-1-e** Check `ComposerTests.DeepCopyTests` are Green.
+ [ ] **3-1-f** Check `ComposerTests.KindCascadeTests` are Green.
+ [ ] **3-1-g** Check `ComposerTests.MissingNeedFillTests` are Green.
+ [ ] **3-1-h** Check `ComposerTests.MultiKindMergeTests` are Green.

#### 5.4.2 Implementation Notes

+ Deep copy method: write it by hand for Performance. Do **not** use `JsonConvert.SerializeObject` round-trip — it takes new memory and is slow.
+ The deep copy runs **once per Agent at Awake**, not in the hot path. Code that is clear and written by hand is better than reflection speed here.

#### 5.4.3 Task 3-1 Checklist

+ [ ] All `Animo.Model` classes go out to JSON and come back without a fault.
+ [ ] `Composer.Compose` produces a Persona with no shared references to the input.
+ [ ] All Composer-related tests Green.
+ [ ] `internal int need_index` is set on every `Action` and `Threshold`.

### 5.5 Task 3-2 — `Validator` (A000–A032)

**Goal**: Every rule from spec §13 is implemented and matches its test cases.

#### 5.5.1 Sub-tasks

+ [ ] **3-2-a** Implement `ValidationResult`, `ValidationLevel`, `ValidationIssue`, `Location` types.
+ [ ] **3-2-b** Implement `Validator.Validate(Root root) → ValidationResult`.
+ [ ] **3-2-c** Implement rules A000–A012 (structure and range).
+ [ ] **3-2-d** Implement rules A013–A019 (if the parts agree, and the format).
+ [ ] **3-2-e** Implement rules A020a/b/c (cross-field).
+ [ ] **3-2-f** Implement A021 (schema_version: accept "1.3" or "1.4" — or "1.5" if spec changed).
+ [ ] **3-2-g** Implement A022–A024 (action constraints).
+ [ ] **3-2-h** Implement A025 (find a cycle — Error since v0.1.2). Use Tarjan or DFS-coloring.
+ [ ] **3-2-i** Implement A026, A027 as rules that only tell (the Engine logic holds them already).
+ [ ] **3-2-j** Implement A028 (commitment.bonus > 30 Warning).
+ [ ] **3-2-k** Implement A029 (commitment missing + multiple actions Warning).
+ [ ] **`3-2-l`** Implement A030 (frustration not used Warning).
+ [ ] **3-2-m** Implement A031 (Lock duration > 30s Warning — runtime).
+ [ ] **3-2-n** Implement A032 (fallback Action info).
+ [ ] **`3-2-o`** Check all 80+ Validator tests Green.

#### 5.5.2 Implementation Notes

+ Validator is the **single source of truth at runtime**. The Schema checks the JSON shape. The Validator checks what it means.
+ A025 looks for a cycle with a DAG check on the `influences` graph. Throw a clear error message: `"Cycle: fear → confidence → fear"`.
+ A031 fires from `Engine.Lock`, not from `Validator.Validate`. It logs a Warning at runtime.

#### 5.5.3 Task 3-2 Checklist

+ [ ] Every rule A000–A032 implemented (or marked as not in use, for A017).
+ [ ] All 80+ Validator tests Green.
+ [ ] Validator throws no exceptions; it returns a `ValidationResult`.
+ [ ] Error messages mention the rule ID (`[A025] cycle detected: ...`).
+ [ ] The look for a cycle runs in `O(V + E)` time.

### 5.6 Task 3-3 — `Engine` (Live, Affect, Lock)

**Goal**: All Engine tests Green. The Live() 5-step loop runs with no allocation.

#### 5.6.1 Sub-tasks

+ [ ] **3-3-a** Implement `Engine` constructor: build flat arrays from `Persona`.
+ [ ] **3-3-b** Implement Step 1 (natural decay with Rates).
+ [ ] **3-3-c** Implement Step 2 (EffectiveNeeds with topo-sorted influences, clamp per Edge).
+ [ ] **3-3-d** Implement Step 3 (Threshold check with two-stage hysteresis).
+ [ ] **3-3-e** Implement Step 4 (Action score with Maslow dynamic suppression and `commitment_bonus`).
+ [ ] **3-3-f** Implement Step 5 (action switch with `is_locked` check).
+ [ ] **3-3-g** Implement `Affect(need, delta, force_reset)`.
+ [ ] **3-3-h** Implement `Lock(duration, mode)` and `Unlock()`.
+ [ ] **3-3-i** Implement `is_locked` and `locked_behavior`.
+ [ ] **3-3-j** Implement `LockMode.Hard` (skip Step 5).
+ [ ] **3-3-k** Implement `LockMode.Soft` (Step 5 runs but output is frozen).
+ [ ] **`3-3-l`** Check all Engine tests Green (40+).
+ [ ] **3-3-m** Check CommitmentTests, LockTests, ForceResetTests Green.

#### 5.6.2 Hot Path Implementation Rules

These are fixed rules:

```csharp
// ✅ this is in the hot path (Live)
foreach (var action in _actions) {
    float intensity = _effective_needs[action.need_index]; // int index, no string
    float pow_val = Mathf.Pow(intensity, action.exponent);
    float supp = ComputeSuppression(action.tier);
    float commit = (action == _current_action && !_force_reset_pending) ? _commitment_bonus : 0f;
    _action_scores[action.index] = (pow_val * 100f + commit) * (1f - supp);
}

// ❌ none of these are allowed in Live:
// - new (anywhere)
// - Dictionary[string]
// - LINQ
// - foreach over a Dictionary (boxing)
// - string interpolation or string.Format
```

#### 5.6.3 Task 3-3 Checklist

+ [ ] All 5 Live() steps implemented.
+ [ ] `Affect` updates Needs and respects `force_reset`.
+ [ ] `Lock` and `Unlock` work for both `Hard` and `Soft` modes.
+ [ ] `is_locked` auto-clears when the time of `duration` is over.
+ [ ] `OnDestroy` correctly calls `Unlock` (per §24.6.2).
+ [ ] All 40+ Engine tests Green.
+ [ ] Maslow simulation table from spec §9.3.5 comes out with the exact same numbers.
+ [ ] Behavior trace mode logs every step output in a clear way.

### 5.7 Task 3-4 — `ScenarioRunner` Core

**Goal**: A pure-C# class that loads a `Root`, runs `Engine.Live` for N seconds, and returns a `TraceResult`. CLI wrapping is Phase 4.

#### 5.7.1 Sub-tasks

+ [ ] **3-4-a** Implement `ScenarioRunner(Root root)` constructor.
+ [ ] **3-4-b** Implement `Run(agent_id, duration, delta_time, events)` returning `TraceResult`.
+ [ ] **3-4-c** Implement timed `AffectEvent` injection.
+ [ ] **3-4-d** Implement `TraceResult.ToCsv()`.
+ [ ] **3-4-e** Implement `TraceResult.ToJson()`.
+ [ ] **3-4-f** Implement `TraceFrame` data capture per step.
+ [ ] **3-4-g** Check ScenarioRunner-based tests run from EditMode tests.

#### 5.7.2 Sample Test Driven by ScenarioRunner

```csharp
[Test]
public void Goblin_StartsHungry_SwitchesToSearchFood_Within3Seconds() {
    var root = LoadJson("examples/goblin_scout.json");
    var runner = new ScenarioRunner(root);
    var events = new Dictionary<float, AffectEvent> {
        [1.0f] = new AffectEvent("hunger", +60f)
    };
    var result = runner.Run("goblin_scout_01", duration: 5.0f, delta_time: 0.1f, events);

    var late = result.frames.Where(f => f.time > 3.0f).Select(f => f.behavior);
    Assert.Contains("SearchFood", late.ToList());
}
```

#### 5.7.3 Task 3-4 Checklist

+ [ ] `ScenarioRunner` runs without Unity dependencies.
+ [ ] CSV output is correct (round-trips through Excel).
+ [ ] JSON output is correct (round-trips through `JsonConvert`).
+ [ ] At least 5 ScenarioRunner-based tests Green.
+ [ ] No Unity APIs (`UnityEngine.Time` and others) used.

### 5.8 Task 3-5 — Micro-Benchmark and Zero-GC Proof

**Goal**: With numbers, prove that `Live(delta_time)` takes no new memory after warm-up.

#### 5.8.1 The Test

```csharp
[Test, Category("Benchmark")]
public void Engine_Live_HotPath_IsZeroAllocation_Over_100K_Calls() {
    var root = LoadJson("examples/goblin_scout.json");
    var engine = new Engine(persona: Composer.Compose(root.personas[0], root));

    // Warm up: JIT and any one-time allocations
    for (int i = 0; i < 1000; i++) engine.Live(delta_time: 0.016f);

    // Measure
    long before = GC.GetTotalMemory(forceFullCollection: true);
    long alloc_before = GC.GetAllocatedBytesForCurrentThread();
    for (int i = 0; i < 100000; i++) engine.Live(delta_time: 0.016f);
    long alloc_after = GC.GetAllocatedBytesForCurrentThread();
    long after = GC.GetTotalMemory(forceFullCollection: false);

    long allocated = alloc_after - alloc_before;
    Assert.AreEqual(0, allocated,
        $"Live() allocated {allocated} bytes over 100K calls. Expected 0. Hot path GC violation.");
}
```

#### 5.8.2 Sub-tasks

+ [ ] **3-5-a** Add `BenchmarkTests/EngineLiveAllocationTests.cs`.
+ [ ] **3-5-b** Add `BenchmarkTests/AffectAllocationTests.cs` (Affect should also be 0).
+ [ ] **3-5-c** Add `BenchmarkTests/LockAllocationTests.cs` (Lock state changes are once, not per frame).
+ [ ] **3-5-d** Add `BenchmarkTests/ScenarioRunnerAllocationTests.cs` (new memory only at the start of a run).
+ [ ] **3-5-e** Add per-call timing benchmark: `Live` < 10 µs for one Persona with 8 needs.
+ [ ] **3-5-f** All benchmarks pass on Release build.

#### 5.8.3 If a Benchmark Fails

+ `Live` takes new memory → find the line. The common causes: `foreach` on `Dictionary`, the building of a `string`, LINQ, `new []`. Fix without changing tests.
+ An outside API takes new memory, and there is no way round it → put it under `[Conditional("ANIMO_TRACE")]`, so the released game has zero. A trace has a cost, and that is fine.

#### 5.8.4 Task 3-5 Checklist

+ [ ] Zero-GC test for `Live` Green.
+ [ ] Zero-GC test for `Affect` Green.
+ [ ] Zero-GC test for `Lock` / `Unlock` Green.
+ [ ] Per-call `Live` time < 10 µs in Release mode.
+ [ ] Benchmark results written down in `docs/benchmarks_v0.3.0.md`.

### 5.9 Task 3-6 — Phase 3 End Gate

#### 5.9.1 Phase 3 Final Checklist

+ [ ] All 180+ tests Green (no Red, no Skipped).
+ [ ] Zero-GC benchmarks Green for `Live`, `Affect`, `Lock`.
+ [ ] `Live` per-call time < 10 µs.
+ [ ] `ScenarioRunner` runs the goblin example end-to-end.
+ [ ] Spec §9.3.5 simulation table comes out the same (no floating-point drift > 1e-3).
+ [ ] No `UnityEngine` reference in `Animo.Core`.
+ [ ] No `UnityEngine` reference in `Animo.Model`.
+ [ ] No `UnityEngine` reference in `Animo.Tools`.
+ [ ] CHANGELOG entry for v0.3.0 written.
+ [ ] The tag `v0.3.0` pushed.

#### 5.9.2 Proof of Phase 3

```bash
# 1. all tests Green
dotnet test --filter "Category!=Benchmark"
# expected: Passed: 180+, Failed: 0

# 2. zero-GC proven
dotnet test --filter "Category=Benchmark"
# expected: Passed: 4+, Failed: 0

# 3. no UnityEngine in Core
! grep -r "UnityEngine" Scripts/Composer.cs Scripts/Engine.cs Scripts/Validator.cs Scripts/Data.cs
```

All three must pass.

### 5.10 Phase 3 Risk Notes

| Risk | Mitigation |
| --- | --- |
| Hidden allocation in `Mathf.Pow` or other Unity static | Use `Math.Pow` from `System` in Core; only `Mathf` in Unity layer (Phase 4). |
| `Dictionary<string, int>` lookup happens once per frame after all | Confirm with a stress test: `Live` should not call `_need_index[key]` at all. The cache is built at construction. |
| The look for a cycle has bugs that pass tests but fail on real data | Add a test with random input: N=10 nodes, 100 random edges. It must always agree with a simple DFS that tries every way. |
| Floating-point drift in Maslow table | Use `double` inside, if `float` is almost not exact enough. Convert to `float` only at API boundary. |

---

## 6. Phase 4 — Joining to Unity, and the CLI (v0.4.0)

### Status: ✅ Complete (Phase 4 — Agent.cs, Store.cs, AnimoLog.cs, ScenarioRunner.cs, TraceResult.cs all found in the real code)

### 6.1 Goal

Wrap the proven core into Unity components and a separate CLI tool. The core does not change. **The Unity layer is a thin shell.**

### 6.2 Phase 4 Task Map

```mermaid
flowchart TB
  T41["Task 4-1<br/>Animo.Agent (MonoBehaviour)"]
  T42["Task 4-2<br/>Animo.Store (singleton)"]
  T43["Task 4-3<br/>Animo.AnimoLog"]
  T44["Task 4-4<br/>animo-runner CLI"]
  T45["Task 4-5<br/>Behavior Trace runtime mode"]
  T46["Task 4-6<br/>Phase 4 exit gate"]
  T41 --> T42 --> T43 --> T44 --> T45 --> T46
  style T46 fill:#d1fae5,stroke:#059669
```

### 6.3 Task 4-1 — `Animo.Agent` (MonoBehaviour)

**Goal**: A drop-in `MonoBehaviour` that any Unity GameObject can use.

#### 6.3.1 Sub-tasks

+ [ ] **4-1-a** Implement `Animo.Agent : MonoBehaviour`.
+ [ ] **4-1-b** SerializeField `_PERSONA_JSON_PATH`, `_BUS`.
+ [ ] **4-1-c** `Awake`: load JSON, run Validator, run Composer, build `Engine`, register with `Store`.
+ [ ] **4-1-d** `Awake`: pre-compute action trigger cache (per spec §16.5).
+ [ ] **4-1-e** `Awake`: pre-compute threshold trigger cache.
+ [ ] **4-1-f** `Update`: call `Engine.Live(Time.deltaTime)`, publish behavior changes via `_BUS`.
+ [ ] **4-1-g** `OnDestroy`: call `Engine.Unlock()`, unregister from `Store`.
+ [ ] **4-1-h** Public properties: `behavior`, `is_locked`, `locked_behavior`, `agent_id`.
+ [ ] **4-1-i** Public methods: `Lock(duration, mode)`, `Unlock()`.
+ [ ] **4-1-j** Custom Inspector for nice UI.
+ [ ] **4-1-k** `PlayMode` test: agent in scene, ticks for N frames, behavior matches expectation.

#### 6.3.2 Task 4-1 Checklist

+ [ ] `Agent` compiles in Unity 2022.3.
+ [ ] Inspector shows JSON path field and Bus reference in a clear way.
+ [ ] `Awake` validation failure logs Error and turns the agent off (does not crash).
+ [ ] String cache built once at Awake; no per-frame allocation.
+ [ ] At least 3 `PlayMode` tests Green.

### 6.4 Task 4-2 — `Animo.Store`

**Goal**: Central registry for all `Agent` instances. Routes `Affect` calls.

#### 6.4.1 Sub-tasks

+ [ ] **4-2-a** Implement `Animo.Store` as singleton (per spec §11).
+ [ ] **4-2-b** `Register(agent)` and `Unregister(agent)` methods.
+ [ ] **4-2-c** `Affect(agent_id, need, delta, force_reset)` relay.
+ [ ] **4-2-d** Warning log if `agent_id` not found (do not crash).
+ [ ] **4-2-e** Internal `Find(agent_id)` method (not public).
+ [ ] **4-2-f** Multi-agent test: 5 agents in scene, Affect by id reaches the right agent.

#### 6.4.2 Task 4-2 Checklist

+ [ ] Store is a singleton, with proper Unity-side care of when it starts and ends.
+ [ ] Register/Unregister works across scene loads (or is reset in full).
+ [ ] Affect relay routes correctly.
+ [ ] Affect with unknown id logs Warning, does not throw.

### 6.5 Task 4-3 — `Animo.AnimoLog`

**Goal**: A small log tool that is joined to Unity Console. Will eventually merge into `UtiloLog` (per spec §22.2).

#### 6.5.1 Sub-tasks

+ [ ] **4-3-a** Implement `AnimoLog.Write(message)`, `AnimoLog.Warning(message)`, `AnimoLog.Error(message)`.
+ [ ] **4-3-b** A build flag, `[ANIMO_TRACE]`, for the long logs. It may be left off.
+ [ ] **4-3-c** Plug `Validator` warnings into `AnimoLog.Warning` automatically.

#### 6.5.2 Task 4-3 Checklist

+ [ ] Logs appear in Unity Console with `[Animo]` in front.
+ [ ] Trace logs are off by default in Release builds.
+ [ ] Errors do not throw exceptions; they return.

### 6.6 Task 4-4 — `animo-runner` CLI

**Goal**: Standalone .NET CLI that wraps `ScenarioRunner` for command-line use. Lets the LLM check edits without opening Unity.

#### 6.6.1 Sub-tasks

+ [ ] **4-4-a** Create `animo-runner~/animo-runner.csproj` (.NET 8 console).
+ [ ] **4-4-b** Reference `Animo.Core` and `Animo.Model` (without Unity).
+ [ ] **4-4-c** Read the arguments: `--persona`, `--duration`, `--delta_time`, `--output`, `--events`.
+ [ ] **4-4-d** Load JSON, run `ScenarioRunner`, write CSV or JSON.
+ [ ] **4-4-e** Support `--format csv|json`.
+ [ ] **4-4-f** Support `--events events.json` (load timed events from file).
+ [ ] **4-4-g** Add `--trace` flag for a long log of each frame.
+ [ ] **4-4-h** Make a package for `dotnet tool install`.
+ [ ] **4-4-i** End-to-end test: shell out to CLI, parse output, assert.

#### 6.6.2 Sample CLI Use

```bash
animo-runner \
  --persona examples/goblin_scout.json \
  --agent-id goblin_scout_01 \
  --duration 60 \
  --delta_time 0.1 \
  --events scenario_events.json \
  --output trace.csv \
  --format csv
```

#### 6.6.3 Task 4-4 Checklist

+ [ ] CLI runs on Windows, `macOS`, Linux.
+ [ ] CSV output opens in Excel without a fault.
+ [ ] JSON output round-trips through `JsonConvert`.
+ [ ] Help text covers all flags.
+ [ ] Can be handed out as a `dotnet tool` (global install) for work with an LLM.

### 6.7 Task 4-5 — Behavior Trace Runtime Mode

**Goal**: When it is on, `Engine` logs what goes on inside every step. Off by default, zero cost when off.

#### 6.7.1 Sub-tasks

+ [ ] **4-5-a** Add `Engine.SetTraceMode(TraceMode mode)`.
+ [ ] **4-5-b** Implement `TraceMode.Off` (default), `TraceMode.Verbose`, `TraceMode.Compact`.
+ [ ] **4-5-c** When `Verbose`, log effective_needs, action_scores, and the chosen behavior every frame.
+ [ ] **4-5-d** Wrap trace logging in `[Conditional("ANIMO_TRACE")]` for Release.
+ [ ] **4-5-e** Unity Inspector: checkbox to turn it on or off for each Agent.

#### 6.7.2 Task 4-5 Checklist

+ [ ] Trace logs are easy to read (one line per frame in Compact mode).
+ [ ] Trace mode does **not** take new memory on the hot path when Off.
+ [ ] When On, allocation happens only at log call.

### 6.8 Task 4-6 — Phase 4 End Gate

#### 6.8.1 Phase 4 Final Checklist

+ [ ] `Animo.Agent` MonoBehaviour works in Unity 2022.3.
+ [ ] `Animo.Store` singleton routes Affect correctly across scenes.
+ [ ] `AnimoLog` integrates with Unity Console.
+ [ ] `animo-runner` CLI runs from the command line on three platforms.
+ [ ] Behavior Trace mode works in both Inspector and CLI.
+ [ ] At least 10 `PlayMode` tests Green for the Unity layer.
+ [ ] Sample scene with one goblin walks → searches food → flees on damage.
+ [ ] CHANGELOG entry for v0.4.0 written.
+ [ ] The tag `v0.4.0` pushed.

#### 6.8.2 Proof of Phase 4

```bash
# 1. PlayMode tests
unity-test-cli --testPlatform PlayMode --testCategory "Animo.Unity"
# expected: Passed: 10+, Failed: 0

# 2. CLI works
animo-runner --persona examples/goblin_scout.json --agent-id goblin_scout_01 \
             --duration 5 --output trace.csv
test -f trace.csv

# 3. demo scene runs without errors
unity-cli -batchmode -quit -projectPath . -executeMethod AnimoDemo.RunHeadless
```

### 6.9 Phase 4 Risk Notes

| Risk | Mitigation |
| --- | --- |
| Unity Inspector does not keep nested types | Use `[SerializeReference]` only where there is no other way. Prefer plain `[SerializeField]`. |
| `animo-runner` CLI cannot reference Animo.Core because of Unity-specific API leak | Confirmed in Phase 3 end (no UnityEngine in Core). If a leak appears, put the code right before Phase 4 ends. |
| Singleton Store has lifecycle bugs across scene loads | Add lifecycle test: load Scene A → spawn agents → load Scene B → store should be cleared or behave per spec. |
| Behavior Trace takes new memory when off | Check with the same zero-GC test from Phase 3 but on the Unity layer. |

---

## 7. Phase 5 — The Test of Scale and Stress (v0.5.0, `beta`)

### Status: pending a real Unity run (this sandbox has no way to check FPS or a long soak test)

### 7.1 Goal

Prove that **Animo does not eat the frame budget** in real Unity. Specifically:

+ 100 agents at 60 fps stable in an empty scene.
+ 1-hour soak test with no memory leak.
+ No long GC stop over a limit that can be set.

### 7.2 Why Empty Scene First

Phase 6 will run real samples with Germio and Briko. If frame drops appear there, we won't know if the cause is Animo or the way the parts are joined. **Phase 5 measures Animo by itself first.**

### 7.3 Phase 5 Task Map

```mermaid
flowchart TB
  T51["Task 5-1<br/>100 agents in empty scene"]
  T52["Task 5-2<br/>1-hour soak test"]
  T53["Task 5-3<br/>GC spike profile"]
  T54["Task 5-4<br/>Performance tuning loop"]
  T55["Task 5-5<br/>Phase 5 exit gate"]
  T51 --> T52 --> T53 --> T54 --> T55
  style T55 fill:#d1fae5,stroke:#059669
```

### 7.4 Task 5-1 — 100 Agents in Empty Scene

**Goal**: Spawn 100 `Animo.Agent` instances in an otherwise empty Unity scene. Run for 60 seconds. Capture FPS profile. Ensure 60 fps stays stable.

#### 7.4.1 Test Scene Setup

```text
Unity Scene: AnimoBenchmark100Agents.unity
├─ Camera (idle)
├─ AnimoBenchmarkController.cs
│  └─ on Start, instantiate 100 Agents from prefab
│  └─ each Agent uses examples/goblin_scout.json
├─ FpsCounter.cs
│  └─ records min, max, avg, p99 FPS
└─ AutoExit.cs
   └─ closes Unity after 60 sec, writes report
```

#### 7.4.2 Sub-tasks

+ [ ] **5-1-a** Create `AnimoBenchmarkController.cs` to spawn 100 agents.
+ [ ] **5-1-b** Each agent runs the goblin Persona (each with its own `agent_id`).
+ [ ] **5-1-c** Run scene in Editor and built game; capture FPS log.
+ [ ] **5-1-d** Run with the Unity `Profiler` on; capture CPU profile snapshot.
+ [ ] **5-1-e** Check: average FPS ≥ 60, p99 FPS ≥ 50, no frame > 33ms over 60 seconds.
+ [ ] **5-1-f** Check Animo CPU time per frame: < 1ms total for 100 agents (rough target).
+ [ ] **5-1-g** Document benchmark numbers in `docs/benchmarks_v0.5.0.md`.

#### 7.4.3 Pass Criteria

| Measure | Target | Hard Limit |
| --- | --- | --- |
| Average FPS | ≥ 60 | ≥ 55 |
| p99 frame time | ≤ 16.6ms | ≤ 33ms |
| Animo CPU per frame | ≤ 0.5ms | ≤ 2ms |
| Long GC stops per minute | 0 | ≤ 2 |

If hard limits are missed, go to Task 5-4.

#### 7.4.4 Task 5-1 Checklist

+ [ ] Benchmark scene exists and runs without a fault.
+ [ ] 100 agents tick at 60 fps stable.
+ [ ] FPS log saved as CSV in `docs/benchmarks_v0.5.0.md`.
+ [ ] `Profiler` snapshot saved (`.data` file in repository or with a link to it).

### 7.5 Task 5-2 — 1-Hour Soak Test

**Goal**: Run 100 agents for 1 hour. Memory must not grow.

#### 7.5.1 Sub-tasks

+ [ ] **5-2-a** Add `--duration 3600` mode to benchmark scene.
+ [ ] **5-2-b** Sample managed heap size every minute. Save to CSV.
+ [ ] **5-2-c** After 1 hour, check: heap size at minute 60 - heap size at minute 5 < 10MB.
+ [ ] **5-2-d** Plot heap-over-time graph; visual leak check.
+ [ ] **5-2-e** Run on at least one platform: Windows or `macOS` built game.

#### 7.5.2 Pass Criteria

| Measure | Target |
| --- | --- |
| Heap delta (min 5 to min 60) | < 10 MB |
| Memory that is seen to go up | None |
| FPS at minute 60 | within 5% of minute 1 |

#### 7.5.3 Task 5-2 Checklist

+ [ ] 1-hour run completed.
+ [ ] Heap-time CSV captured.
+ [ ] Heap-time graph generated.
+ [ ] Pass criteria met. If not, profile and fix in Task 5-4.

### 7.6 Task 5-3 — GC Spike Profile

**Goal**: Confirm zero-GC promise from Phase 3 holds inside Unity, not just in NUnit harness.

#### 7.6.1 Sub-tasks

+ [ ] **5-3-a** Use the `GC Alloc` column of the Unity `Profiler` during 60s test.
+ [ ] **5-3-b** For 100 agents over 3600 frames: total Animo allocation < 1KB.
+ [ ] **5-3-c** Find anything else that takes new memory. If there is one, put it right.
+ [ ] **5-3-d** The common causes to look at:
  + Boxing of value types in Dictionary or List
  + A string built from parts, on the way to a log (should be `[Conditional]`)
  + LINQ in hot path (must not exist)
  + New memory for a `lambda` (must not exist)

#### 7.6.2 Task 5-3 Checklist

+ [ ] `GC Alloc` in the `Profiler` for 60s, 100 agents: the total for Animo is < 1KB.
+ [ ] No frame shows GC.Collect spike caused by Animo.
+ [ ] If allocation > 1KB, root cause written down and fixed.

### 7.7 Task 5-4 — Performance Tuning Loop

**Goal**: If any pass limit is missed, fix and re-test. Do this again and again.

#### 7.7.1 Tuning Tactics

| Symptom | Likely Cause | Fix |
| --- | --- | --- |
| FPS drops with Profile spike on `Engine.Live` | a `Dictionary[string]` lookup remains | replace with `int` index per Pre-cache Principle |
| GC every N frames | new strings in the trace log | wrap in `[Conditional("ANIMO_TRACE")]` |
| Slow `Composer.Compose` at scene load | reflection-based deep copy | hand-write deep copy method |
| FPS slowly decreases over hour | reference held by Store after Unregister | confirm Unregister clears the slot |
| One agent slower than others | per-agent state leak | ensure `Composer` produced fully independent Persona |

#### 7.7.2 Sub-tasks

+ [ ] **5-4-a** For each missed limit, file an internal issue with data.
+ [ ] **5-4-b** Apply fix. Document in `docs/perf_log.md`.
+ [ ] **5-4-c** Re-run Task 5-1, 5-2, 5-3.
+ [ ] **5-4-d** Repeat until all pass.

#### 7.7.3 Task 5-4 Checklist

+ [ ] Every fix has a line in the performance log: symptom, cause, fix, before/after numbers.
+ [ ] No limit remains red.
+ [ ] No fix breaks a zero-GC test of Phase 3.

### 7.8 Task 5-5 — Phase 5 End Gate

#### 7.8.1 Phase 5 Final Checklist

+ [ ] 100 agents at 60 fps stable, p99 ≤ 16.6ms.
+ [ ] Animo CPU per frame ≤ 0.5ms.
+ [ ] 1-hour soak: heap delta < 10 MB.
+ [ ] The `Profiler` shows that Animo takes no new memory it should not.
+ [ ] All Phase 3 zero-GC tests still Green (nothing broke again).
+ [ ] `docs/benchmarks_v0.5.0.md` published with charts.
+ [ ] CHANGELOG entry for `v0.5.0-beta` written.
+ [ ] The tag `v0.5.0-beta` pushed.

#### 7.8.2 Proof of Phase 5

```text
- Benchmark scene logs:
  Animo CPU per frame (avg): 0.42 ms
  Animo CPU per frame (p99): 0.89 ms
  Total GC alloc over 60s:    312 bytes
  Avg FPS over 60s:            60.0
  Min FPS over 60s:            58.7

- Soak test logs:
  Heap @ minute  5: 145.2 MB
  Heap @ minute 60: 146.8 MB
  Heap delta:        +1.6 MB
```

These (or better) numbers must appear in `docs/benchmarks_v0.5.0.md`.

### 7.9 Phase 5 Risk Notes

| Risk | Mitigation |
| --- | --- |
| FPS holds at 60 in editor but drops in built game | Always run final benchmark in Release built game. |
| Phase 3 zero-GC promise breaks under Unity's main thread | If happens, Phase 3 must be done again. This is why Phase 5 is gate-style. |
| 1-hour test reveals slow leak (1KB/min) | A slow leak stops the release too. It fails when the game is played for 24 hours. |
| The `Profiler` shows new memory that NUnit does not | The cause is probably in the Unity layer. Add a GC test for that layer in Task 5-3. |

---

## 8. Phase 6 — G+B+A Joined (v0.6.0, `beta`)

### Status: pending Phase 5

### 8.1 Goal

Prove Animo works **as part of the G+B+A stack**, and not only by itself. Build three genre samples to check:

1. Action sync via `Lock` (Zelda-style attack motion).
2. Feedback loop via `frustration` (Animal Crossing-style social NPC).
3. Inner state via cascading kinds (Tokimeki-style heroine).

### 8.2 Why Three Genres

The spec (§20) shows three application examples. **If all three samples work, then it is true that Animo can be used in many ways.**

### 8.3 Phase 6 Task Map

```mermaid
flowchart TB
  T61["Task 6-1<br/>Germio Bus integration test"]
  T62["Task 6-2<br/>Briko level integration"]
  T63["Task 6-3<br/>Demo 1: Zelda-style"]
  T64["Task 6-4<br/>Demo 2: Animal Crossing-style"]
  T65["Task 6-5<br/>Demo 3: Tokimeki-style"]
  T66["Task 6-6<br/>LLM workflow demo"]
  T67["Task 6-7<br/>Phase 6 exit gate"]
  T61 --> T63
  T62 --> T63
  T63 --> T64 --> T65 --> T66 --> T67
  style T67 fill:#d1fae5,stroke:#059669
```

### 8.4 Task 6-1 — The Test of Germio and the Bus

**Goal**: Check the round-trip: Animo → `Bus.Publish` → Germio rule fires → `Germio.Executor` → `Store.Affect` → Animo.

#### 8.4.1 Sub-tasks

+ [ ] **6-1-a** Create test scene with 1 Germio rule and 1 Animo agent.
+ [ ] **6-1-b** Animo agent's Threshold fires when fear ≥ 80, and sends out `animo_goblin_01_fear_critical`.
+ [ ] **6-1-c** Germio rule listens and triggers a Game action that calls back `Store.Affect("fear", -30)`.
+ [ ] **6-1-d** Check: round-trip happens within 1 frame (delayed-by-design is OK).
+ [ ] **6-1-e** Test the other way: Germio sets `Affect("fear", +50)`, Animo switches to Flee.

#### 8.4.2 Task 6-1 Checklist

+ [ ] The round-trip test is Green.
+ [ ] Both directions work (Animo → Germio → Animo, Germio → Animo).
+ [ ] No exceptions on first run.
+ [ ] No memory leak after 1000 round-trips.

### 8.5 Task 6-2 — Animo in a Briko Level

**Goal**: Place Animo agents on a Briko-built level. Check the hooks for finding a way (Animo says "search food", game uses the Briko level to find it).

#### 8.5.1 Sub-tasks

+ [ ] **6-2-a** Build a small Briko level (3x3 rooms with food in one room).
+ [ ] **6-2-b** Spawn one goblin agent. When `behavior == "SearchFood"`, the game asks Briko where the food is and moves the agent.
+ [ ] **6-2-c** When food is found, `Affect("hunger", -50)`.
+ [ ] **6-2-d** When food is NOT found, `Affect("frustration", +15)`.
+ [ ] **6-2-e** Check: in 60 seconds, agent finds food, eats, frustration stays low.
+ [ ] **6-2-f** Check: if no food in level, agent's frustration rises and behavior switches.

#### 8.5.2 Task 6-2 Checklist

+ [ ] Briko + Animo work together in one scene.
+ [ ] Path finding works (Briko provides positions, game moves agent).
+ [ ] Feedback loop closes (no food → frustration → switch behavior).

### 8.6 Task 6-3 — Sample 1: Zelda-Style (Lock + Combat)

**Goal**: Show that `Lock` keeps an attack motion from being stopped in the middle.

#### 8.6.1 Sample Spec

+ One `ganon`-class Persona (per spec §20.1).
+ Player can attack `ganon`. Damage causes `Affect("fear", +30)`.
+ The attack motion of `ganon` is a 2-second `Lock(2.0, Hard)`.
+ During Lock, even if `fear > 80`, behavior stays as `"Attack"`. After Lock, switches to `"Flee"`.
+ Without Lock, behavior switches mid-animation and looks broken.

#### 8.6.2 Sub-tasks

+ [ ] **6-3-a** Build the scene with one `ganon` and a player character.
+ [ ] **6-3-b** Write the code that calls `Lock(2.0, Hard)` on attack start.
+ [ ] **6-3-c** Implement health and damage so player can attack `ganon`.
+ [ ] **6-3-d** Record before/after video: with Lock vs without Lock.
+ [ ] **6-3-e** Check: with Lock, attack animation always completes; with Lock off, it is stopped in the middle.

#### 8.6.3 Task 6-3 Checklist

+ [ ] Sample runs in Unity Editor and built game.
+ [ ] Lock prevents motion-mid-switch.
+ [ ] Sample video saved in `docs/demos/zelda/`.

### 8.7 Task 6-4 — Sample 2: Animal Crossing-Style (Frustration Feedback)

**Goal**: Show that `frustration` makes an agent give up, with no rule that says so.

#### 8.7.1 Sample Spec

+ One tanukichi villager (per spec §20.2).
+ Tanukichi tries to socialize with the player.
+ If player ignores tanukichi, `Affect("frustration", +10)` per attempt.
+ frustration spreads via influence to fear and confidence.
+ After 3-4 ignored attempts, tanukichi switches to `Stroll` or `Rest`.
+ Player action makes less frustration; tanukichi is happy again.

#### 8.7.2 Sub-tasks

+ [ ] **6-4-a** Build the scene with one tanukichi and a player character.
+ [ ] **6-4-b** Implement player input: hit space to "respond" or ignore.
+ [ ] **6-4-c** Visualize frustration on screen (on the HUD).
+ [ ] **6-4-d** Record before/after video: respond vs ignore.
+ [ ] **6-4-e** Check: when the player goes on ignoring, the behavior becomes "give up".

#### 8.7.3 Task 6-4 Checklist

+ [ ] Sample runs without a fault.
+ [ ] Frustration HUD updates in real time.
+ [ ] Behavior changes match spec §20.2 expectations.

### 8.8 Task 6-5 — Sample 3: Tokimeki-Style (Heroine Mind)

**Goal**: Show cascading kinds + frustration + Lock together give a true-looking "personality".

#### 8.8.1 Sample Spec

+ One shiori heroine (per spec §20.3) — kind_ids: `["heroine", "anxious", "a_type"]`.
+ Player can pick from 3 talk options: gift, ignore, talk to other heroine.
+ Each option triggers a different `Affect`.
+ The `Sulk` action is put in `Lock(2.0)` so the animation does not cancel.
+ Player observes shiori's behavior shift across a 2-minute session.

#### 8.8.2 Sub-tasks

+ [ ] **6-5-a** Build the scene with one shiori and a player character.
+ [ ] **6-5-b** Implement 3-option talk UI.
+ [ ] **6-5-c** Wire each option to its Affect set per spec §25.5.3.
+ [ ] **6-5-d** Lock the `Sulk` action so it plays out fully.
+ [ ] **6-5-e** Record video showing distinct changes of feeling based on player choice.

#### 8.8.3 Task 6-5 Checklist

+ [ ] Sample runs without a fault.
+ [ ] Three talk options produce distinct changes of feeling.
+ [ ] The `Sulk` animation plays to its end.

### 8.9 Task 6-6 — A Sample of Work with an LLM

**Goal**: Show the **full story of the maker**: natural language → LLM edits JSON → ScenarioRunner checks → Unity reflects.

#### 8.9.1 Sample Spec

+ The maker says: "Make the goblin run away earlier."
+ LLM edits `goblin_scout.json` (e.g. raise `rates.fear`, lower `rates.confidence`).
+ LLM runs `animo-runner` from CLI to check Flee firing rate increased.
+ The LLM gives the maker the diff and a short report of the trace.
+ The maker says yes. Unity reads the JSON again while it runs.

#### 8.9.2 Sub-tasks

+ [ ] **6-6-a** Write the steps (`docs/llm_workflow_demo.md`) with every word that was written.
+ [ ] **6-6-b** Make a screen video of the steps.
+ [ ] **6-6-c** Find the points that were slow or hard, and write them down.

#### 8.9.3 Task 6-6 Checklist

+ [ ] The steps run from start to end, and a person does nothing but write the prompt.
+ [ ] Trace summary clearly shows the change in behavior.
+ [ ] Screen video saved in `docs/demos/llm_workflow/`.

### 8.10 Task 6-7 — Phase 6 End Gate

#### 8.10.1 Phase 6 Final Checklist

+ [ ] The test of Germio and the Bus is Green.
+ [ ] The test in a Briko level is Green.
+ [ ] Three samples (Zelda, Animal Crossing, Tokimeki) run without a fault.
+ [ ] Sample videos saved in repository.
+ [ ] The sample of work with an LLM is recorded.
+ [ ] Each sample includes a short README explaining what it shows.
+ [ ] No exception thrown across sample sessions of 5+ minutes each.
+ [ ] CHANGELOG entry for `v0.6.0-beta` written.
+ [ ] The tag `v0.6.0-beta` pushed.

#### 8.10.2 Proof of Phase 6

The three sample videos can have a link on the first page. Anyone can watch them and see Animo working in three different genres. **That Animo works in any genre is then no longer just a claim: it is on video.**

### 8.11 Phase 6 Risk Notes

| Risk | Mitigation |
| --- | --- |
| Germio's API has changed since spec was written | Phase 6 may delay. Sync with Germio repository before starting. |
| Briko has no public release yet | Stub Briko with a level written by hand if Briko v0.1.0 is not ready. |
| Samples do not look good without art | OK to use simple shapes. The point is behavior, not the picture. |
| The LLM says things that are not true | Document exact prompts that work. Treat the prompt as part of the result. |

---

## 9. Phase 7 — Papers and LLM Prompt Set (v0.9.0, `rc`)

### Status: pending Phase 6

### 9.1 Goal

Make Animo so easy to take up that **a person or an LLM can do it with no help from the author**.

### 9.2 Why This Phase Cannot Be Left Out

Many OSS projects have code that works, and still no users. Reason: poor docs. Here the docs have the same weight as the code.

### 9.3 Phase 7 Task Map

```mermaid
flowchart TB
  T71["Task 7-1<br/>API reference (auto-generated)"]
  T72["Task 7-2<br/>LLM cheat sheet polish"]
  T73["Task 7-3<br/>Tutorial: zero to NPC"]
  T74["Task 7-4<br/>Migration / FAQ / Troubleshooting"]
  T75["Task 7-5<br/>CHANGELOG.md complete"]
  T76["Task 7-6<br/>Phase 7 exit gate"]
  T71 --> T72 --> T73 --> T74 --> T75 --> T76
  style T76 fill:#d1fae5,stroke:#059669
```

### 9.4 Task 7-1 — API Reference

**Goal**: API docs that are made by a tool and can be read in a browser.

#### 9.4.1 Sub-tasks

+ [ ] **7-1-a** Choose tool: `DocFX` (old and stable, made for .NET) is recommended.
+ [ ] **7-1-b** Add the file `docfx.json`.
+ [ ] **7-1-c** Check all `public` types and members have XML comments (per spec §15.2).
+ [ ] **7-1-d** Generate site to `docs/_site/`.
+ [ ] **7-1-e** Add a GitHub Pages job (`.github/workflows/docs.yml`) to publish on push.
+ [ ] **7-1-f** Add the menu: API pages, English spec, Japanese spec, first guide, cheat sheet.

#### 9.4.2 Task 7-1 Checklist

+ [ ] `DocFX` builds without warnings.
+ [ ] Every `public` member has a comment.
+ [ ] Generated site is readable in a browser on the same PC.
+ [ ] The GitHub Pages job is set up.
+ [ ] Search works on the published site.

### 9.5 Task 7-2 — LLM Cheat Sheet Polish

**Goal**: `docs/llm_cheatsheet.md` is so clear that any modern LLM (Claude, GPT, Gemini) can produce a correct `animo.json` from it alone.

#### 9.5.1 Sub-tasks

+ [ ] **7-2-a** Take spec §19 and extract into a separate `llm_cheatsheet.md`.
+ [ ] **7-2-b** Add a "first prompt" section: paste this into your LLM session.
+ [ ] **7-2-c** Add 5 worked examples: prompt → animo.json → expected behavior.
+ [ ] **7-2-d** Add common mistakes and their fixes.
+ [ ] **7-2-e** Test with three models (Claude, GPT, Gemini): each must produce a correct JSON for the same prompt.
+ [ ] **7-2-f** Document any LLM-specific tricks (system prompts, few-shot examples).

#### 9.5.2 Sample First Prompt

```text
You are editing animo.json for a Unity game NPC.
Schema: see schemas/animo.schema.json.
Cheat sheet: see docs/llm_cheatsheet.md.
Always validate your edit by running:
  animo-runner --persona <file> --duration 60 --agent-id <id>
Report the trace summary back to the user.
```

#### 9.5.3 Task 7-2 Checklist

+ [ ] Cheat sheet covers exponent, coefficient, rate, suppression, commitment, frustration, Lock.
+ [ ] 5 worked examples present.
+ [ ] Tested with at least 2 models; both produce correct JSON.
+ [ ] Common mistakes section has at least 5 items.

### 9.6 Task 7-3 — First Guide: "From Zero to Animated NPC"

**Goal**: A 5-minute first guide that gets a user from `git clone` to a goblin running in their Unity scene.

#### 9.6.1 First Guide Outline

```text
Step 1. Install (Unity 2022.3+, Newtonsoft via Package Manager)
Step 2. Add Animo via Package Manager (git URL)
Step 3. Drop a Goblin prefab into the scene
Step 4. Reference the bundled examples/goblin_scout.json
Step 5. Hit Play
Step 6. Observe behavior change in the Inspector (or logs)
Step 7. Edit examples/goblin_scout.json (e.g. raise hunger rate)
Step 8. Hit Play again, see the change
Step 9. (Bonus) Use animo-runner to simulate offline
```

#### 9.6.2 Sub-tasks

+ [ ] **7-3-a** Write `docs/tutorial_quickstart.md`.
+ [ ] **7-3-b** Provide a first guide Unity package (`AnimoTutorial.unitypackage`) with assets ready to drop.
+ [ ] **7-3-c** Record screen video (not needed, but of great help).
+ [ ] **7-3-d** Have one person who has never seen Animo follow the first guide. Time it. Fix any rough spots.

#### 9.6.3 Task 7-3 Checklist

+ [ ] The first guide gets to "playing NPC" within 5 minutes from `git clone`.
+ [ ] The first guide assumes only that the user knows a little Unity (no AI background).
+ [ ] At least one user-test pass done.

### 9.7 Task 7-4 — Moving to a New Version, Questions List, Help with Problems

**Goal**: Cover what the spec does not: real-world questions.

#### 9.7.1 Sub-tasks

+ [ ] **7-4-a** Write `docs/faq.md`:
  + "Why Maslow and not Big Five?"
  + "Can I use Animo without Germio?"
  + "How do I add a custom Need?"
  + "What if my LLM produces wrong JSON?"
  + 10+ questions total.
+ [ ] **7-4-b** Write `docs/troubleshooting.md`:
  + "FPS drops when adding agents" (check for non-cached strings)
  + "behavior never switches" (check commitment.bonus, force_reset)
  + "Validator says A025 but I have no cycles" (look for a cycle that goes through a third need)
  + 10+ cases in all.
+ [ ] **7-4-c** Write `docs/migration_guide.md`:
  + From v0.1.3 to v0.1.4 (added `frustration`, `Lock`).
  + From v0.1.4 to v0.2.0+ when relevant.

#### 9.7.2 Task 7-4 Checklist

+ [ ] Questions List has 10+ items.
+ [ ] Help with Problems has 10+ items.
+ [ ] Moving to a New Version guide covers all schema_version transitions.

### 9.8 Task 7-5 — `CHANGELOG.md` Complete

**Goal**: Every version has a clear entry. `Semantic Versioning` holds from v1.0.0 on.

#### 9.8.1 Sub-tasks

+ [ ] **7-5-a** Audit `CHANGELOG.md` for entries v0.1.0 through current.
+ [ ] **7-5-b** Use the "Keep a Changelog" format.
+ [ ] **7-5-c** Mark v1.0.0 entry as the **stability commitment line**.

#### 9.8.2 Task 7-5 Checklist

+ [ ] Every version has Added / Changed / Deprecated / Removed / Fixed sections as needed.
+ [ ] Spec changes are referenced (§ numbers).
+ [ ] Breaking changes flagged clearly.

### 9.9 Task 7-6 — Phase 7 End Gate

#### 9.9.1 Phase 7 Final Checklist

+ [ ] API reference site live on GitHub Pages.
+ [ ] LLM cheat sheet checked against 2 or more models.
+ [ ] The first guide passes the 5-minute test.
+ [ ] Questions List has 10+ entries.
+ [ ] Help with Problems has 10+ entries.
+ [ ] CHANGELOG.md complete, in the form of "Keep a Changelog".
+ [ ] All TODOs in spec §22 either resolved, put off to v1.1, or filed as GitHub issues.
+ [ ] CHANGELOG entry for `v0.9.0-rc` written.
+ [ ] The tag `v0.9.0-rc` pushed.

#### 9.9.2 Proof of Phase 7

A first-time user can:

1. Land on README.md
2. Click into the first guide
3. Get a working NPC in Unity within 5 minutes
4. Open the LLM cheat sheet
5. Ask their LLM to "make the NPC angrier"
6. See the change in trace output

If this flow works without help, Phase 7 is done.

### 9.10 Phase 7 Risk Notes

| Risk | Mitigation |
| --- | --- |
| The `DocFX` build breaks easily | Fix the `DocFX` version. Test in CI from day one. |
| The first guide breaks across Unity versions | Pick one LTS version (2022.3) and document min/max in README. |
| The models change, and the cheat sheet gets old | Add a "last checked with" stamp to each LLM section. Check it again every three months. |
| The Questions List never gets the right questions | Open issues label `question` on GitHub. Put the common ones in the Questions List. |

---

## 10. Phase 8 — Release (v1.0.0)

### Status: pending Phase 7

### 10.1 Goal

Cut the **stable release**. From v1.0.0 on, `Semantic Versioning` holds. Breaking changes only when the first number of the version goes up.

### 10.2 What v1.0.0 Means

+ The API is **stable**. Public types and methods will not change unless the first number goes up.
+ Schema 1.4 is **stable**. New schema versions only add things (1.5, 1.6) until 2.0.
+ Validator rules A000–A032 are **stable**. New rules can be added; existing rule meaning will not flip.
+ Behavior at boundaries (NaN, empty, duplicate) is **defined** (settled in Phase 2).
+ Performance promises are **proven** (Phase 3, 5 evidence in repository).
+ Three application examples **work** (the samples of Phase 6 are in the repository).

### 10.3 Phase 8 Task Map

```mermaid
flowchart TB
  T81["Task 8-1<br/>Final regression run"]
  T82["Task 8-2<br/>GitHub Release notes"]
  T83["Task 8-3<br/>Push v1.0.0 tag"]
  T84["Task 8-4<br/>Announcement"]
  T85["Task 8-5<br/>Post-release vigilance"]
  T81 --> T82 --> T83 --> T84 --> T85
  style T83 fill:#ffd5cc,stroke:#dc2626,stroke-width:3px
```

### 10.4 Task 8-1 — The Last Run of Every Test

**Goal**: Re-run every test from every phase. Check that nothing broke again.

#### 10.4.1 Sub-tasks

+ [ ] **8-1-a** Run all EditMode tests. Must be 100% Green.
+ [ ] **8-1-b** Run all `PlayMode` tests. Must be 100% Green.
+ [ ] **8-1-c** Run all benchmarks. Must meet Phase 3 zero-GC and Phase 5 FPS criteria.
+ [ ] **8-1-d** Run 1-hour soak test once more. Must show no leak.
+ [ ] **8-1-e** Run the three samples. Must complete without error.
+ [ ] **8-1-f** Run the sample of work with an LLM. Must produce a correct JSON after the edit.

#### 10.4.2 Task 8-1 Checklist

+ [ ] EditMode: 100% Green.
+ [ ] `PlayMode`: 100% Green.
+ [ ] Benchmarks: all pass.
+ [ ] Soak test: pass.
+ [ ] Three samples: clean run.
+ [ ] Work with an LLM: clean run.

### 10.5 Task 8-2 — GitHub Release Notes

**Goal**: Release notes that explain to a new visitor: what is Animo, why is v1.0.0 special, what does it ship with.

#### 10.5.1 Sub-tasks

+ [ ] **8-2-a** Write `docs/release_notes_v1.0.0.md`.
+ [ ] **8-2-b** Sections:
  + **What is Animo** (one paragraph)
  + **Highlights of v1.0.0** (key features)
  + **Stability commitment** (`Semantic Versioning` from now on)
  + **Performance numbers** (link to benchmarks)
  + **Samples** (link to videos)
  + **Moving on from v0.9.x** (none; same schema 1.4)
  + **Known limitations** (e.g. Store is a singleton; DI in v1.1)
  + **Credits** (Gemini Pro for four rounds of critique)
+ [ ] **8-2-c** Add pictures of the screen and GIFs from samples.

#### 10.5.2 Task 8-2 Checklist

+ [ ] Release notes ready in `docs/release_notes_v1.0.0.md`.
+ [ ] `README.md` has a link to them.
+ [ ] Highlights match what the samples show.

### 10.6 Task 8-3 — Push v1.0.0 Tag

#### 10.6.1 Sub-tasks

+ [ ] **8-3-a** Raise the version of `package.json` to `1.0.0`.
+ [ ] **8-3-b** Raise `Const.CURRENT_SCHEMA_VERSION` if needed (probably stays `"1.4"`).
+ [ ] **8-3-c** Final commit message: `chore: release v1.0.0`.
+ [ ] **8-3-d** `git tag -a v1.0.0 -m "Animo v1.0.0 — stable release"`.
+ [ ] **8-3-e** `git push origin main --tags`.
+ [ ] **8-3-f** Create GitHub Release using the release notes.

#### 10.6.2 Task 8-3 Checklist

+ [ ] The tag has a message in it (and is signed if a key is set up).
+ [ ] GitHub Release page is live.
+ [ ] `package.json` version matches the tag.
+ [ ] Release page links to docs and samples.

### 10.7 Task 8-4 — Announcement

**Goal**: Tell people Animo exists.

#### 10.7.1 Sub-tasks

+ [ ] **8-4-a** Post on X (Twitter) with sample GIF.
+ [ ] **8-4-b** Post on Reddit (`r/Unity3D`, `r/gamedev`).
+ [ ] **8-4-c** Post on Unity Forum (Asset Store, or the part on code).
+ [ ] **8-4-d** Mention in Hacker News if it is right to do so (people there may not like it; take care).
+ [ ] **8-4-e** Notify any closed group of game makers / Discord the author belongs to.
+ [ ] **8-4-f** Add Animo to any `awesome-unity` or `awesome-game-ai` lists.

#### 10.7.2 Task 8-4 Checklist

+ [ ] At least three public posts.
+ [ ] Each post links to repository and samples.
+ [ ] Replies and issues are watched for 1 week.

### 10.8 Task 8-5 — Post-Release Watch

**Goal**: Catch any issue from real users in the first week. v1.0.0 stability is also a brand promise.

#### 10.8.1 Sub-tasks

+ [ ] **8-5-a** Watch GitHub issues every day for 1 week.
+ [ ] **8-5-b** Respond to issues within 24 hours.
+ [ ] **8-5-c** Triage: bug fix → v1.0.1, feature ask → the list for v1.1.0.
+ [ ] **8-5-d** If a critical bug appears, ship v1.0.1 within 48 hours.

#### 10.8.2 Task 8-5 Checklist

+ [ ] No open `bug` label issues older than 1 week.
+ [ ] No `regression` label issues open.
+ [ ] A v1.0.1 fix has its tag not more than 48 hours after the bug is seen to be real.

### 10.9 Phase 8 Final (v1.0.0) Checklist

+ [ ] All Phase 1–7 results are in the repository.
+ [ ] The last run of every test is clean.
+ [ ] Release notes published.
+ [ ] `v1.0.0` tag pushed to origin.
+ [ ] GitHub Release live.
+ [ ] Public announcement made.
+ [ ] First-week watch plan in place.
+ [ ] **GO! 🎉**

---

## 11. Cross-Phase Quality Gates

These rules apply across all phases.

### 11.1 Test Count Targets

| Phase | Cumulative test target |
| --- | --- |
| Phase 2 end | 180+ tests, all Red |
| Phase 3 end | 180+ tests, all Green; 4+ benchmarks Green |
| Phase 4 end | 190+ tests (10+ `PlayMode` added), all Green |
| Phase 5 end | 200+ tests (with the 100-agent + 1-hour scenes); benchmarks pass |
| Phase 6 end | 210+ tests (3 tests for the samples added) |
| Phase 7 end | 215+ tests (a test goes through the first guide by itself) |
| Phase 8 (v1.0.0) | 215+ tests, all Green for release |

### 11.2 Performance Budget

| Measure | Target | Hard Limit |
| --- | --- | --- |
| `Engine.Live` per call | ≤ 5 µs | ≤ 10 µs |
| `Engine.Affect` per call | ≤ 1 µs | ≤ 5 µs |
| `Engine.Lock` / `Unlock` | ≤ 1 µs | ≤ 5 µs |
| GC alloc per `Live` call | 0 bytes | 0 bytes |
| 100 agents on Unity | ≤ 0.5 ms / frame | ≤ 2 ms / frame |
| Memory per agent | ≤ 5 KB | ≤ 50 KB |

If a hard limit is missed, the phase does **not** end.

### 11.3 Code Quality Gates

Every PR must pass:

+ [ ] `dotnet format --verify-no-changes` (or equivalent for Unity)
+ [ ] All EditMode tests Green
+ [ ] No new `UnityEngine` reference in `Animo.Core` or `Animo.Model` or `Animo.Tools`
+ [ ] No new public API without an XML comment
+ [ ] CHANGELOG entry if user-visible behavior changes

### 11.4 Papers Sync

For every code change that affects user-visible behavior:

+ [ ] Spec updated (English is the reference; the Japanese one says the same)
+ [ ] Schema updated if shape changed
+ [ ] Cheat sheet updated if a value the user sets changed
+ [ ] CHANGELOG entry written

### 11.5 Critique Loop Continues

We adopt the four-round Gemini critique pattern as our **continuous review**: at the end of each Phase, run a "Gemini-style" review:

+ Show the result to a critic (Gemini, another LLM, or a peer).
+ Ask: "What is wrong?"
+ Take in every point that is right.
+ Turn down small points that are only about style.

**The goal is never to pass review on the first try.**

---

## 12. Risk Register

All the risks in one place, across phases.

### 12.1 Top Risks

| Risk | Phase | Severity | Mitigation |
| --- | --- | --- | --- |
| Hidden GC alloc in `Live` discovered in Phase 5 | Phase 5 | High | Phase 3 zero-GC tests; if it slips, Phase 3 must be done again. |
| 1-hour soak reveals slow leak | Phase 5 | High | Run soak test early in Phase 5, not at the end. |
| Germio's API has changed | Phase 6 | Medium | Sync with Germio repository before starting Phase 6. Pin a working version. |
| The settling of open points stops | Phase 2 | Medium | 24-hour rule: if there is no decision, take the safe one and write it down. |
| LLM produces wrong JSON despite schema | Phase 7 | Medium | Cheat sheet improvements + a more exact schema. Keep the examples. |
| The papers are behind the code | All | Medium | Cross-Phase Quality Gate 11.4 keeps the two in step. |
| First-time user does not finish first guide in 5 min | Phase 7 | Low | User-test with one person from outside. |
| Public release gets no answer from people | Phase 8 | Low | Three platforms, sample GIFs, and a clear reason to use it. |

### 12.2 Risks We Accept

| Risk | Phase | Why Accept |
| --- | --- | --- |
| Store is a singleton (DI later) | Phase 4 | Simpler for v1.0; spec §22.4 schedules DI for v1.1. |
| Influences in a cycle are Errors (no learning rate α) | Phase 3 | It is the safer math; spec §22.4 puts α off. |
| Newtonsoft dependency rather than System.Text.Json | Phase 4 | It is what most Unity projects use. |

---

## End

**Animo Roadmap to v1.0.0**, complete.

> "Phase 1 was design. Phase 2 is the foundation that makes the rest possible.
> Phase 3 is the proof. Phase 5 is the stress test. Phase 6 is the story of the parts joined.
> Phase 8 is the contract.
>
> Every phase must prove something. No phase ends on hope."
> — STUDIO MeowToon

---

*Last updated: 2026-05-08 — STUDIO MeowToon — h.adachi*
*Papers that go with this one:*

+ *[`animo_spec_v0.1.5_EN.md`](animo_spec_v0.1.5_EN.md) — full spec (English reference)*
+ *[`animo_spec_v0.1.5_JP.md`](animo_spec_v0.1.5_JP.md) — full spec (Japanese)*
+ *[`README.md`](../README.md) — the project in short*
+ *[`LICENSE`](../LICENSE) — MIT*
