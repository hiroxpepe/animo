// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Animo.Tests.EditMode.Helpers {
    /// <summary>
    /// Builds `Scripts/` the way Unity 6 does, in C# 9 with `UNITY_5_3_OR_NEWER` set,
    /// against small stand-ins for the parts of Unity and Germio it calls.
    /// So the files inside `#if UNITY_5_3_OR_NEWER` are built and run by a
    /// test too. The stand-in of the console keeps each line it is given.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class UnityBuild {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const string STAND_INS = @"
            namespace UnityEngine {
                public class Object { public string name = ""npc""; public int GetInstanceID() => 7; }
                public class MonoBehaviour : Object { public bool enabled = true; }
                public class TextAsset : Object { public TextAsset(string text) { this.text = text; } public string text { get; } }
                public class Animator : Object { public void Play(string stateName) { } }
                public class SerializeField : System.Attribute { }
                public class DefaultExecutionOrder : System.Attribute { public DefaultExecutionOrder(int order) { } }
                public enum RuntimeInitializeLoadType { SubsystemRegistration, AfterSceneLoad }
                public class RuntimeInitializeOnLoadMethodAttribute : System.Attribute {
                    public RuntimeInitializeOnLoadMethodAttribute(RuntimeInitializeLoadType loadType) { this.loadType = loadType; }
                    public RuntimeInitializeLoadType loadType { get; }
                }
                public static class Application { public static bool isEditor = true; public static bool isPlaying = true; }
                public static class Time { public static float deltaTime = 0.1f; }
                public static class Debug {
                    public static readonly System.Collections.Generic.List<string> Lines = new System.Collections.Generic.List<string>();
                    public static void Log(object message) => Lines.Add(""Log "" + message);
                    public static void LogWarning(object message) => Lines.Add(""Warning "" + message);
                    public static void LogError(object message) => Lines.Add(""Error "" + message);
                }
            }
            namespace Germio {
                public class Bus {
                    public readonly System.Collections.Generic.List<string> Published = new System.Collections.Generic.List<string>();
                    public void Publish(string signal_id) => Published.Add(signal_id);
                }
            }
            namespace Germio.Systems { public class StandIn { } }";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Fields

        static readonly Lazy<byte[]> IMAGE = new Lazy<byte[]>(build);

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Fields

        readonly Assembly _assembly = Assembly.Load(IMAGE.Value);

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>Each line the console was given, with its level first.</summary>
        public List<string> console =>
            (List<string>) typeOf("UnityEngine.Debug").GetField("Lines")!.GetValue(null)!;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Makes a component, fills its Inspector fields, and runs its Awake.</summary>
        public object Awake(string type_name, params (string field, object? value)[] fields) {
            var type = typeOf(type_name);
            object component = Activator.CreateInstance(type)!;
            foreach (var (field, value) in fields)
                type.GetField(field, BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(component, value);
            try {
                type.GetMethod("Awake", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(component, null);
            } catch (TargetInvocationException thrown) {
                throw thrown.InnerException!;
            }
            return component;
        }

        /// <summary>Runs what Unity runs at the start of a Play, before any scene is read.</summary>
        public void StartOfPlay() {
            const BindingFlags ANY = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
            foreach (var method in _assembly.GetTypes().SelectMany(type => type.GetMethods(ANY)))
                if (method.GetCustomAttributes().Any(mark => mark.GetType().Name == "RuntimeInitializeOnLoadMethodAttribute" &&
                        mark.GetType().GetProperty("loadType")!.GetValue(mark)!.ToString() == "SubsystemRegistration"))
                    method.Invoke(null, null);
        }

        /// <summary>Runs the OnDestroy of a component, where it has one.</summary>
        public void Destroy(object component) =>
            component.GetType().GetMethod("OnDestroy", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(component, null);

        public bool IsRegistered(string agent_id) {
            var store = typeOf("Animo.Store");
            object instance = store.GetProperty("Instance")!.GetValue(null)!;
            return (bool) store.GetMethod("IsRegistered")!.Invoke(instance, new object[] { agent_id })!;
        }

        public object TextAsset(string text) => Activator.CreateInstance(typeOf("UnityEngine.TextAsset"), text)!;

        public object Bus() => Activator.CreateInstance(typeOf("Germio.Bus"))!;

        /// <summary>Each signal this Bus was given, in order.</summary>
        public static List<string> Published(object bus) =>
            (List<string>) bus.GetType().GetField("Published")!.GetValue(bus)!;

        /// <summary>Runs the Update of a component, as each frame of Unity does (0.1 seconds for each).</summary>
        public static void Update(object component, int frames = 1) {
            var update = component.GetType().GetMethod("Update", BindingFlags.NonPublic | BindingFlags.Instance)!;
            for (int i = 0; i < frames; i++) update.Invoke(component, null);
        }

        /// <summary>Holds the behavior of an Agent, through its own Engine.</summary>
        public void Lock(object agent, float duration, string mode) {
            object engine = agent.GetType().GetField("_engine", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(agent)!;
            engine.GetType().GetMethod("Lock")!.Invoke(engine, new[] { duration, Enum.Parse(typeOf("Animo.Core.LockMode"), mode) });
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        Type typeOf(string name) => _assembly.GetType(name, throwOnError: true)!;

        static byte[] build() {
            var options = CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.CSharp9)
                .WithPreprocessorSymbols("UNITY_5_3_OR_NEWER");
            string scripts = Path.Combine(MinuteRun.TopFolder(), "Scripts");
            string out_folder = $"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}";
            var trees = Directory.GetFiles(scripts, "*.cs", SearchOption.AllDirectories)
                .Where(path => !path.Contains(out_folder))
                .Select(path => CSharpSyntaxTree.ParseText(File.ReadAllText(path), options, path))
                .Append(CSharpSyntaxTree.ParseText(STAND_INS, options));
            var references = ((string) AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
                .Where(path => !Path.GetFileName(path).StartsWith("Animo"))
                .Select(path => MetadataReference.CreateFromFile(path));
            var compilation = CSharpCompilation.Create("Animo.AsUnityBuildsIt", trees, references,
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
            using var stream = new MemoryStream();
            var result = compilation.Emit(stream);
            if (!result.Success)
                throw new InvalidOperationException(string.Join("\n", result.Diagnostics.Where(item => item.Severity == DiagnosticSeverity.Error)));
            return stream.ToArray();
        }
    }
}
