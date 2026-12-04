using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using RiseOn.Serializables;
using UnityEditor;
using UnityEngine;

namespace RiseOn.Propositions.Editor {
    internal static class PropositionTreeValidation {
        internal static List<string> GetErrors(object value, AllowedPropositionTypesAttribute policy, string path) {
            var errors = new List<string>();
            var visited = new HashSet<IProposition>(ReferenceComparer.instance);
            var active = new Dictionary<IProposition, string>(ReferenceComparer.instance);
            var pending = new Stack<(IProposition node, string path, bool exit)>();
            if (value is IProposition root) pending.Push((root, path, false));
            else if (value is SerRef<IProposition> reference) pending.Push((reference.Value, path, false));
            else if (value is IReadOnlyList<IProposition> roots) {
                for (var i = roots.Count - 1; i >= 0; i--) pending.Push((roots[i], $"{path}[{i}]", false));
            }

            while (pending.Count > 0) {
                var item = pending.Pop();
                var node = item.node;
                if (node == null || node is UnityEngine.Object unityObject && unityObject == null) continue;
                if (item.exit) {
                    active.Remove(node);
                    continue;
                }

                if (active.TryGetValue(node, out var origin)) {
                    errors.Add($"{item.path}: cycle refers back to {origin}. The stored graph is unchanged.");
                    continue;
                }

                if (!visited.Add(node)) continue;
                active.Add(node, item.path);
                pending.Push((node, item.path, true));
                if (node is PropositionSO asset) {
                    pending.Push((asset.proposition, $"{item.path} -> {asset.name} ({AssetDatabase.GetAssetPath(asset)}).{nameof(PropositionSO.proposition)}", false));
                    continue;
                }

                if (node is PropositionComp component) {
                    pending.Push((component.proposition, $"{item.path} -> {component.name} ({GlobalObjectId.GetGlobalObjectIdSlow(component)}).{nameof(PropositionComp.proposition)}", false));
                    continue;
                }

                if (!policy.Allows(node.GetType()))
                    errors.Add($"{item.path}: {node.GetType().FullName} is not allowed by this field's proposition policy. The stored node is unchanged.");

                switch (node) {
                    case PropositionFormula formula when formula.operands != null:
                        for (var i = formula.operands.Count - 1; i >= 0; i--)
                            pending.Push((formula.operands[i], $"{item.path}.{nameof(PropositionFormula.operands)}[{i}]", false));
                        break;
                    case PropositionNot not:
                        pending.Push((not.proposition, $"{item.path}.{nameof(PropositionNot.proposition)}", false));
                        break;
                    case PropositionExternal external:
                        pending.Push((external.source.Value, $"{item.path}.{nameof(PropositionExternal.source)}", false));
                        break;
                }
            }

            return errors;
        }

        private sealed class ReferenceComparer : IEqualityComparer<IProposition> {
            internal static readonly ReferenceComparer instance = new();

            public bool Equals(IProposition x, IProposition y) {
                return ReferenceEquals(x, y);
            }

            public int GetHashCode(IProposition obj) {
                return RuntimeHelpers.GetHashCode(obj);
            }
        }
    }
}