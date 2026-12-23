// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Linq;
using NUnit.Framework;
using Animo.Core;
using Animo.Model;
using Animo.Tests.EditMode.Helpers;

namespace Animo.Tests.EditMode.ComposerTests {
    /// <summary>
    /// `needs` on a Kind (spec §7.2; the picture in `README.md`): the last
    /// one given wins, key by key, the kinds in order and then the Persona.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class KindNeedsCascadeTests {
        static Root rootOf(string goblin, string scout, string persona) => Animo.JSON.Parse($@"{{
            ""schema_version"": ""1.5"",
            ""kinds"": [ {{ ""kind_id"": ""goblin"", {goblin} }}, {{ ""kind_id"": ""scout"", {scout} }} ],
            ""personas"": [ {{ ""agent_id"": ""goblin_01"", ""kind_ids"": [ ""goblin"", ""scout"" ], {persona}
                ""actions"": [ {{ ""id"": ""Flee"", ""need"": ""fear"", ""tier"": 2, ""exponent"": 1.0 }} ] }} ] }}");

        [Test] public void Case01_ThePictureOfTheReadme() {
            var root = rootOf(goblin: @"""needs"": { ""hunger"": 40, ""fear"": 70 }", scout: @"""needs"": { ""curiosity"": 80 }",
                persona: @"""needs"": { ""fear"": 55 },");
            var needs = Composer.Compose(root.personas[0], root).needs!.values;
            Assert.That(needs["hunger"], Is.EqualTo(40f));
            Assert.That(needs["fear"], Is.EqualTo(55f));
            Assert.That(needs["curiosity"], Is.EqualTo(80f));
        }

        [Test] public void Case02_TwoKindsGiveTheSameNeed_TheLastWins() {
            var root = rootOf(goblin: @"""needs"": { ""fear"": 70 }", scout: @"""needs"": { ""fear"": 0 }", persona: "");
            Assert.That(Composer.Compose(root.personas[0], root).needs!.values["fear"], Is.EqualTo(0f));
        }

        [Test] public void Case03_TheKindItselfIsNotChanged() {
            var root = rootOf(goblin: @"""needs"": { ""fear"": 70 }", scout: @"""rates"": { ""fear"": 1 }", persona: @"""needs"": { ""fear"": 55 },");
            Composer.Compose(root.personas[0], root);
            root.personas[0].needs = null;
            Assert.That(Composer.Compose(root.personas[0], root).needs!.values["fear"], Is.EqualTo(70f));
        }

        [Test] public void Case04_ANeedOfAKindOutsideTheRange_IsA005() {
            var root = rootOf(goblin: @"""needs"": { ""fear"": 101 }", scout: @"""rates"": { ""fear"": 1 }", persona: "");
            AssertResult.HasError(Validator.Validate(root), "A005");
        }

        [Test] public void Case05_ANeedGivenByAKind_IsNotCalledMissing() {
            var root = rootOf(
                goblin: @"""needs"": { ""hunger"": 40, ""fear"": 70 }, ""rates"": { ""hunger"": 1 },
                    ""influences"": [ { ""source"": ""hunger"", ""target"": ""fear"", ""coefficient"": 0.1 } ]",
                scout: @"""actions"": [ { ""id"": ""Eat"", ""need"": ""hunger"", ""tier"": 1, ""exponent"": 1.0 } ]",
                persona: @"""needs"": { ""fear"": 55 }, ""rates"": { ""hunger"": 2 },");
            var found = Validator.Validate(root).issues.Select(issue => issue.rule_id);
            Assert.That(found.Intersect(new[] { "A013", "A020a", "A020b", "A020c" }), Is.Empty);
        }

        [Test] public void Case06_ANeedGivenByNoOne_IsStillCalledMissing() {
            var root = rootOf(goblin: @"""needs"": { ""fear"": 70 }, ""rates"": { ""hunger"": 1 }", scout: @"""rates"": { ""fear"": 1 }", persona: "");
            AssertResult.HasWarning(Validator.Validate(root), "A020a");
        }
    }
}
