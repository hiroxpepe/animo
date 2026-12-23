// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Animo.Tests.EditMode.Helpers;

namespace Animo.Tests.EditMode.BootstrapperTests {
    /// <summary>
    /// A fault in `animo.json` has to come to the eyes of the person who
    /// makes the game (spec §10.6.5): from the Validator, by way of
    /// `PersonaCache` and `AnimoLog`, to the console of Unity.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class MessagesReachTheConsoleTests {
        static string file(string needs, string binding = @"""binding"": {},") => $@"{{ ""schema_version"": ""1.5"", ""personas"": [ {{
            ""agent_id"": ""agent_a"", ""needs"": {{ {needs} }}, {binding} ""commitment"": {{ ""bonus"": 5 }},
            ""actions"": [ {{ ""id"": ""Sulk"", ""need"": ""frustration"", ""tier"": 2, ""exponent"": 1.0 }} ] }} ] }}";

        const string GOOD = @"""frustration"": 10";

        static UnityBuild started(string text) {
            var unity = new UnityBuild();
            unity.Awake("Animo.AnimoBootstrapper", ("_animo_json", unity.TextAsset(text: text)));
            return unity;
        }

        static void agentWakes(UnityBuild unity, string template_id = "agent_a") =>
            unity.Awake("Animo.Agent", ("_persona_template_id", template_id), ("_bus", unity.Bus()));

        [Test] public void Case01_AGoodFile_WritesNothing() {
            var unity = started(text: file(needs: GOOD));
            agentWakes(unity: unity);
            Assert.That(unity.console, Is.Empty);
        }

        [Test] public void Case02_AnError_IsWrittenRed_WithItsRuleAndPlace() {
            var unity = started(text: file(needs: @"""frustration"": 101"));
            Assert.That(unity.console.Count, Is.EqualTo(1));
            Assert.That(unity.console[0], Does.StartWith("Error ").And.Contain("A005").And.Contain("personas[0].needs"));
        }

        [Test] public void Case03_AWarning_IsWrittenYellow() {
            var unity = started(text: file(needs: GOOD, binding: ""));
            Assert.That(unity.console.Count, Is.EqualTo(1));
            Assert.That(unity.console[0], Does.StartWith("Warning ").And.Contain("A016"));
        }

        [Test] public void Case04_AFindingAfterTheJoining_IsWrittenOnce_ForManyAgents() {
            var unity = started(text: file(needs: GOOD + @", ""hungr"": 1"));
            Assert.That(unity.console, Is.Empty);
            for (int i = 0; i < 3; i++) agentWakes(unity: unity);
            Assert.That(unity.console.Count(line => line.StartsWith("Warning ") && line.Contains("A019")), Is.EqualTo(1));
        }

        [Test] public void Case05_AFileThatCannotBeRead_IsWritten_AndThrown() {
            var unity = new UnityBuild();
            Assert.That(() => unity.Awake("Animo.AnimoBootstrapper", ("_animo_json", unity.TextAsset(text: "{ not json"))), Throws.Exception);
            Assert.That(unity.console.Single(), Does.StartWith("Error ").And.Contain("failed to parse"));
        }

        [Test] public void Case06_ATemplateThatIsNotThere_IsWrittenRed_Once() {
            var unity = started(text: file(needs: GOOD));
            agentWakes(unity: unity, template_id: "ghost");
            Assert.That(unity.console.Single(), Does.StartWith("Error ").And.Contain("ghost"));
        }

        [Test] public void Case07_OutsideUnity_AWarningAndAnErrorGoToTheErrorOutput() {
            var kept = Console.Error;
            var written = new StringWriter();
            Console.SetError(written);
            try {
                AnimoLog.Write(message: "plain");
                AnimoLog.Warning(message: "care");
                AnimoLog.Error(message: "bad");
            } finally {
                Console.SetError(kept);
            }
            string[] lines = written.ToString().Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
            Assert.That(lines, Is.EqualTo(new[] { "[Warning] care", "[Error] bad" }));
        }
    }
}
