// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Animo.Core;
using Animo.Model;
using Animo.Tests.EditMode.Helpers;

namespace Animo.Tests.EditMode.ValidatorTests {
    /// <summary>
    /// One row for each way a rule of spec §12.1 can fire. Each row takes the
    /// same faultless file, breaks one thing, and asks for that one rule and
    /// no other; then it goes only as far as the rule lets it, and asks that
    /// the rule says nothing. A rule in the code with no row turns a test Red.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class RuleTableTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The faultless file

        const string FAULTLESS = @"{ ""schema_version"": ""1.5"",
            ""kinds"": [ { ""kind_id"": ""scout"", ""rates"": { ""fear"": -1 },
                ""actions"": [ { ""id"": ""Flee"", ""need"": ""fear"", ""tier"": 2, ""exponent"": 1.0 } ] } ],
            ""personas"": [ { ""agent_id"": ""agent_a"", ""kind_ids"": [ ""scout"" ],
                ""needs"": { ""hunger"": 40, ""fear"": 20, ""frustration"": 0 }, ""rates"": { ""hunger"": 1 },
                ""suppression"": { ""tier2"": 0.2 },
                ""influences"": [ { ""source"": ""frustration"", ""target"": ""fear"", ""coefficient"": 0.3 } ],
                ""actions"": [ { ""id"": ""Eat"", ""need"": ""hunger"", ""tier"": 1, ""exponent"": 1.0 },
                             { ""id"": ""Sulk"", ""need"": ""frustration"", ""tier"": 2, ""exponent"": 1.0 } ],
                ""commitment"": { ""bonus"": 5 },
                ""binding"": { ""on_action_change"": ""{agent_id}_{behavior}"", ""thresholds"": [
                    { ""need"": ""fear"", ""trigger_threshold"": 80, ""reset_threshold"": 70, ""trigger"": ""{agent_id}_fear"" } ] } } ] }";

        /// <summary>A rule, the way it fires, the file that breaks it, and the last file it lets by.</summary>
        sealed class Row {
            public Row(string rule_id, Severity severity, string way, Action<JObject> broken, Action<JObject> allowed) {
                this.rule_id = rule_id; this.severity = severity; this.way = way; this.broken = broken; this.allowed = allowed;
            }

            public string rule_id { get; }
            public Severity severity { get; }
            public string way { get; }
            public Action<JObject> broken { get; }
            public Action<JObject> allowed { get; }
            public string name => $"{rule_id} {way}";
        }

        static JObject kind(JObject file) => (JObject) file["kinds"]![0]!;
        static JObject persona(JObject file) => (JObject) file["personas"]![0]!;
        static JObject action(JObject file, int index = 0) => (JObject) persona(file)["actions"]![index]!;
        static JObject threshold(JObject file) => (JObject) persona(file)["binding"]!["thresholds"]![0]!;
        static JArray list(string text) => JArray.Parse(text);

        static void trigger(JObject file, JToken value) { threshold(file).Remove("reset_threshold"); threshold(file)["trigger_threshold"] = value; }

        static void secondThreshold(JObject file, float value) {
            var more = (JObject) threshold(file).DeepClone();
            more["trigger_threshold"] = value;
            ((JArray) persona(file)["binding"]!["thresholds"]!).Add(more);
        }

        static void secondOf(JObject file, string group, string id_field, string id) {
            var more = (JObject) file[group]![0]!.DeepClone();
            more[id_field] = id;
            ((JArray) file[group]!).Add(more);
        }

        static void bothTiers(JObject file, int tier) { action(file, 0)["tier"] = tier; action(file, 1)["tier"] = tier; }

        static readonly string LONGEST = new string('a', 128);

        static readonly Row[] ROWS = {
            new Row("A000", Severity.Error, "empty", f => f["schema_version"] = "", f => f["schema_version"] = "1.3"),
            new Row("A000", Severity.Error, "left out", f => f.Remove("schema_version"), f => f["schema_version"] = "1.4"),
            new Row("A001", Severity.Error, "no item", f => f["personas"] = new JArray(), f => { }),
            new Row("A001", Severity.Error, "null", f => f["personas"] = null, f => { }),
            new Row("A002", Severity.Error, "form", f => persona(f)["agent_id"] = "Not Right", f => persona(f)["agent_id"] = "a_1"),
            new Row("A002", Severity.Error, "empty", f => persona(f)["agent_id"] = "", f => persona(f)["agent_id"] = "a"),
            new Row("A002", Severity.Error, "too long", f => persona(f)["agent_id"] = LONGEST + "a", f => persona(f)["agent_id"] = LONGEST),
            new Row("A002", Severity.Error, "twice", f => secondOf(f, "personas", "agent_id", "agent_a"), f => secondOf(f, "personas", "agent_id", "agent_b")),
            new Row("A003", Severity.Error, "form", f => secondOf(f, "kinds", "kind_id", "Not Right"), f => secondOf(f, "kinds", "kind_id", "k_1")),
            new Row("A003", Severity.Error, "empty", f => secondOf(f, "kinds", "kind_id", ""), f => secondOf(f, "kinds", "kind_id", "k")),
            new Row("A003", Severity.Error, "too long", f => secondOf(f, "kinds", "kind_id", LONGEST + "a"), f => secondOf(f, "kinds", "kind_id", LONGEST)),
            new Row("A003", Severity.Error, "twice", f => secondOf(f, "kinds", "kind_id", "scout"), f => secondOf(f, "kinds", "kind_id", "scout_b")),
            new Row("A004", Severity.Error, "no such kind", f => persona(f)["kind_ids"] = list("['scout','ghost']"), f => persona(f)["kind_ids"] = list("['scout']")),
            new Row("A005", Severity.Error, "above", f => persona(f)["needs"]!["hunger"] = 100.1, f => persona(f)["needs"]!["hunger"] = 100),
            new Row("A005", Severity.Error, "below", f => persona(f)["needs"]!["hunger"] = -0.1, f => persona(f)["needs"]!["hunger"] = 0),
            new Row("A005", Severity.Error, "NaN", f => persona(f)["needs"]!["hunger"] = double.NaN, f => { }),
            new Row("A005", Severity.Error, "of a kind", f => kind(f)["needs"] = JObject.Parse("{'fear':101}"), f => kind(f)["needs"] = JObject.Parse("{'fear':100}")),
            new Row("A005", Severity.Error, "rate NaN", f => persona(f)["rates"]!["hunger"] = double.NaN, f => persona(f)["rates"]!["hunger"] = -500),
            new Row("A005", Severity.Error, "multiplier NaN", f => persona(f)["needs_meta"] = new JObject { ["fear"] = new JObject { ["tier"] = 2, ["decay_multiplier"] = double.NaN } },
                f => persona(f)["needs_meta"] = JObject.Parse("{'fear':{'tier':2,'decay_multiplier':3}}")),
            new Row("A006", Severity.Error, "above", f => persona(f)["suppression"]!["tier3"] = 1.01, f => persona(f)["suppression"]!["tier3"] = 1),
            new Row("A006", Severity.Error, "below", f => persona(f)["suppression"]!["tier3"] = -0.01, f => persona(f)["suppression"]!["tier3"] = 0),
            new Row("A006", Severity.Error, "NaN", f => persona(f)["suppression"]!["tier5"] = double.NaN, f => { }),
            new Row("A007", Severity.Error, "above", f => action(f)["tier"] = 6, f => action(f)["tier"] = 5),
            new Row("A007", Severity.Error, "below", f => action(f)["tier"] = 0, f => action(f)["tier"] = 1),
            new Row("A008", Severity.Error, "above", f => action(f)["exponent"] = 5.1, f => action(f)["exponent"] = 5),
            new Row("A008", Severity.Error, "below", f => action(f)["exponent"] = 0.09, f => action(f)["exponent"] = 0.1),
            new Row("A008", Severity.Error, "NaN", f => action(f)["exponent"] = double.NaN, f => { }),
            new Row("A009", Severity.Error, "empty", f => action(f)["id"] = "", f => action(f)["id"] = "E"),
            new Row("A010", Severity.Error, "above", f => trigger(f, 100.1), f => trigger(f, 100)),
            new Row("A010", Severity.Error, "zero", f => trigger(f, 0), f => trigger(f, 0.01)),
            new Row("A010", Severity.Error, "NaN", f => trigger(f, double.NaN), f => trigger(f, 50)),
            new Row("A011a", Severity.Error, "no kind and no action", f => { persona(f).Remove("kind_ids"); persona(f).Remove("actions"); }, f => persona(f).Remove("kind_ids")),
            new Row("A012", Severity.Error, "above", f => persona(f)["influences"]![0]!["coefficient"] = 1.01, f => persona(f)["influences"]![0]!["coefficient"] = 1),
            new Row("A012", Severity.Error, "below", f => persona(f)["influences"]![0]!["coefficient"] = -1.01, f => persona(f)["influences"]![0]!["coefficient"] = -1),
            new Row("A012", Severity.Error, "NaN", f => persona(f)["influences"]![0]!["coefficient"] = double.NaN, f => { }),
            new Row("A013", Severity.Warning, "rate of no Need", f => persona(f)["rates"]!["ghost_need"] = 1, f => persona(f)["rates"]!["fear"] = 1),
            new Row("A014", Severity.Error, "mark not known", f => persona(f)["binding"]!["on_action_change"] = "{nope}", f => persona(f)["binding"]!["on_action_change"] = "{behavior}"),
            new Row("A015", Severity.Error, "mark not known", f => threshold(f)["trigger"] = "{behavior}", f => threshold(f)["trigger"] = "plain"),
            new Row("A016", Severity.Warning, "no binding", f => persona(f).Remove("binding"), f => { kind(f)["binding"] = persona(f)["binding"]!.DeepClone(); persona(f).Remove("binding"); }),
            new Row("A019", Severity.Warning, "near a standard name", f => persona(f)["needs"]!["hungr"] = 1, f => persona(f)["needs"]!["oxygen"] = 1),
            new Row("A020a", Severity.Warning, "rate of no Need", f => kind(f)["rates"]!["ghost_need"] = 1, f => kind(f)["rates"]!["hunger"] = 1),
            new Row("A020b", Severity.Warning, "source of no Need", f => kind(f)["influences"] = list("[{'source':'ghost_need','target':'hunger','coefficient':0.1}]"),
                f => kind(f)["influences"] = list("[{'source':'fear','target':'hunger','coefficient':0.1}]")),
            new Row("A020b", Severity.Warning, "target of no Need", f => kind(f)["influences"] = list("[{'source':'hunger','target':'ghost_need','coefficient':0.1}]"),
                f => { kind(f)["needs"] = JObject.Parse("{'ghost_need':1}"); kind(f)["influences"] = list("[{'source':'hunger','target':'ghost_need','coefficient':0.1}]"); }),
            new Row("A020c", Severity.Warning, "action of no Need", f => kind(f)["actions"]![0]!["need"] = "ghost_need", f => kind(f)["actions"]![0]!["need"] = "hunger"),
            new Row("A021", Severity.Error, "not known", f => f["schema_version"] = "1.2", f => f["schema_version"] = "1.4"),
            new Row("A022", Severity.Error, "empty", f => action(f)["need"] = "", f => action(f)["need"] = "fear"),
            new Row("A023", Severity.Error, "the same", f => threshold(f)["reset_threshold"] = 80, f => threshold(f)["reset_threshold"] = 79.9),
            new Row("A023", Severity.Error, "NaN", f => threshold(f)["reset_threshold"] = double.NaN, f => threshold(f).Remove("reset_threshold")),
            new Row("A024", Severity.Warning, "idle at a low tier", f => { action(f, 1)["need"] = "idle"; action(f, 1)["tier"] = 4; }, f => { action(f, 1)["need"] = "idle"; action(f, 1)["tier"] = 5; }),
            new Row("A025", Severity.Error, "in one persona", f => ((JArray) persona(f)["influences"]!).Add(JObject.Parse("{'source':'fear','target':'frustration','coefficient':0.1}")),
                f => ((JArray) persona(f)["influences"]!).Add(JObject.Parse("{'source':'fear','target':'hunger','coefficient':0.1}"))),
            new Row("A025", Severity.Error, "made by the joining", f => kind(f)["influences"] = list("[{'source':'fear','target':'frustration','coefficient':0.1}]"),
                f => kind(f)["influences"] = list("[{'source':'fear','target':'hunger','coefficient':0.1}]")),
            new Row("A028", Severity.Error, "below", f => persona(f)["commitment"]!["bonus"] = -0.1, f => persona(f)["commitment"]!["bonus"] = 0),
            new Row("A028", Severity.Error, "above", f => persona(f)["commitment"]!["bonus"] = 50.1, f => persona(f)["commitment"]!["bonus"] = 30),
            new Row("A028", Severity.Warning, "high", f => persona(f)["commitment"]!["bonus"] = 30.1, f => persona(f)["commitment"]!["bonus"] = 30),
            new Row("A028", Severity.Error, "NaN", f => persona(f)["commitment"]!["bonus"] = double.NaN, f => { }),
            new Row("A029", Severity.Warning, "two actions and no commitment", f => persona(f).Remove("commitment"), f => { persona(f).Remove("commitment"); action(f, 1).Remove(); }),
            new Row("A030", Severity.Warning, "no frustration", f => { persona(f).Remove("influences"); action(f, 1).Remove(); }, f => action(f, 1).Remove()),
            new Row("A032", Severity.Info, "no low action", f => bothTiers(f, 3), f => bothTiers(f, 2)),
            new Row("A033", Severity.Warning, "twice", f => persona(f)["kind_ids"] = list("['scout','scout']"), f => { secondOf(f, "kinds", "kind_id", "scout_b"); persona(f)["kind_ids"] = list("['scout','scout_b']"); }),
            new Row("A034", Severity.Error, "below", f => threshold(f)["reset_threshold"] = -0.1, f => threshold(f)["reset_threshold"] = 0),
            new Row("A036", Severity.Error, "no action after the joining", f => { kind(f).Remove("actions"); persona(f).Remove("actions"); }, f => persona(f).Remove("actions")),
            new Row("A037", Severity.Warning, "two into one Need", f => kind(f)["influences"] = list("[{'source':'hunger','target':'fear','coefficient':0.1}]"),
                f => kind(f)["influences"] = list("[{'source':'frustration','target':'fear','coefficient':0.1}]")),
            new Row("A038", Severity.Error, "tier outside", f => persona(f)["needs_meta"] = JObject.Parse("{'fear':{'tier':6}}"), f => persona(f)["needs_meta"] = JObject.Parse("{'fear':{'tier':2}}")),
            new Row("A038", Severity.Warning, "not the standard tier", f => persona(f)["needs_meta"] = JObject.Parse("{'fear':{'tier':3}}"), f => persona(f)["needs_meta"] = JObject.Parse("{'fear':{'tier':2}}")),
            new Row("A038", Severity.Warning, "used by nothing", f => persona(f)["needs_meta"] = JObject.Parse("{'ghost_need':{'tier':3}}"),
                f => { persona(f)["needs"]!["ghost_need"] = 1; persona(f)["needs_meta"] = JObject.Parse("{'ghost_need':{'tier':3}}"); }),
            new Row("A039", Severity.Warning, "near one another", f => secondThreshold(f, 81f), f => secondThreshold(f, 81.1f)),
            new Row("A040", Severity.Error, "the same id twice", f => action(f, 1)["id"] = "Eat", f => action(f, 1)["id"] = "Flee"),
            new Row("A041", Severity.Error, "above", f => persona(f)["sense_of_direction"] = 1.01, f => persona(f)["sense_of_direction"] = 1),
            new Row("A041", Severity.Error, "NaN", f => kind(f)["sense_of_direction"] = double.NaN, f => kind(f)["sense_of_direction"] = 0)
        };

        /// <summary>Rules with no row, and why.</summary>
        static readonly Dictionary<string, string> NO_ROW = new Dictionary<string, string> {
            ["A011b"] = "it allows, and never fires", ["A017"] = "past its own use", ["A018"] = "part of A002 and A003",
            ["A026"] = "a fixed form of the sum", ["A027"] = "a fixed form of the sum",
            ["A031"] = "the Engine gives it, while running", ["A035"] = "no JSON can come to it; see Case05"
        };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // How a file is read

        /// <summary>Stage 2 runs only where stage 1 finds no Error.</summary>
        static List<string> found(Action<JObject> change) {
            var file = JObject.Parse(FAULTLESS);
            change(file);
            var root = JSON.Parse(file.ToString());
            var result = Validator.Validate(root);
            var all = new List<Issue>(result.issues);
            if (!result.has_errors)
                foreach (var item in root.personas) all.AddRange(Validator.ValidateStage2(Composer.Compose(item, root)).issues);
            return all.Select(issue => $"{issue.rule_id} {issue.severity}").Distinct().ToList();
        }

        static IEnumerable<string> rowNames() => ROWS.Select(row => row.name);

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Tests

        [Test] public void Case01_TheFaultlessFile_GivesNothing() {
            Assert.That(found(file => { }), Is.Empty);
            Assert.That(SchemaCheck.Faults(value: JObject.Parse(FAULTLESS)), Is.Empty);
        }

        [TestCaseSource(nameof(rowNames))]
        public void Case02_TheBrokenFile_GivesThatRuleAlone(string name) {
            var row = ROWS.Single(item => item.name == name);
            Assert.That(found(row.broken), Is.EqualTo(new[] { $"{row.rule_id} {row.severity}" }));
        }

        [TestCaseSource(nameof(rowNames))]
        public void Case03_TheLastFileTheRuleLetsBy_DoesNotGiveIt(string name) {
            var row = ROWS.Single(item => item.name == name);
            Assert.That(found(row.allowed).Where(line => line.StartsWith(row.rule_id + " ")), Is.Empty);
        }

        [Test] public void Case04_EachRuleOfTheSpecAndOfTheCode_HasARow() {
            string top = MinuteRun.TopFolder();
            var in_spec = Regex.Matches(File.ReadAllText(Path.Combine(top, "docs", "animo_spec.md")), @"^\| \*\*(A\d{3}[a-c]?)\*\* ", RegexOptions.Multiline)
                .Select(match => match.Groups[1].Value);
            var in_code = Regex.Matches(File.ReadAllText(Path.Combine(top, "Scripts", "Core", "Validator.cs")), @"rule_id: ""(A\d{3}[a-c]?)""")
                .Select(match => match.Groups[1].Value).Distinct();
            var covered = ROWS.Select(row => row.rule_id).Concat(NO_ROW.Keys).Distinct().ToList();
            Assert.That(in_spec, Is.EquivalentTo(covered), "the spec");
            Assert.That(in_code.Except(covered), Is.Empty, "the code");
        }

        [Test] public void Case05_A035_ATriggerNotAboveItsReset_AfterTheJoining() {
            var root = JSON.Parse(FAULTLESS);
            var composed = Composer.Compose(root.personas[0], root);
            composed.binding!.thresholds[0].reset_threshold = 80f;
            Assert.That(Validator.ValidateStage2(composed).issues.Select(issue => issue.rule_id), Is.EqualTo(new[] { "A035" }));
            composed.binding!.thresholds[0].reset_threshold = 79.9f;
            Assert.That(Validator.ValidateStage2(composed).issues, Is.Empty);
        }

        [TestCase(30f, false)]
        [TestCase(30.1f, true)]
        public void Case06_A031_ALongLock_WhileRunning(float duration, bool is_told) {
            var root = JSON.Parse(FAULTLESS);
            var engine = new Animo.Core.Engine(Composer.Compose(root.personas[0], root));
            var told = new List<string>();
            AnimoLog.OnLog = (level, message) => told.Add($"{level} {message}");
            try { engine.Lock(duration: duration); } finally { AnimoLog.OnLog = null; }
            Assert.That(told.Any(line => line.StartsWith("Warning [A031]")), Is.EqualTo(is_told));
        }
    }
}
