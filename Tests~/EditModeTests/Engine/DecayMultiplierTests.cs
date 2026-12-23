// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;
using Animo.Core;
using Animo.Tests.EditMode.Helpers;

namespace Animo.Tests.EditMode.EngineTests {
    /// <summary>`needs_meta[need].decay_multiplier`, from the JSON to the Engine (spec §6.3).</summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class DecayMultiplierTests {
        static Animo.Model.Root rootOf(string meta) => Animo.JSON.Parse($@"{{ ""schema_version"": ""1.5"", ""personas"": [ {{
            ""agent_id"": ""agent_a"", ""needs"": {{ ""fear"": 50 }}, ""rates"": {{ ""fear"": 2 }}, ""needs_meta"": {{ ""fear"": {meta} }},
            ""actions"": [ {{ ""id"": ""Flee"", ""need"": ""fear"", ""tier"": 2, ""exponent"": 1.0 }} ] }} ] }}");

        [TestCase(@"{ ""tier"": 2 }", 52f)]
        [TestCase(@"{ ""tier"": 2, ""decay_multiplier"": 0.5 }", 51f)]
        [TestCase(@"{ ""tier"": 2, ""decay_multiplier"": 0 }", 50f)]
        public void Case01_ScalesTheRateOfTheNeed(string meta, float after_a_second) {
            var root = rootOf(meta: meta);
            var engine = new Animo.Core.Engine(Composer.Compose(root.personas[0], root));
            engine.Live(delta_time: 1f);
            Assert.That(engine.GetBaseNeed(need: "fear"), Is.EqualTo(after_a_second).Within(0.001f));
        }

        [TestCase("NaN")]
        [TestCase("Infinity")]
        public void Case02_NotANumber_IsA005_AsARateIs(string value) {
            var root = rootOf(meta: $@"{{ ""tier"": 2, ""decay_multiplier"": {value} }}");
            AssertResult.HasError(Validator.Validate(root), "A005");
        }
    }
}
