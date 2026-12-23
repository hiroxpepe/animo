// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;
using Animo.Core;

namespace Animo.Tests.EditMode.ComposerTests {
    /// <summary>
    /// The last one given wins (spec §7.2), and `0` is a value given. Only a
    /// field left out writes over nothing.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class ZeroIsAValueTests {
        static Animo.Model.Persona composed(string kind, string persona) {
            var root = Animo.JSON.Parse($@"{{ ""schema_version"": ""1.5"",
                ""kinds"": [ {{ ""kind_id"": ""scout"", {kind} }} ],
                ""personas"": [ {{ ""agent_id"": ""agent_a"", ""kind_ids"": [ ""scout"" ], ""needs"": {{ ""fear"": 50, ""hunger"": 100 }}, {persona}
                    ""actions"": [ {{ ""id"": ""Flee"", ""need"": ""fear"", ""tier"": 2, ""exponent"": 1.0 }} ] }} ] }}");
            Assert.That(Validator.Validate(root).has_errors, Is.False);
            return Composer.Compose(root.personas[0], root);
        }

        static float scoreOfFlee(Animo.Model.Persona persona) {
            var engine = new Animo.Core.Engine(persona.DeepCopy());
            engine.Live(delta_time: 0f);
            engine.Live(delta_time: 0f);
            return engine.Snapshot().action_scores["Flee"];
        }

        [TestCase(@"""commitment"": { ""bonus"": 0 },", 50f)]
        [TestCase(@"""commitment"": { },", 60f)]
        [TestCase("", 60f)]
        [TestCase(@"""commitment"": { ""bonus"": 5 },", 55f)]
        public void Case01_Bonus(string persona, float score) {
            Assert.That(scoreOfFlee(composed(kind: @"""commitment"": { ""bonus"": 10 }", persona: persona)), Is.EqualTo(score).Within(0.001f));
        }

        [TestCase(@"""suppression"": { ""tier2"": 0 },", 50f)]
        [TestCase(@"""suppression"": { ""tier3"": 0 },", 25f)]
        [TestCase("", 25f)]
        public void Case02_Suppression(string persona, float score) {
            Assert.That(scoreOfFlee(composed(kind: @"""suppression"": { ""tier2"": 0.5 }", persona: persona)), Is.EqualTo(score).Within(0.001f));
        }

        [TestCase("tier2", 2)]
        [TestCase("tier3", 3)]
        [TestCase("tier4", 4)]
        [TestCase("tier5", 5)]
        public void Case03_EachTier(string field, int tier) {
            var root = Animo.JSON.Parse($@"{{ ""schema_version"": ""1.5"",
                ""kinds"": [ {{ ""kind_id"": ""scout"", ""suppression"": {{ ""{field}"": 0.5 }} }} ],
                ""personas"": [ {{ ""agent_id"": ""agent_a"", ""kind_ids"": [ ""scout"" ], ""needs"": {{ ""want"": 50, ""hunger"": 100 }},
                    ""suppression"": {{ ""{field}"": 0 }},
                    ""actions"": [ {{ ""id"": ""Flee"", ""need"": ""want"", ""tier"": {tier}, ""exponent"": 1.0 }} ] }} ] }}");
            Assert.That(scoreOfFlee(Composer.Compose(root.personas[0], root)), Is.EqualTo(50f).Within(0.001f));
        }
    }
}
