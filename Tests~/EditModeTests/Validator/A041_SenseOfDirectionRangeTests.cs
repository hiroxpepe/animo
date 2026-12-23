// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.IO;
using NUnit.Framework;
using Animo.Core;
using Animo.Model;
using Animo.Tests.EditMode.Helpers;
using static Animo.Tests.EditMode.Helpers.Fixture;

namespace Animo.Tests.EditMode.ValidatorTests {
    /// <summary>
    /// A041 (spec §12.1): `sense_of_direction` of a Kind and of a Persona,
    /// where given, is in 0.0 to 1.0. Outside it, or not a number, is an
    /// Error in stage 1. A value left out is no fault.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class A041_SenseOfDirectionRangeTests {
        static ValidationResult validatePersona(float? value) {
            var root = MinimalRoot();
            root.personas[0].sense_of_direction = value;
            return Validator.Validate(root);
        }

        static ValidationResult validateKind(float? value) {
            var root = MinimalRoot();
            root.kinds.Add(new Kind { kind_id = "scout", sense_of_direction = value });
            return Validator.Validate(root);
        }

        static string repoRoot() {
            string? folder = Directory.GetCurrentDirectory();
            while (folder != null && !File.Exists(Path.Combine(folder, "Scripts", "Const.cs")))
                folder = Directory.GetParent(folder)?.FullName;
            return folder ?? Directory.GetCurrentDirectory();
        }

        [TestCase(-0.01f)]
        [TestCase(1.01f)]
        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        [TestCase(float.NegativeInfinity)]
        public void Case01_OutsideTheRange_IsError(float value) {
            AssertResult.HasError(validatePersona(value: value), "A041");
            AssertResult.HasError(validateKind(value: value), "A041");
        }

        [TestCase(0.0f)]
        [TestCase(0.5f)]
        [TestCase(1.0f)]
        [TestCase(null)]
        public void Case02_InsideTheRangeOrLeftOut_IsNoFault(float? value) {
            Assert.That(validatePersona(value: value).HasRule("A041"), Is.False);
            Assert.That(validateKind(value: value).HasRule("A041"), Is.False);
        }

        [Test] public void Case03_Schema_TakesTheValueOnKindAndPersona() {
            var schema = Newtonsoft.Json.Linq.JObject.Parse(
                File.ReadAllText(Path.Combine(repoRoot(), "Schemas", "animo.schema.json")));
            foreach (var owner in new[] { "kind", "persona" }) {
                var reference = schema.SelectToken($"definitions.{owner}.properties.sense_of_direction.$ref");
                Assert.That((string?) reference, Is.EqualTo("#/definitions/sense_of_direction"), owner);
            }
            Assert.That((string?) schema.SelectToken("definitions.sense_of_direction.type"), Is.EqualTo("number"));
        }
    }
}
