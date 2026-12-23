// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using NUnit.Framework;
using Animo.Core;
using Animo.Model;
using static Animo.Tests.EditMode.Helpers.Fixture;

namespace Animo.Tests.EditMode.ComposerTests {
    /// <summary>
    /// The cascade of `sense_of_direction` (spec §6.3, §7.2): the last one
    /// given wins, the kinds in order and then the Persona. A value left out
    /// writes over nothing, and where none gives it, it is 0.5.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class SenseOfDirectionCascadeTests {
        static float? composedValue(float? first_kind, float? second_kind, float? persona) {
            var root = new Root {
                schema_version = "1.5",
                kinds = new List<Kind> {
                    new Kind { kind_id = "first", sense_of_direction = first_kind },
                    new Kind { kind_id = "second", sense_of_direction = second_kind }
                },
                personas = new List<Persona> {
                    new Persona {
                        agent_id = "agent_a",
                        kind_ids = new List<string> { "first", "second" },
                        actions = new List<Animo.Model.Action> { ActionOf("Idle", "idle", 5) },
                        sense_of_direction = persona
                    }
                }
            };
            return Composer.Compose(root.personas[0], root).sense_of_direction;
        }

        [Test] public void Case01_NoneGivesIt_IsHalf() {
            Assert.That(composedValue(first_kind: null, second_kind: null, persona: null), Is.EqualTo(0.5f));
        }

        [Test] public void Case02_KindGivesIt_KindValueIsUsed() {
            Assert.That(composedValue(first_kind: 0.8f, second_kind: null, persona: null), Is.EqualTo(0.8f));
        }

        [Test] public void Case03_TwoKindsGiveIt_LastKindWins() {
            Assert.That(composedValue(first_kind: 0.8f, second_kind: 0.3f, persona: null), Is.EqualTo(0.3f));
        }

        [Test] public void Case04_PersonaGivesIt_PersonaWins() {
            Assert.That(composedValue(first_kind: 0.8f, second_kind: 0.3f, persona: 0.9f), Is.EqualTo(0.9f));
        }

        [Test] public void Case05_PersonaGivesZero_ZeroIsKept() {
            Assert.That(composedValue(first_kind: 0.8f, second_kind: null, persona: 0.0f), Is.EqualTo(0.0f));
        }

        [Test] public void Case06_LastKindGivesZero_ZeroIsKept() {
            Assert.That(composedValue(first_kind: 0.8f, second_kind: 0.0f, persona: null), Is.EqualTo(0.0f));
        }

        [Test] public void Case07_DeepCopy_KeepsTheValue() {
            var persona = new Persona { agent_id = "agent_a", sense_of_direction = 0.7f };
            Assert.That(persona.DeepCopy().sense_of_direction, Is.EqualTo(0.7f));
        }
    }
}
