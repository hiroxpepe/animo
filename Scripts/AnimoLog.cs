// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
#if UNITY_5_3_OR_NEWER
using UnityEngine;
#endif
using Animo.Core;

namespace Animo {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Animo's logging facade. In Unity it writes to the console; outside Unity
    /// a Warning and an Error go to the error output, and a plain line does not.
    /// (v0.1.5, Q-S73 + Q-S127) Error-severity log added for fail-loud paths.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class AnimoLog {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Fields

        /// <summary>
        /// (Q-S128) Optional test hook. When set, Warning/Error/Write calls invoke
        /// this delegate in addition to their normal output. Enables EditMode tests
        /// to assert that specific log messages were emitted (e.g. A031 runtime Warning)
        /// without coupling to Unity console or stdout capture.
        /// Reset to null between tests via [TearDown].
        /// </summary>
        public static Action<string, string>? OnLog = null;  // (level, message)

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        public static void Write(string message) {
            OnLog?.Invoke("Write", message);
#if UNITY_5_3_OR_NEWER
            Debug.Log(message);
#endif
        }

        public static void Warning(string message) {
            OnLog?.Invoke("Warning", message);
#if UNITY_5_3_OR_NEWER
            Debug.LogWarning(message);
#else
            System.Console.Error.WriteLine($"[Warning] {message}");
#endif
        }

        /// <summary>
        /// (v0.1.5, Q-S73 + Q-S127) Error-severity log. Wraps
        /// UnityEngine.Debug.LogError in editor/runtime; falls back to
        /// System.Console.Error.WriteLine in headless environments.
        /// </summary>
        public static void Error(string message) {
            OnLog?.Invoke("Error", message);
#if UNITY_5_3_OR_NEWER
            Debug.LogError(message);
#else
            System.Console.Error.WriteLine($"[Error] {message}");
#endif
        }

        /// <summary>
        /// Writes each finding of the Validator, one line for each, with its rule
        /// and its place. An Error is red in Unity, a Warning is yellow. An Info
        /// is a hint, and is written as a plain line.
        /// </summary>
        public static void WriteFindings(IReadOnlyList<Issue> findings) {
            for (int i = 0; i < findings.Count; i++) {
                var finding = findings[i];
                string line = $"[{finding.rule_id}] {finding.message} (at {finding.path})";
                if (finding.severity == Severity.Error) Error(message: line);
                else if (finding.severity == Severity.Warning) Warning(message: line);
                else Write(message: line);
            }
        }
    }
}
