// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using NUnit.Framework;
using Animo.Core;
using Animo.Tests.EditMode.Helpers;

namespace Animo.Tests.EditMode.EngineTests {
    /// <summary>
    /// What goes out on the Bus while a Lock holds (spec §23.3.1, animo
    /// TASK-003): a Threshold still fires, and the behavior does not change.
    /// It runs a true `Agent`, from its Update to the Bus, with stand-ins
    /// for Unity and Germio.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class LockBusPublishTests {
        const string FILE = @"{ ""schema_version"": ""1.5"", ""personas"": [ { ""agent_id"": ""boss"", ""needs"": { ""hunger"": 50, ""fear"": 20 },
            ""actions"": [ { ""id"": ""Attack"", ""need"": ""hunger"", ""tier"": 1, ""exponent"": 1.0 }, { ""id"": ""Flee"", ""need"": ""fear"", ""tier"": 2, ""exponent"": 1.0 } ],
            ""binding"": { ""on_action_change"": ""{agent_id}_{behavior}"", ""thresholds"": [
                { ""need"": ""fear"", ""trigger_threshold"": 80, ""reset_threshold"": 70, ""trigger"": ""{agent_id}_fear_critical"" } ] } } ] }";

        const string FEAR = "boss_7_fear_critical";
        const string FLEE = "boss_7_Flee";

        /// <summary>A boss in an attack, held for 1 second; each frame is 0.1 seconds.</summary>
        static (object agent, object bus) heldBoss(string mode) {
            var unity = new UnityBuild();
            object bus = unity.Bus();
            unity.Awake("Animo.AnimoBootstrapper", ("_animo_json", unity.TextAsset(text: FILE)));
            object agent = unity.Awake("Animo.Agent", ("_persona_template_id", "boss"), ("_bus", bus));
            UnityBuild.Update(component: agent);
            unity.Lock(agent: agent, duration: 1.05f, mode: mode);
            Assert.That(behaviorOf(agent), Is.EqualTo("Attack"));
            Assert.That(UnityBuild.Published(bus: bus), Is.Empty);
            return (agent, bus);
        }

        static string behaviorOf(object agent) => (string) agent.GetType().GetProperty("Behavior")!.GetValue(agent)!;

        static void fear(object agent, float delta) =>
            agent.GetType().GetMethod("Affect")!.Invoke(agent, new object[] { "fear", delta, false });

        [Test] public void Case01_FearGoesOverItsLine_TheSignalGoesOutOnce([Values("Hard", "Soft")] string mode) {
            var (agent, bus) = heldBoss(mode: mode);
            fear(agent: agent, delta: 70f);
            UnityBuild.Update(component: agent, frames: 5);
            Assert.That(UnityBuild.Published(bus: bus), Is.EqualTo(new[] { FEAR }));
        }

        [Test] public void Case02_AnotherActWinsOnScore_TheBehaviorStays_TillTheLockEnds([Values("Hard", "Soft")] string mode) {
            var (agent, bus) = heldBoss(mode: mode);
            fear(agent: agent, delta: 50f); // 70: over the 50 of the attack, and under the line of 80
            UnityBuild.Update(component: agent, frames: 10);
            Assert.That(behaviorOf(agent), Is.EqualTo("Attack"));
            Assert.That(UnityBuild.Published(bus: bus), Is.Empty);
            UnityBuild.Update(component: agent, frames: 3);
            Assert.That(behaviorOf(agent), Is.EqualTo("Flee"));
            Assert.That(UnityBuild.Published(bus: bus), Is.EqualTo(new[] { FLEE }));
        }

        [Test] public void Case03_DownToTheResetLine_AndOverAgain_TheSignalGoesOutTwice([Values("Hard", "Soft")] string mode) {
            var (agent, bus) = heldBoss(mode: mode);
            fear(agent: agent, delta: 70f);
            UnityBuild.Update(component: agent);
            fear(agent: agent, delta: -15f); // 75: under 80, and not yet at 70
            UnityBuild.Update(component: agent);
            fear(agent: agent, delta: 15f);
            UnityBuild.Update(component: agent);
            Assert.That(UnityBuild.Published(bus: bus), Is.EqualTo(new[] { FEAR }));
            fear(agent: agent, delta: -20f); // 70: at the reset line
            UnityBuild.Update(component: agent);
            fear(agent: agent, delta: 20f);
            UnityBuild.Update(component: agent);
            Assert.That(UnityBuild.Published(bus: bus), Is.EqualTo(new[] { FEAR, FEAR }));
            Assert.That(behaviorOf(agent), Is.EqualTo("Attack"));
        }

        [Test] public void Case04_SignalsInALock_MakeNoGarbage() {
            var root = Animo.JSON.Parse(FILE);
            var engine = new Animo.Core.Engine(Composer.Compose(root.personas[0], root));
            int heard = 0;
            engine.OnSignaled += signal => heard++;
            engine.Live(delta_time: 0f);
            engine.Lock(duration: 30f);
            for (int i = 0; i < 10; i++) swing(engine: engine);
            heard = 0;
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 1000; i++) swing(engine: engine);
            long after = GC.GetAllocatedBytesForCurrentThread();
            Assert.That(after - before, Is.EqualTo(0));
            Assert.That(heard, Is.EqualTo(1000));
            Assert.That(engine.IsLocked, Is.True);
        }

        static void swing(Animo.Core.Engine engine) {
            engine.Affect(need: "fear", delta: 80f);
            engine.Live(delta_time: 0.001f);
            engine.Affect(need: "fear", delta: -80f);
            engine.Live(delta_time: 0.001f);
        }
    }
}
