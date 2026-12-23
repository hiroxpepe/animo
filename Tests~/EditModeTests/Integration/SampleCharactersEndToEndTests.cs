// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Linq;
using NUnit.Framework;
using Animo.Core;
using Animo.Tests.EditMode.Helpers;

namespace Animo.Tests.EditMode.IntegrationTests {
    /// <summary>
    /// The samples `shiori.json` and `tanukichi.json` hold the forms of
    /// `docs/persona_design_spec.md` §6 (animo TASK-019).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class SampleCharactersEndToEndTests {
        static readonly string[] SHIORI    = { "Rest", "GoHome", "StayNear", "Study", "Write" };
        static readonly string[] TANUKICHI = { "Rest", "Restock", "Socialize", "HelpVillager", "Craft" };

        static string[] behaviorsOf(string file_name) => file_name == "shiori.json" ? SHIORI : TANUKICHI;

        [Test] public void Sample_OverAMinute_ShowsEveryOneOfItsFive(
            [Values("shiori.json", "tanukichi.json")] string file_name, [Values(30f, 40f, 50f)] float relief) {
            var shown = MinuteRun.Behaviors(root: MinuteRun.Load(file_name: file_name), relief: relief);
            var order = shown.Where((name, index) => index == 0 || shown[index - 1] != name);
            Console.WriteLine($"{file_name} {relief}: {string.Join(" ", order)}");
            Assert.That(shown.Distinct(), Is.EquivalentTo(behaviorsOf(file_name: file_name)));
        }

        [TestCase("shiori.json")]
        [TestCase("tanukichi.json")]
        public void Sample_HoldsOneNeedForEachStage_AndNoIdle(string file_name) {
            var root = MinuteRun.Load(file_name: file_name);
            var persona = Composer.Compose(root.personas[0], root);
            Assert.That(persona.actions!.Select(act => act.tier), Is.EquivalentTo(new[] { 1, 2, 3, 4, 5 }));
            Assert.That(persona.needs!.values.Count, Is.EqualTo(5));
            Assert.That(persona.needs!.values.Keys, Does.Not.Contain("idle"));
        }

        [TestCase("shiori.json")]
        [TestCase("tanukichi.json")]
        public void Sample_HasNoErrorInEitherStage(string file_name) {
            var root = MinuteRun.Load(file_name: file_name);
            AssertResult.IsClean(Validator.Validate(root));
            AssertResult.IsClean(Validator.ValidateStage2(Composer.Compose(root.personas[0], root)));
        }
    }
}
