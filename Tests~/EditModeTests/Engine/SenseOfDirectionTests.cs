// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using NUnit.Framework;
using Animo.Core;
using Animo.Model;
using static Animo.Tests.EditMode.Helpers.Fixture;

namespace Animo.Tests.EditMode.EngineTests {
    /// <summary>
    /// The read-only door of the Engine to `sense_of_direction` (spec §8.1).
    /// `Modio` reads it, so it must make no garbage.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class SenseOfDirectionTests {
        static Animo.Core.Engine engineOf(float? value) {
            return new Animo.Core.Engine(new Persona {
                agent_id = "agent_a",
                needs = NeedsOf(("fear", 40f), ("idle", 10f)),
                actions = new List<Animo.Model.Action> { ActionOf("Flee", "fear", 2), ActionOf("Idle", "idle", 5) },
                sense_of_direction = value
            });
        }

        [Test] public void Case01_GivesTheValueOfThePersona() {
            Assert.That(engineOf(value: 0.7f).SenseOfDirection, Is.EqualTo(0.7f));
        }

        [Test] public void Case02_PersonaMadeByHandWithNoValue_IsHalf() {
            Assert.That(engineOf(value: null).SenseOfDirection, Is.EqualTo(0.5f));
        }

        [Test] public void Case03_FromJSONToEngine_TheValueComesThrough() {
            const string TEXT = @"{ ""schema_version"": ""1.5"",
                ""kinds"": [ { ""kind_id"": ""scout"", ""sense_of_direction"": 0.8 } ],
                ""personas"": [ { ""agent_id"": ""agent_a"", ""kind_ids"": [ ""scout"" ],
                    ""actions"": [ { ""id"": ""Idle"", ""need"": ""idle"", ""tier"": 5, ""exponent"": 1.0 } ] } ] }";
            var root = Animo.JSON.Parse(TEXT);
            var engine = new Animo.Core.Engine(Composer.Compose(root.personas[0], root).DeepCopy());
            Assert.That(engine.SenseOfDirection, Is.EqualTo(0.8f));
        }

        [Test] public void Case04_ReadEachFrameWithLive_MakesNoGarbage() {
            var engine = engineOf(value: 0.7f);
            float sum = 0f;
            for (int i = 0; i < 100; i++) { engine.Live(delta_time: 0.016f); sum += engine.SenseOfDirection; }
            sum = 0f;
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 1000; i++) { engine.Live(delta_time: 0.016f); sum += engine.SenseOfDirection; }
            long after = GC.GetAllocatedBytesForCurrentThread();
            Assert.That(after - before, Is.EqualTo(0));
            Assert.That(sum, Is.EqualTo(700f).Within(0.1f));
        }
    }
}
