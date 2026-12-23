// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Linq;
using NUnit.Framework;
using Animo.Tests.EditMode.Helpers;

namespace Animo.Tests.EditMode.BootstrapperTests {
    /// <summary>
    /// With "Reload Domain" off, the Editor of Unity keeps static values from
    /// one Play to the next. So Animo clears its own at the start of each
    /// Play, before any scene is read (spec §10.6.5). A change of scene
    /// while the game runs clears nothing: an Agent that lives on past the
    /// change must still be on the list (Q-S118).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class StartOfPlayTests {
        const string FILE = @"{ ""schema_version"": ""1.5"", ""personas"": [ { ""agent_id"": ""agent_a"", ""binding"": {}, ""needs"": { ""frustration"": 10 },
            ""actions"": [ { ""id"": ""Sulk"", ""need"": ""frustration"", ""tier"": 2, ""exponent"": 1.0 } ] } ] }";

        static UnityBuild played() {
            var unity = new UnityBuild();
            unity.Awake("Animo.AnimoBootstrapper", ("_animo_json", unity.TextAsset(text: FILE)));
            unity.Awake("Animo.Agent", ("_persona_template_id", "agent_a"), ("_bus", unity.Bus()));
            return unity;
        }

        [Test] public void Case01_WhatTheLastPlayLeft_IsCleared() {
            var unity = played();
            Assert.That(unity.IsRegistered(agent_id: "agent_a_7"), Is.True);
            unity.StartOfPlay();
            Assert.That(unity.IsRegistered(agent_id: "agent_a_7"), Is.False);
            // The cache is empty too: with no Bootstrapper, an Agent is told so.
            Assert.That(() => unity.Awake("Animo.Agent", ("_persona_template_id", "agent_a"), ("_bus", unity.Bus())),
                Throws.Exception.With.Message.Contains("has not been called"));
        }

        [Test] public void Case02_TheNextPlay_RegistersWithNoWarning() {
            var unity = played();
            unity.StartOfPlay();
            unity.Awake("Animo.AnimoBootstrapper", ("_animo_json", unity.TextAsset(text: FILE)));
            unity.Awake("Animo.Agent", ("_persona_template_id", "agent_a"), ("_bus", unity.Bus()));
            Assert.That(unity.console, Is.Empty);
        }

        [Test] public void Case03_AChangeOfScene_ClearsNothing() {
            var unity = new UnityBuild();
            object bootstrapper = unity.Awake("Animo.AnimoBootstrapper", ("_animo_json", unity.TextAsset(text: FILE)));
            unity.Awake("Animo.Agent", ("_persona_template_id", "agent_a"), ("_bus", unity.Bus()));
            unity.Destroy(component: bootstrapper);
            Assert.That(unity.IsRegistered(agent_id: "agent_a_7"), Is.True);
        }
    }
}
