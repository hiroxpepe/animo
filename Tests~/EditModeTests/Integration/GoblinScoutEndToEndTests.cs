// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Animo;
using Animo.Model;
using Animo.Tests.EditMode.Helpers;
using Animo.Tools;

namespace Animo.Tests.EditMode.IntegrationTests {
    /// <summary>
    /// Task 3-6 Exit Gate: ScenarioRunner runs the goblin_scout example end-to-end.
    /// Loads examples/goblin_scout.json from disk, parses via Animo.JSON,
    /// runs ScenarioRunner.Run for 10 seconds @ 60Hz, verifies output integrity.
    /// </summary>
    [TestFixture]
    public class GoblinScoutEndToEndTests {

        static string RepoRoot() {
            string? dir = Directory.GetCurrentDirectory();
            while (dir != null && !File.Exists(Path.Combine(dir, "Scripts", "Const.cs")))
                dir = Directory.GetParent(dir)?.FullName;
            if (dir == null)
                throw new DirectoryNotFoundException("Could not locate repo root from " + Directory.GetCurrentDirectory());
            return dir;
        }

        [Test] public void GoblinScout_LoadsAndRuns_10Seconds() {
            string path = Path.Combine(RepoRoot(), "examples", "goblin_scout.json");
            Assume.That(File.Exists(path), $"goblin_scout.json must exist at {path}");
            string text = File.ReadAllText(path);

            var root   = JSON.Parse(text);
            var runner = new ScenarioRunner(root);
            var result = runner.Run(agent_id: "goblin_scout_01", duration: 10.0f, delta_time: 1.0f / 60.0f);

            Assert.That(result.frames.Count, Is.GreaterThan(500),
                "Phase 3 Exit Gate: 10-second run at 60Hz must record 500+ frames.");
            Assert.That(result.frames[0].behavior, Is.Not.Empty,
                "Phase 3 Exit Gate: spawn frame must have a non-empty behavior.");
            Assert.That(result.behavior_count.Count, Is.GreaterThan(0),
                "Phase 3 Exit Gate: BuildAnalysis must populate behavior_count.");
        }

        [Test] public void GoblinScout_ToCsv_RoundTripsBasic() {
            string path = Path.Combine(RepoRoot(), "examples", "goblin_scout.json");
            Assume.That(File.Exists(path));
            var root   = JSON.Parse(File.ReadAllText(path));
            var runner = new ScenarioRunner(root);
            var result = runner.Run(agent_id: "goblin_scout_01", duration: 1.0f, delta_time: 0.1f);

            string csv = result.ToCSV();
            Assert.That(csv, Is.Not.Empty, "Phase 3 Exit Gate: CSV must not be empty.");
            Assert.That(csv, Does.Contain("time,behavior"),
                "Phase 3 Exit Gate: CSV header must include time and behavior columns.");
            int lines = csv.Split('\n').Length;
            Assert.That(lines, Is.GreaterThan(10),
                $"Phase 3 Exit Gate: CSV must have at least 11 lines. Got {lines}.");
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The five behaviors over a minute (animo TASK-020)

        const float THREAT_TIME = 30f;
        const float DEED_TIME   = 5f;
        const float DELTA_TIME  = 0.1f;

        static Root loadGoblin() =>
            JSON.Parse(File.ReadAllText(Path.Combine(RepoRoot(), "examples", "goblin_scout.json")));

        /// <summary>
        /// Runs the goblin for a minute as a game would: a deed held for 5
        /// seconds quiets its own Need, and one thing to fear comes at 30
        /// seconds. Gives back the behavior of each frame. A Need that nothing ever quiets goes to 100 and stays,
        /// and then one deed wins for good, whatever the numbers are.
        /// </summary>
        static List<string> behaviorsOfAMinute(float relief, float threat) {
            var root = loadGoblin();
            var persona = Animo.Core.Composer.Compose(root.personas[0], root);
            var engine = new Animo.Core.Engine(persona);
            var need_of = new Dictionary<string, string>();
            foreach (var act in persona.actions!) need_of[act.id] = act.need;

            var shown = new List<string>();
            string last = "";
            float held = 0f;
            for (int step = 0; step <= 600; step++) {
                if (step == (int) (THREAT_TIME / DELTA_TIME)) engine.Affect(need: "fear", delta: threat);
                engine.Live(delta_time: step == 0 ? 0f : DELTA_TIME);
                if (engine.Behavior != last) { last = engine.Behavior; held = 0f; }
                shown.Add(last);
                held += DELTA_TIME;
                if (held >= DEED_TIME) { engine.Affect(need: need_of[last], delta: -relief); held = 0f; }
            }
            return shown;
        }

        [Test] public void GoblinScout_OverAMinute_ShowsEveryOneOfItsFive(
            [Values(30f, 40f, 50f)] float relief, [Values(40f, 60f, 80f)] float threat) {
            Assert.That(behaviorsOfAMinute(relief: relief, threat: threat).Distinct(),
                Is.EquivalentTo(new[] { "SearchFood", "Flee", "Socialize", "Report", "Patrol" }));
        }

        [Test] public void GoblinScout_WhenFearRisesByForty_FleesWithinASecond([Values(30f, 40f, 50f)] float relief) {
            var shown = behaviorsOfAMinute(relief: relief, threat: 40f);
            int first = (int) (THREAT_TIME / DELTA_TIME);
            Assert.That(shown.GetRange(first, 10), Does.Contain("Flee"));
        }

        [Test] public void GoblinScout_HoldsOneNeedForEachStage_AndNoIdle() {
            var root = loadGoblin();
            var persona = Animo.Core.Composer.Compose(root.personas[0], root);
            Assert.That(persona.actions!.Select(act => act.tier), Is.EquivalentTo(new[] { 1, 2, 3, 4, 5 }));
            Assert.That(persona.needs!.values.Keys, Does.Not.Contain("idle"));
        }

        [Test] public void GoblinScout_HasNoErrorInEitherStage() {
            var root = loadGoblin();
            AssertResult.IsClean(Animo.Core.Validator.Validate(root));
            AssertResult.IsClean(Animo.Core.Validator.ValidateStage2(Animo.Core.Composer.Compose(root.personas[0], root)));
        }
    }
}
