// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

#if UNITY_5_3_OR_NEWER

using UnityEngine;

namespace Animo {
    /// <summary>
    /// (v0.1.5, Q-S97) Unity scene-bootstrap MonoBehaviour for Animo.
    /// Pre-Q-S97 the spec described this class in §11.6.5 with full
    /// sample code, but no `Scripts/AnimoBootstrapper.cs` file existed
    /// in the repository — every spec reference to
    /// `Animo.AnimoBootstrapper` would have failed to resolve at compile
    /// time. Q-S97 ships the file with method declarations matching
    /// §11.6.5's signatures: Awake (loads JSON via Animo.JSON.Parse +
    /// initializes PersonaCache; Q-S76+Q-S29) and clearAtStartOfPlay
    /// (clears both PersonaCache and Store; Q-S58+Q-S78).
    ///
    /// The whole file is bracketed in `#if UNITY_5_3_OR_NEWER` so the
    /// headless dotnet test environment (which doesn't have UnityEngine)
    /// still compiles. Unity build pulls UnityEngine via the asmdef
    /// references (Q-S77).
    ///
    /// Usage: place a single instance of this MonoBehaviour in the
    /// initial scene with `[DefaultExecutionOrder(-1000)]` so its Awake
    /// runs before any Agent's Awake. Wire `_animo_json` to a TextAsset
    /// containing the JSON Root document.
    ///
    /// (Q-S58 + Q-S118) The clean-up runs at the start of a Play, before any
    /// scene is read. A change of scene must NOT wipe the global `Store`, because
    /// `DontDestroyOnLoad` Agents live on past it; so there is no OnDestroy here.
    /// An OnDestroy with the guard `!Application.isEditor || Application.isPlaying`
    /// was the first plan, but the Editor is still in Play while it leaves Play.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [DefaultExecutionOrder(-1000)]
    public sealed class AnimoBootstrapper : MonoBehaviour {
        [SerializeField] TextAsset? _animo_json = null;

        void Awake() {
            // (Q-S133) JSON parse failure contract — fail-loud per §11.6.5:
            // malformed JSON must propagate to Unity console, never be swallowed.
            if (_animo_json == null) {
                AnimoLog.Error("AnimoBootstrapper: _animo_json TextAsset is not assigned.");
                return;
            }
            Animo.Model.Root root;
            try {
                root = Animo.JSON.Parse(_animo_json.text);
            } catch (System.Exception ex) {
                AnimoLog.Error($"AnimoBootstrapper: failed to parse animo.json: {ex.Message}");
                throw;  // re-throw: keep Unity's exception dialog + full stack trace
            }
            Animo.PersonaCache.Initialize(root: root);
            // Tell the person who makes the game each fault of the file. The game goes on:
            // a template with a fault after the joining is turned down by its own Agent.
            AnimoLog.WriteFindings(findings: Animo.PersonaCache.TakeFindings());
        }

        // (Q-S58 + Q-S78) With "Reload Domain" off, the Editor keeps static values from
        // one Play to the next. In a built game this runs once, over nothing.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void clearAtStartOfPlay() {
            Animo.PersonaCache.ClearForTesting();
            Animo.Store.ResetForTesting();
        }
    }
}

#endif // UNITY_5_3_OR_NEWER
