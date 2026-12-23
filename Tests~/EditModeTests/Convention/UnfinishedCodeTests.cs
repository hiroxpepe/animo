// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Animo.Tests.EditMode.Helpers;

namespace Animo.Tests.EditMode.Convention {
    /// <summary>
    /// Finds a part of `Scripts/` that is only words: a method with nothing in
    /// it, a fixed value nothing reads, a note that says a thing is still to
    /// be built, and a package the code needs but does not name.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class UnfinishedCodeTests {
        static readonly string TOP = MinuteRun.TopFolder();

        static List<(string name, SyntaxNode tree)> sources() {
            var options = CSharpParseOptions.Default.WithPreprocessorSymbols("UNITY_5_3_OR_NEWER");
            string out_folder = $"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}";
            return Directory.GetFiles(Path.Combine(TOP, "Scripts"), "*.cs", SearchOption.AllDirectories)
                .Where(path => !path.Contains(out_folder))
                .Select(path => (Path.GetFileName(path)!, CSharpSyntaxTree.ParseText(File.ReadAllText(path), options).GetRoot())).ToList();
        }

        [Test] public void Case01_NoMethodIsEmpty() {
            var empty = sources().SelectMany(file => file.tree.DescendantNodes().OfType<MethodDeclarationSyntax>()
                .Where(method => method.Body != null && method.Body.Statements.Count == 0)
                .Select(method => $"{file.name}: {method.Identifier.Text}"));
            Assert.That(empty, Is.Empty);
        }

        [Test] public void Case02_EachConstIsRead() {
            var read = sources().SelectMany(file => file.tree.DescendantNodes().OfType<IdentifierNameSyntax>()).Select(node => node.Identifier.Text).ToHashSet();
            var not_read = typeof(Const).GetFields(BindingFlags.Public | BindingFlags.Static).Select(field => field.Name).Where(name => !read.Contains(name));
            Assert.That(not_read, Is.Empty);
        }

        [Test] public void Case03_NoNoteSaysAPartIsStillToBeBuilt() {
            var notes = sources().SelectMany(file => file.tree.DescendantTrivia(descendIntoTrivia: true)
                .Where(trivia => Regex.IsMatch(trivia.ToString(), @"Phase 3|\bstub\b|\bTODO\b|\bFIXME\b"))
                .Select(trivia => $"{file.name}:{trivia.GetLocation().GetLineSpan().StartLinePosition.Line + 1}"));
            Assert.That(notes.Distinct(), Is.Empty);
        }

        [Test] public void Case04_ThePackageNamesNewtonsoft_AndTheSpecShowsTheTrueFile() {
            var package = JObject.Parse(File.ReadAllText(Path.Combine(TOP, "package.json")));
            Assert.That((string?) package["dependencies"]!["com.unity.nuget.newtonsoft-json"], Is.EqualTo("3.2.1"));
            string spec = File.ReadAllText(Path.Combine(TOP, "docs", "animo_spec.md"));
            var shown = Regex.Matches(spec, "```json\n(.*?)\n```", RegexOptions.Singleline).Select(match => match.Groups[1].Value)
                .Single(text => text.Contains("\"displayName\""));
            Assert.That(JToken.DeepEquals(JObject.Parse(shown), package), Is.True, "spec §17 must show package.json as it is");
        }
    }
}
