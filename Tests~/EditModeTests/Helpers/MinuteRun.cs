// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using Animo.Core;
using Animo.Model;

namespace Animo.Tests.EditMode.Helpers {
    /// <summary>
    /// Runs a sample of `examples/` for a minute, as a game would: a deed
    /// held for 5 seconds quiets its own Need. A Need that nothing ever
    /// quiets goes to 100 and stays, and then one deed wins for good,
    /// whatever the numbers are.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class MinuteRun {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        public const float DELTA_TIME = 0.1f;
        const float DEED_TIME = 5f;
        const int STEPS = 600;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>Reads one file of `examples/`.</summary>
        public static Root Load(string file_name) =>
            JSON.Parse(File.ReadAllText(Path.Combine(TopFolder(), "examples", file_name)));

        /// <summary>Finds the top folder of the repository.</summary>
        public static string TopFolder() {
            string? folder = Directory.GetCurrentDirectory();
            while (folder != null && !File.Exists(Path.Combine(folder, "Scripts", "Const.cs")))
                folder = Directory.GetParent(folder)?.FullName;
            if (folder == null) throw new DirectoryNotFoundException("The top folder of the repository is not found.");
            return folder;
        }

        /// <summary>
        /// Gives back the behavior of each frame. `relief` is how much a deed
        /// quiets its Need; `event_need`, where given, goes up by
        /// `event_delta` at `event_time`.
        /// </summary>
        public static List<string> Behaviors(
            Root root, float relief, string? event_need = null, float event_delta = 0f, float event_time = 0f) {
            var persona = Composer.Compose(root.personas[0], root);
            var engine = new Animo.Core.Engine(persona);
            var need_of = new Dictionary<string, string>();
            foreach (var act in persona.actions!) need_of[act.id] = act.need;

            int event_step = (int) Math.Round(event_time / DELTA_TIME);
            var shown = new List<string>();
            string last = "";
            float held = 0f;
            for (int step = 0; step <= STEPS; step++) {
                if (event_need != null && step == event_step) engine.Affect(need: event_need, delta: event_delta);
                engine.Live(delta_time: step == 0 ? 0f : DELTA_TIME);
                if (engine.Behavior != last) { last = engine.Behavior; held = 0f; }
                shown.Add(last);
                held += DELTA_TIME;
                if (held >= DEED_TIME) { engine.Affect(need: need_of[last], delta: -relief); held = 0f; }
            }
            return shown;
        }
    }
}
