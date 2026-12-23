// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Animo.Core;
using Animo.Model;
using Animo.Tests.EditMode.Helpers;

namespace Animo.Tests.EditMode.ValidatorTests {
    /// <summary>
    /// One field of `animo.json` is written down in the code, in the schema,
    /// and in the papers. These tests hold the three to one another, so a
    /// field put into one of them alone turns a test Red.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class SchemaAndCodeAgreeTests {
        static readonly (Type type, string definition)[] PAIRS = {
            (typeof(Root), ""), (typeof(Kind), "kind"), (typeof(Persona), "persona"), (typeof(NeedMeta), "need_meta"),
            (typeof(Suppression), "suppression"), (typeof(Influence), "influence"), (typeof(Animo.Model.Action), "action"),
            (typeof(Commitment), "commitment"), (typeof(Binding), "binding"), (typeof(Threshold), "threshold")
        };

        static IEnumerable<string> pairNames() => PAIRS.Select(pair => pair.type.Name);

        static IEnumerable<string> exampleFiles() =>
            Directory.GetFiles(Path.Combine(MinuteRun.TopFolder(), "examples"), "*.json").Select(path => Path.GetFileName(path)!);

        /// <summary>Each fenced JSON part of a paper that shows an agent, with the line it starts at.</summary>
        static IEnumerable<string> paperSamples() {
            foreach (var paper in new[] { "README.md", "docs/animo_spec.md" }) {
                string text = File.ReadAllText(Path.Combine(MinuteRun.TopFolder(), paper));
                foreach (Match match in Regex.Matches(text, "```json\n(.*?)\n```", RegexOptions.Singleline)) {
                    string body = match.Groups[1].Value;
                    // A part with "..." in it is a sketch, and not JSON.
                    if (body.Contains("...") || !(body.Contains("\"personas\"") || body.Contains("\"agent_id\""))) continue;
                    yield return $"{paper}:{text.Substring(0, match.Index).Count(letter => letter == '\n') + 1}";
                }
            }
        }

        static string specText() => File.ReadAllText(Path.Combine(MinuteRun.TopFolder(), "docs", "animo_spec.md"));

        static JObject paperSample(string place) {
            string[] parts = place.Split(':');
            string[] lines = File.ReadAllLines(Path.Combine(MinuteRun.TopFolder(), parts[0]));
            return JObject.Parse(string.Join("\n", lines.Skip(int.Parse(parts[1])).TakeWhile(line => !line.StartsWith("```"))));
        }

        [TestCaseSource(nameof(pairNames))]
        public void Case01_TheCodeAndTheSchemaHoldTheSameFields(string type_name) {
            var pair = PAIRS.Single(item => item.type.Name == type_name);
            var in_code = pair.type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(property => property.CanWrite && property.GetCustomAttribute<JsonIgnoreAttribute>() == null)
                .Select(property => property.Name);
            var schema = SchemaCheck.LoadSchema();
            var rule = pair.definition == "" ? schema : (JObject) schema["definitions"]![pair.definition]!;
            Assert.That(in_code, Is.EquivalentTo(((JObject) rule["properties"]!).Properties().Select(property => property.Name)));
        }

        [TestCaseSource(nameof(exampleFiles))]
        public void Case02_EachExampleFitsTheSchema(string file_name) {
            var value = JObject.Parse(File.ReadAllText(Path.Combine(MinuteRun.TopFolder(), "examples", file_name)));
            Assert.That(SchemaCheck.Faults(value: value), Is.Empty);
        }

        [TestCaseSource(nameof(exampleFiles))]
        public void Case03_EachExampleHasNoWarning(string file_name) {
            var root = MinuteRun.Load(file_name: file_name);
            var found = new List<Issue>(Validator.Validate(root).issues);
            foreach (var persona in root.personas)
                found.AddRange(Validator.ValidateStage2(Composer.Compose(persona, root)).issues);
            Assert.That(found.Select(issue => $"{issue.severity} {issue.rule_id} {issue.message}"), Is.Empty);
        }

        [TestCaseSource(nameof(paperSamples))]
        public void Case04_EachSampleInThePapersFitsTheSchema(string place) {
            var value = paperSample(place: place);
            Assert.That(SchemaCheck.Faults(value: value, definition: value.ContainsKey("personas") ? null : "persona"), Is.Empty);
        }

        [TestCaseSource(nameof(pairNames))]
        public void Case05_TheClassCardOfTheSpecHoldsTheFields(string type_name) {
            var type = PAIRS.Single(item => item.type.Name == type_name).type;
            var card = Regex.Match(specText(), $@"\n  class {type_name} \{{\n(.*?)\n  \}}", RegexOptions.Singleline);
            Assert.That(card.Success, Is.True, "no class card");
            var on_card = Regex.Matches(card.Groups[1].Value, @"\+\S.* (\w+)$", RegexOptions.Multiline).Select(match => match.Groups[1].Value);
            var in_code = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(property => property.CanWrite && property.GetCustomAttribute<JsonIgnoreAttribute>() == null)
                .Select(property => property.Name);
            Assert.That(on_card, Is.EquivalentTo(in_code));
        }

        [Test] public void Case06_EachConstIsInTheSpec() {
            string spec = specText();
            var missing = typeof(Const).GetFields(BindingFlags.Public | BindingFlags.Static)
                .Select(field => field.Name)
                .Where(name => !name.StartsWith("NEED_INDEX_") && !spec.Contains($"`{name}`"));
            Assert.That(missing, Is.Empty);
        }

        [TestCase(typeof(Animo.Core.Engine))]
        [TestCase(typeof(Store))]
        [TestCase(typeof(PersonaCache))]
        [TestCase(typeof(Issue))]
        [TestCase(typeof(ValidationResult))]
        public void Case07_EachPublicMemberIsInTheSpec(Type type) {
            string spec = specText();
            // The spec writes a property as `is_locked`, and the code as IsLocked.
            var missing = type.GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
                .Where(member => member is not MethodBase method || (!method.IsSpecialName && !method.IsConstructor))
                .Select(member => member.Name)
                .Where(name => !Regex.IsMatch(spec, $@"\b({name}|{Regex.Replace(name, "(?<=[a-z])(?=[A-Z])", "_").ToLowerInvariant()})\b"));
            Assert.That(missing, Is.Empty);
        }

        [TestCase("{ 'schema_version': '1.5', 'personas': [ { 'agent_id': 'a' } ] }", 0)]
        [TestCase("{ 'schema_version': '1.5', 'personas': [ { 'agent_id': 'a', 'not_known': 1 } ] }", 1)]
        [TestCase("{ 'schema_version': '9.9', 'personas': [ { 'agent_id': 'a' } ] }", 1)]
        [TestCase("{ 'schema_version': '1.5', 'personas': [] }", 1)]
        [TestCase("{ 'schema_version': '1.5', 'personas': [ { 'agent_id': 'Not Right' } ] }", 1)]
        [TestCase("{ 'schema_version': '1.5', 'personas': [ { 'agent_id': 'a', 'needs': { 'fear': 'high' } } ] }", 1)]
        [TestCase("{ 'personas': [ { } ] }", 2)]
        public void Case08_TheCheckItselfSeesAFault(string text, int fault_count) {
            Assert.That(SchemaCheck.Faults(value: JObject.Parse(text)).Count, Is.EqualTo(fault_count));
        }
    }
}
