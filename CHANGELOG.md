# Animo Changelog

Every change of weight to the Animo Utility AI engine is written in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project keeps to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [v0.3.0] — Phase 3 Complete (Core Engine + ScenarioRunner)

### Added in v0.3.0

+ **Animo.Model**: full data classes (`Root`, `Persona`, `Kind`, `Needs`, `Rates`,
  `Suppression`, `Influence`, `Action`, `Commitment`, `Binding`, `Threshold`, `NeedMeta`)
  with `DeepCopy()`, so that a change at run time does not touch the first copy.
+ **`Composer.Compose`**: Kind cascade with Persona-first ordering (Q-S19/Q-S20),
  topological sort of influences at compose time (§16.3.4), `FillResetThresholds`
  (Q-S11/Q-S86), `FillMissingNeeds` (Q-S7).
+ **`Validator`**: full A000-A040 rule coverage (Stage 1 + Stage 2). Includes
  A031 runtime warning on `Engine.Lock(duration > 30s)`, A039 a sibling threshold
  that is too near in the raw form and in the composed form, NaN/Infinity guards on rates.
+ **`Engine`**: 5-step `Live(delta_time)` lifecycle (decay → EffectiveNeeds → Threshold
  → Score → Switch) with §16.3.4 Pre-cache Principle (`_rates_flat` flat array,
  pre-sorted influence order, baked `need_index`). `Affect`, `Lock` (with NaN
  guard + `LOCK_DURATION_MAX` hard cap), `Unlock`. `OnSignal` event for
  a threshold that is crossed (Step 3) and a behavior switch (Step 5).
+ **`ScenarioRunner`**: headless simulation harness routed through
  `PersonaCache.GetComposed`, so its Stage 2 check is the same as that of Unity Agents.
  Stable `OrderBy` event sort, events read one after the other by a pointer, RecordFrame
  with `is_locked` / `locked_behavior` / `signals_fired`, cached need/action
  names (no new memory for each frame).
+ **`TraceResult`**: `ToCsv()` (`InvariantCulture`), `ToJson()`, `BuildAnalysis()`
  with zero-time-frame skip for accurate `behavior_count` / `behavior_total_time`.
+ **`Agent`** (`MonoBehaviour`): full `Awake` implementing Q-S28/Q-S38/Q-S64/
  Q-S102/Q-S111/Q-S112/Q-S144. `OnSignalHandler` gated by behavior change
  (so the Animator does not start again on a threshold signal). `Affect` relay from Store.
+ **`AnimoBootstrapper`** (`MonoBehaviour`): `Awake` with fail-loud JSON parse
  per Q-S133.
+ **`PersonaCache`**: Flyweight cache with Stage 2 validation on demand. Two
  separate exceptions (`PersonaCacheNotInitializedException` for an error in the way the parts
  are joined, `PersonaTemplateRejectedException` for an error in the writing of one template).
+ **`Json`**: a simple cover over `Newtonsoft.Json`, with `NeedsConverter` / `RatesConverter`
  for the Q-S151 flat-object shape.
+ **`ITimeProvider`** DI seam (Q-S115) for headless time injection.
+ **`AnimoLog.OnLog`** static hook, so a test can get each message that is sent out.
+ **Zero-GC benchmarks**: `EngineLiveAllocationTests`, `AffectAllocationTests`,
  `LockAllocationTests`, `ScenarioRunnerAllocationTests` — all Green.
+ **Goblin example end-to-end test**: loads `examples/goblin_scout.json` from
  disk, runs `ScenarioRunner` for 10 seconds @ 60Hz, checks that the trace is complete and right.
+ **Spec §9.3.5 simulation table** comes out the same in the tests (4 rows,
  drift < 1e-3).

### Performance

+ `Engine.Live(delta_time)` per-call: **≈ 0.86 µs** (Release, .NET 8) — well under
  the 10 µs target.
+ `Engine.Live` over 100,000 calls: **0 bytes** of new memory.
+ `Engine.Affect`, `Engine.Lock` / `Unlock`: **0 bytes** of new memory.
+ 100 agents @ 60 fps frame budget: about 0.5% is used.

### Papers

+ `docs/animo_spec_v0.1.5_EN.md` / `_JP.md` — 151 Q-S spec changes.
+ `docs/decisions/v0.1.5_ambiguity_resolution.md` — full decision log (taken out on
  2026-12-23; read it in `git`, at commit `c9951b1`).
+ `docs/test_plan_v0.1.5.md` — the reasons for the test design.
+ `docs/benchmarks_v0.3.0.md` — what in the design makes Zero-GC hold, and how it is
  measured.

### Quality Gates

+ **445 tests Green** (440 EditMode + 5 MiniUnity), 0 Red, 0 Skipped.
+ 0 Build Warnings, 0 Build Errors (Debug + Release).
+ The Release build gives the same results as the Debug build (checked).
+ No `UnityEngine` reference in `Animo.Core` / `Animo.Model` / `Animo.Tools`.

### Review Rounds (Gemini, a Hard Review)

Across 4 review rounds, 28 critiques evaluated:

+ 22 adopted (real bugs / quality issues)
+ 5 not taken: what they named is not in the code (checked)
+ 1 put off to Phase 4 (what `GetNeed` gives after `Affect`)

---

## [v0.2.0] — Phase 2 (Red Baseline + Spec Stabilization)

### Added in v0.2.0

+ Full spec v0.1.5 with 151 Q-S changes, which settle every point that was not clear, found
  in 32 rounds of hard review.
+ Red baseline test suite (427 tests, all failing — the code behind them was still empty).
+ `MiniUnity.SelfTests` (5 tests) for the MockScene, which runs without Unity.

## [v0.1.0] — Phase 1 (Spec Definition)

### Added in v0.1.0

+ Initial spec definition.
+ `animo.schema.json` and three example personas (`tanukichi`, `goblin_scout`,
  `shiori`).

---

[v0.3.0]: https://github.com/<owner>/animo/releases/tag/v0.3.0
[v0.2.0]: https://github.com/<owner>/animo/releases/tag/v0.2.0
[v0.1.0]:       https://github.com/<owner>/animo/releases/tag/v0.1.0
