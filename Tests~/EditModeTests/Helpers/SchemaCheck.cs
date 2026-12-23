// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;

namespace Animo.Tests.EditMode.Helpers {
    /// <summary>
    /// Checks a JSON value against `Schemas/animo.schema.json`. It knows the
    /// schema words this one file uses, and throws at any other word, so a
    /// new word in the schema can never be passed over with no check.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class SchemaCheck {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Fields

        static readonly HashSet<string> TEXT_ONLY = new HashSet<string> { "$schema", "$id", "title", "description", "definitions" };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>Gives back the schema of the repository.</summary>
        public static JObject LoadSchema() =>
            JObject.Parse(File.ReadAllText(Path.Combine(MinuteRun.TopFolder(), "Schemas", "animo.schema.json")));

        /// <summary>
        /// Gives back one line for each fault; an empty list where the value
        /// fits. `definition` names a part of the schema; null is the whole.
        /// </summary>
        public static List<string> Faults(JToken value, string? definition = null) {
            var schema = LoadSchema();
            var rule = definition == null ? schema : (JObject) schema["definitions"]![definition]!;
            var faults = new List<string>();
            check(schema: schema, rule: rule, value: value, path: "$", faults: faults);
            return faults;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        static void check(JObject schema, JObject rule, JToken value, string path, List<string> faults) {
            foreach (var word in rule.Properties()) {
                switch (word.Name) {
                    case "$ref":
                        string name = ((string) word.Value!).Replace("#/definitions/", "");
                        check(schema: schema, rule: (JObject) schema["definitions"]![name]!, value: value, path: path, faults: faults);
                        break;
                    case "type":
                        if (!isOfType(value: value, type: (string) word.Value!)) faults.Add($"{path} is not of type {word.Value}");
                        break;
                    case "enum":
                        if (!word.Value.Any(item => JToken.DeepEquals(item, value))) faults.Add($"{path} = {value} is not one of the values");
                        break;
                    case "pattern":
                        if (value.Type == JTokenType.String && !Regex.IsMatch((string) value!, (string) word.Value!))
                            faults.Add($"{path} = {value} is not of the right form");
                        break;
                    case "minLength":
                        if (value.Type == JTokenType.String && ((string) value!).Length < (int) word.Value) faults.Add($"{path} is too short");
                        break;
                    case "minItems":
                        if (value is JArray few && few.Count < (int) word.Value) faults.Add($"{path} has too few items");
                        break;
                    case "items":
                        if (value is JArray list)
                            for (int i = 0; i < list.Count; i++)
                                check(schema: schema, rule: (JObject) word.Value, value: list[i], path: $"{path}[{i}]", faults: faults);
                        break;
                    case "required":
                        if (value is JObject whole)
                            foreach (var key in word.Value)
                                if (!whole.ContainsKey((string) key!)) faults.Add($"{path} has no {key}");
                        break;
                    case "properties":
                    case "patternProperties":
                    case "additionalProperties":
                        break; // the three are read together, below
                    default:
                        if (!TEXT_ONLY.Contains(word.Name))
                            throw new NotSupportedException($"SchemaCheck does not know the schema word '{word.Name}'.");
                        break;
                }
            }
            if (value is JObject target) checkKeys(schema: schema, rule: rule, target: target, path: path, faults: faults);
        }

        static void checkKeys(JObject schema, JObject rule, JObject target, string path, List<string> faults) {
            var named = rule["properties"] as JObject;
            var by_form = rule["patternProperties"] as JObject;
            foreach (var entry in target.Properties()) {
                bool known = false;
                if (named?[entry.Name] is JObject own) {
                    known = true;
                    check(schema: schema, rule: own, value: entry.Value, path: $"{path}.{entry.Name}", faults: faults);
                }
                if (by_form != null)
                    foreach (var form in by_form.Properties())
                        if (Regex.IsMatch(entry.Name, form.Name)) {
                            known = true;
                            check(schema: schema, rule: (JObject) form.Value, value: entry.Value, path: $"{path}.{entry.Name}", faults: faults);
                        }
                if (!known && rule["additionalProperties"] is JValue more && !(bool) more)
                    faults.Add($"{path}.{entry.Name} is not in the schema");
            }
        }

        static bool isOfType(JToken value, string type) => type switch {
            "object"  => value.Type == JTokenType.Object,
            "array"   => value.Type == JTokenType.Array,
            "string"  => value.Type == JTokenType.String,
            "integer" => value.Type == JTokenType.Integer,
            "number"  => value.Type == JTokenType.Integer || value.Type == JTokenType.Float,
            _         => throw new NotSupportedException($"SchemaCheck does not know the type '{type}'.")
        };
    }
}
