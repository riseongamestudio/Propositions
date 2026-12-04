using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using RiseOn.Serializables;
using RiseOn.Utils.Editor.SearchWindow;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using Sirenix.OdinInspector.Editor.ValueResolvers;
using UnityEditor;
using UnityEditor.Build.Player;
using UnityEngine;

namespace RiseOn.Propositions.Editor {
    public static class PropositionPolicyProbe {
        private static readonly List<string> results = new();
        public static void Run() {
            try {
                var target = ScriptableObject.CreateInstance<PolicyTarget>();
                var bad = new RuntimeLeaf { Value = 98 };
                var nested = new PropositionFormula { operands = new() { new BuildLeaf(), bad } };
                var not = new PropositionNot { proposition = nested };
                var root = new PropositionFormula { operands = new() { not, new PropositionTrue() } };
                target.Direct = root;
                target.List.Add(new PropositionNot { proposition = new RuntimeLeaf() });
                target.Wrapped = new(new RuntimeLeaf());
                target.Separate = new RuntimeLeaf();
                target.Unrestricted = new RuntimeLeaf();
                AssetDatabase.CreateAsset(target, "Assets/policy.asset");
                AssetDatabase.SaveAssets();
                var bytes = File.ReadAllBytes("Assets/policy.asset");
                using (var tree = PropertyTree.Create(target)) {
                    tree.RecordUndoForChanges = true;
                    tree.UpdateTree();
                    var direct = tree.GetPropertyAtPath(nameof(PolicyTarget.Direct));
                    var policy = direct.GetAttribute<AllowedPropositionTypesAttribute>();
                    Check(direct, true);
                    var operands = direct.Children[nameof(PropositionFormula.operands)].Children[0];
                    Check(operands.Children[0].Children[0], true);
                    var inner = operands.Children[0].Children[0].Children[nameof(PropositionNot.proposition)];
                    Check(inner, true);
                    var leaves = inner.Children[nameof(PropositionFormula.operands)].Children[0];
                    Check(leaves.Children[0].Children[0], true);
                    Check(leaves.Children[1].Children[0], true);
                    var connective = direct.Children[nameof(PropositionFormula.connective)];
                    Assert(connective.GetAttribute<TypeFilterAttribute>() == null, "connective is not restricted");
                    Assert(TypeRegistry.GetInstantiableInheritors(typeof(IConnective), false, false).Contains(typeof(ConnectiveAnd)), "And remains selectable");
                    var errors = PropositionTreeValidation.GetErrors(target.Direct, policy, direct.Path);
                    Assert(errors.Count == 1 && errors[0].Contains("Direct.operands[0].proposition.operands[1]") && errors[0].Contains(typeof(RuntimeLeaf).FullName), "nested legacy error has root and exact node path");
                    Assert(ReferenceEquals(nested.operands[1], bad) && bad.Value == 98, "legacy graph instance and payload retained");
                    var list = tree.GetPropertyAtPath(nameof(PolicyTarget.List));
                    var items = list.Children[0];
                    Check(items.Children[0].Children[0], true);
                    Check(items.Children[0].Children[0].Children[nameof(PropositionNot.proposition)], true);
                    Assert(PropositionTreeValidation.GetErrors(target.List, list.GetAttribute<AllowedPropositionTypesAttribute>(), list.Path).Single().Contains("List[0].proposition"), "root ListSerRef validates all items");
                    Check(tree.GetPropertyAtPath(nameof(PolicyTarget.Wrapped)).Children[0], false);
                    Assert(PropositionTreeValidation.GetErrors(target.Wrapped, tree.GetPropertyAtPath(nameof(PolicyTarget.Wrapped)).GetAttribute<AllowedPropositionTypesAttribute>(), "Wrapped").Count == 1, "SerRef root validates legacy node");
                    var separate = tree.GetPropertyAtPath(nameof(PolicyTarget.Separate));
                    var separateTypes = Candidates(separate);
                    Assert(separateTypes.Contains(typeof(RuntimeLeaf)) && !separateTypes.Contains(typeof(BuildLeaf)), "separate field policy does not leak");
                    Assert(tree.GetPropertyAtPath(nameof(PolicyTarget.Unrestricted)).GetAttribute<TypeFilterAttribute>() == null, "unrestricted tree unchanged");
                    var drawers = direct.GetActiveDrawerChain().BakedDrawerArray;
                    Assert(drawers.Any(drawer => drawer is AllowedPropositionTypesDrawer), "root Inspector has tree validation drawer");
                    var menu = new GenericMenu();
                    foreach (var drawer in drawers) {
                        if (!drawer.Initialized)
                            drawer.Initialize(direct);
                        if (drawer is IDefinesGenericMenuItems provider)
                            provider.PopulateGenericMenu(direct, menu);
                    }

                    var menuItems = (IEnumerable)typeof(GenericMenu).GetProperty("menuItems", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(menu);
                    var labels = menuItems.Cast<object>().Select(item => ((GUIContent)item.GetType().GetField("content").GetValue(item)).text).ToArray();
                    Assert(!labels.Contains("Replace Type") && !labels.Contains("Change Type"), "unfiltered replace routes hidden");
                    Assert(bytes.SequenceEqual(File.ReadAllBytes("Assets/policy.asset")), "inspection does not save owner");
                    ((ICollectionResolver)items.ChildResolver).QueueAdd(new object[] { new SerRef<IProposition>() });
                    ((IApplyableResolver)items.ChildResolver).ApplyChanges();
                    tree.InvokeDelayedActions();
                    tree.ApplyChanges();
                    tree.UpdateTree();
                    items = tree.GetPropertyAtPath(nameof(PolicyTarget.List)).Children[0];
                    var added = items.Children[1].Children[0];
                    Check(added, true);
                    var picker = added.GetActiveDrawerChain().BakedDrawerArray.OfType<Sirenix.OdinInspector.Editor.Drawers.TypeFilterAttributeDrawer>().Single();
                    if (!picker.Initialized)
                        picker.Initialize(added);
                    Undo.ClearAll();
                    Undo.IncrementCurrentGroup();
                    added.RecordForUndo("Select proposition type");
                    typeof(Sirenix.OdinInspector.Editor.Drawers.TypeFilterAttributeDrawer).GetMethod("AddResult", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(picker, new object[] { new object[] { typeof(DerivedBuildLeaf) } });
                    added.ValueEntry.ApplyChanges();
                    tree.ApplyChanges();
                    Assert(target.List[1] is DerivedBuildLeaf, "real Odin picker writes added proposition item");
                    Undo.FlushUndoRecordObjects();
                    Undo.IncrementCurrentGroup();
                    Undo.PerformUndo();
                    tree.UpdateTree();
                    Assert(target.List[1] == null, "picker edit Undo restores empty item");
                    Undo.PerformRedo();
                    tree.UpdateTree();
                    Assert(target.List[1] is DerivedBuildLeaf, "picker edit Redo restores allowed leaf");
                    var shared = ScriptableObject.CreateInstance<PropositionSO>();
                    shared.proposition = new RuntimeLeaf();
                    AssetDatabase.CreateAsset(shared, "Assets/shared.asset");
                    AssetDatabase.SaveAssets();
                    var sharedBytes = File.ReadAllBytes("Assets/shared.asset");
                    var external = new PropositionExternal { source = new(shared) };
                    errors = PropositionTreeValidation.GetErrors(external, policy, "Direct");
                    Assert(errors.Single().Contains("Assets/shared.asset") && errors[0].Contains("Direct.source") && errors[0].Contains(nameof(PropositionSO.proposition)), "External invalid asset reports holder and node path");
                    Assert(PropositionTreeValidation.GetErrors(external, separate.GetAttribute<AllowedPropositionTypesAttribute>(), "Separate").Count == 0, "shared bad asset valid under other root policy");
                    shared.proposition = new BuildLeaf();
                    Assert(PropositionTreeValidation.GetErrors(external, policy, "Direct").Count == 0, "shared good asset accepted");
                    Assert(PropositionTreeValidation.GetErrors(external, separate.GetAttribute<AllowedPropositionTypesAttribute>(), "Separate").Count == 1, "shared good asset rejected under other root policy");
                    shared.proposition = new RuntimeLeaf();
                    var leafOnly = new AllowedPropositionTypesAttribute(typeof(IBuildKnown));
                    Assert(PropositionTreeValidation.GetErrors(external, leafOnly, "Wrapped").Count == 2, "disallowed External still validates its content");
                    var second = ScriptableObject.CreateInstance<PropositionSO>();
                    second.proposition = external;
                    AssetDatabase.CreateAsset(second, "Assets/second.asset");
                    var outer = new PropositionExternal { source = new(second) };
                    Assert(PropositionTreeValidation.GetErrors(outer, policy, "Direct").Single().Contains("second.asset"), "multi-level External path retains both assets");
                    shared.proposition = outer;
                    errors = PropositionTreeValidation.GetErrors(outer, policy, "Direct");
                    Assert(errors.Single().Contains("cycle") && errors[0].Contains("Direct"), "External cycle terminates with path");
                    var cyclic = new PropositionNot();
                    cyclic.proposition = cyclic;
                    Assert(PropositionTreeValidation.GetErrors(cyclic, policy, "Direct").Single().Contains("cycle"), "inline cycle terminates without Evaluate");
                    var gameObject = new GameObject("Shared holder");
                    var comp = gameObject.AddComponent<PropositionComp>();
                    comp.proposition = new RuntimeLeaf();
                    Assert(PropositionTreeValidation.GetErrors(new PropositionExternal { source = new(comp) }, policy, "Direct").Single().Contains("Shared holder"), "component holder error identifies object");
                    var dag = new PropositionFormula { operands = new() { external, external } };
                    shared.proposition = new BuildLeaf();
                    Assert(PropositionTreeValidation.GetErrors(dag, policy, "Direct").Count == 0, "shared DAG is not mistaken for cycle");
                    Assert(sharedBytes.SequenceEqual(File.ReadAllBytes("Assets/shared.asset")), "validation never saves shared asset");
                    UnityEngine.Object.DestroyImmediate(gameObject);
                }

                EditorUtility.SetDirty(target);
                AssetDatabase.SaveAssets();
                Resources.UnloadAsset(target);
                var loaded = AssetDatabase.LoadAssetAtPath<PolicyTarget>("Assets/policy.asset");
                var restored = (PropositionFormula)((PropositionNot)((PropositionFormula)loaded.Direct).operands[0]).proposition;
                Assert(restored.operands[1] is RuntimeLeaf { Value: 98 } && loaded.List[1] is DerivedBuildLeaf, "save reload retains invalid payload and allowed picker edit");
                Assert(new PropositionTrue().Evaluate() && !new PropositionFalse().Evaluate(), "constant evaluation preserved");
                Assert(new ConnectiveAnd().Evaluate(new IProposition[]{ new PropositionTrue() }) && !new ConnectiveOr().Evaluate(new IProposition[]{ new PropositionFalse() }), "And Or evaluation preserved");
                Assert(new ConnectiveAtLeast().Evaluate(new IProposition[]{ new PropositionTrue() }) && new ConnectiveAtMost().Evaluate(new IProposition[]{ new PropositionTrue(), new PropositionFalse() }), "count connectives preserved");
                Assert(new PropositionNot { proposition = new PropositionTrue() }.Evaluate() == false, "Not evaluation preserved");
                File.WriteAllLines("../results.txt", results);
                Debug.Log("PROPOSITION_POLICY_PASS " + results.Count);
                EditorApplication.Exit(0);
            } catch (Exception exception) {
                Console.Error.WriteLine(exception);
                Debug.LogException(exception);
                File.WriteAllText("../results.txt", string.Join("\n", results) + "\n" + exception);
                EditorApplication.Exit(1);
            }

            static void Check(InspectorProperty property, bool structural) {
                var types = Candidates(property);
                Assert(types.Contains(typeof(BuildLeaf)) && types.Contains(typeof(DerivedBuildLeaf)) && !types.Contains(typeof(RuntimeLeaf)), property.Path + " filters concrete and marker-derived leaves");
                Assert(types.Contains(typeof(PropositionFormula)) == structural && types.Contains(typeof(PropositionNot)) == structural, property.Path + " uses explicit structural allowset");
            }

            static Type[] Candidates(InspectorProperty property) {
                var filter = property.GetAttribute<TypeFilterAttribute>();
                Assert(filter != null, property.Path + " has P01 provider");
                var resolver = ValueResolver.Get<object>(property, filter.FilterGetter);
                Assert(!resolver.HasError, property.Path + " resolver valid");
                return ((IEnumerable)resolver.GetValue()).Cast<IValueDropdownItem>().Select(item => (Type)item.GetValue()).ToArray();
            }
        }

        public static void RunPicker() {
            var flags = BindingFlags.NonPublic | BindingFlags.Static;
            FieldInfo bounds = null;
            object previousBounds = null;
            try {
                bounds = typeof(Sirenix.Utilities.Editor.GUIHelper).GetField("GetEditorWindowRectGetter", flags | BindingFlags.Public);
                previousBounds = bounds.GetValue(null);
                bounds.SetValue(null, (Func<Rect>)(() => new Rect(0, 0, 400, 400)));
                var target = ScriptableObject.CreateInstance<PolicyTarget>();
                target.Direct = new PropositionFormula { operands = new() { new PropositionNot { proposition = new RuntimeLeaf { Value = 98 } } } };
                target.List.Add(new PropositionNot { proposition = new RuntimeLeaf { Value = 98 } });
                target.Wrapped = new(new RuntimeLeaf { Value = 98 });
                AssetDatabase.CreateAsset(target, "Assets/picker.asset");
                AssetDatabase.SaveAssets();
                using (var tree = PropertyTree.Create(target)) {
                    tree.RecordUndoForChanges = true;
                    tree.UpdateTree();
                    var direct = tree.GetPropertyAtPath(nameof(PolicyTarget.Direct));
                    var properties = new[] { direct.Children[nameof(PropositionFormula.operands)].Children[0].Children[0].Children[0].Children[nameof(PropositionNot.proposition)], tree.GetPropertyAtPath(nameof(PolicyTarget.List)).Children[0].Children[0].Children[0].Children[nameof(PropositionNot.proposition)], tree.GetPropertyAtPath(nameof(PolicyTarget.Wrapped)).Children[0], direct };
                    for (var index = 0; index < properties.Length; index++) {
                        var property = tree.GetPropertyAtPath(properties[index].Path);
                        Undo.ClearAll();
                        var previous = property.ValueEntry.WeakSmartValue;
                        var odinBefore = Resources.FindObjectsOfTypeAll<OdinEditorWindow>().ToHashSet();
                        DrawInput(property);
                        var opened = Resources.FindObjectsOfTypeAll<ChoiceSearchWindow>().Single();
                        Assert(Resources.FindObjectsOfTypeAll<OdinEditorWindow>().All(odinBefore.Contains), property.Path + " bridge closes unrestricted Odin popup");
                        var build = (Func<SearchNode>)typeof(ChoiceSearchWindow).GetField("build", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(opened);
                        var choices = build().Children;
                        Assert(choices.Any(choice => Equals(choice.Data, typeof(DerivedBuildLeaf))) && !choices.Any(choice => Equals(choice.Data, typeof(RuntimeLeaf))), property.Path + " actual ChoiceSearchWindow filters runtime leaves");
                        Assert(ReferenceEquals(previous, property.ValueEntry.WeakSmartValue), property.Path + " opening picker retains existing node");
                        var selected = choices.Single(choice => Equals(choice.Data, typeof(DerivedBuildLeaf)));
                        typeof(SearchWindow).GetMethod("SelectItem", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(opened, new object[] { selected });
                        FlushChanges(property);
                        Undo.FlushUndoRecordObjects();
                        Assert(property.ValueEntry.WeakSmartValue is DerivedBuildLeaf, property.Path + " actual ChoiceSearchWindow callback replaces node");
                        opened.Close();
                        Undo.PerformUndo();
                        tree.UpdateTree();
                        Assert(ReadNode(target, index)?.GetType() == previous.GetType(), property.Path + " Undo restores previous type");
                        if (previous is RuntimeLeaf)
                            Assert(ReadNode(target, index)is RuntimeLeaf { Value: 98 }, property.Path + " Undo retains invalid legacy payload");
                        Undo.PerformRedo();
                        tree.UpdateTree();
                        Assert(ReadNode(target, index) is DerivedBuildLeaf, property.Path + " Redo restores allowed leaf");
                    }
                }

                EditorUtility.SetDirty(target);
                AssetDatabase.SaveAssets();
                Resources.UnloadAsset(target);
                target = AssetDatabase.LoadAssetAtPath<PolicyTarget>("Assets/picker.asset");
                Assert(target.Direct is DerivedBuildLeaf && target.Wrapped.Value is DerivedBuildLeaf && ((PropositionNot)target.List[0]).proposition is DerivedBuildLeaf, "ChoiceSearchWindow edits survive disk reload");
                File.WriteAllLines("../picker-results.txt", results);
                Debug.Log("PROPOSITION_PICKER_PASS " + results.Count);
                EditorApplication.Exit(0);
            } catch (Exception exception) {
                Console.Error.WriteLine(exception);
                Debug.LogException(exception);
                File.WriteAllText("../picker-results.txt", string.Join("\n", results) + "\n" + exception);
                EditorApplication.Exit(1);
            } finally {
                if (bounds != null && previousBounds != null)
                    bounds.SetValue(null, previousBounds);
            }

            static IProposition ReadNode(PolicyTarget target, int index) {
                return index switch {
                    0 => ((PropositionNot)((PropositionFormula)target.Direct).operands[0]).proposition,
                    1 => ((PropositionNot)target.List[0]).proposition,
                    2 => target.Wrapped.Value,
                    _ => target.Direct
                };
            }

            static void FlushChanges(InspectorProperty property) {
                var flags = BindingFlags.NonPublic | BindingFlags.Static;
                var stateType = typeof(GUIUtility).Assembly.GetType("UnityEngine.ObjectGUIState");
                using var state = (IDisposable)Activator.CreateInstance(stateType, true);
                typeof(GUIUtility).GetMethod("BeginContainer", flags).Invoke(null, new object[] { state });
                Event.current = new Event { type = EventType.Repaint };
                typeof(GUIUtility).GetMethod("BeginGUI", flags).Invoke(null, new object[] { 1, 123456, 0 });
                try {
                    property.Tree.InvokeDelayedActions();
                    property.ValueEntry.ApplyChanges();
                    if (property.Parent?.ValueEntry != null)
                        property.Parent.ValueEntry.ApplyChanges();
                    property.Tree.ApplyChanges();
                } finally {
                    typeof(GUIUtility).GetMethod("EndGUI", flags).Invoke(null, new object[] { 0 });
                    typeof(GUIUtility).GetMethod("EndContainer", flags).Invoke(null, null);
                }
            }

            static void DrawInput(InspectorProperty property) {
                var flags = BindingFlags.NonPublic | BindingFlags.Static;
                var stateType = typeof(GUIUtility).Assembly.GetType("UnityEngine.ObjectGUIState");
                using var state = (IDisposable)Activator.CreateInstance(stateType, true);
                var drawers = property.GetActiveDrawerChain().BakedDrawerArray;
                var index = Array.FindIndex(drawers, drawer => drawer is Sirenix.OdinInspector.Editor.Drawers.TypeFilterAttributeDrawer);
                var picker = drawers[index];
                try {
                    foreach (var eventType in new[] { EventType.Layout, EventType.MouseDown }) {
                        typeof(GUIUtility).GetMethod("BeginContainer", flags).Invoke(null, new object[] { state });
                        Event.current = new Event { type = eventType, mousePosition = new Vector2(290, 9), button = 0 };
                        typeof(GUIUtility).GetMethod("BeginGUI", flags).Invoke(null, new object[] { 1, 123456, 1 });
                        try {
                            var cache = typeof(GUILayoutUtility).GetMethod("SelectIDList", flags).Invoke(null, new object[] { 123456, false });
                            cache.GetType().GetMethod("ResetCursor", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Invoke(cache, null);
                            GUILayout.BeginArea(new Rect(0, 0, 400, 400));
                            if (eventType is EventType.MouseDown) {
                                var trigger = new PickerTrigger(picker);
                                trigger.Initialize(property);
                                drawers[index] = trigger;
                            }

                            property.Tree.BeginDraw(true);
                            property.Draw(null);
                            property.Tree.EndDraw();
                            GUILayout.EndArea();
                            if (eventType is EventType.Layout)
                                typeof(GUILayoutUtility).GetMethod("LayoutFromContainer", flags).Invoke(null, new object[] { 400f, 400f });
                        } finally {
                            typeof(GUIUtility).GetMethod("EndGUI", flags).Invoke(null, new object[] { 0 });
                            typeof(GUIUtility).GetMethod("EndContainer", flags).Invoke(null, null);
                        }
                    }
                } finally {
                    drawers[index] = picker;
                }
            }
        }

        // Trigger Odin's actual selector inside the active chain; batchmode cannot deliver a desktop click.
        [OdinDontRegister]
        private sealed class PickerTrigger : OdinDrawer {
            private readonly OdinDrawer picker;
            internal PickerTrigger(OdinDrawer picker) {
                this.picker = picker;
            }

            protected override void DrawPropertyLayout(GUIContent label) {
                picker.GetType().GetMethod("OpenSelector", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(picker, null);
            }
        }

        public static void CompilePlayers() {
            try {
                foreach (var platform in new[] { BuildTarget.Android, BuildTarget.iOS }) {
                    var folder = "../Player-" + platform;
                    Directory.CreateDirectory(folder);
                    var result = PlayerBuildInterface.CompilePlayerScripts(new ScriptCompilationSettings { target = platform, group = BuildPipeline.GetBuildTargetGroup(platform) }, folder);
                    Assert(result.assemblies.Any(path => Path.GetFileName(path) == "RiseOn.Propositions.dll"), platform + " runtime compiles");
                    Assert(result.assemblies.Any(path => Path.GetFileName(path) == "RiseOn.Serializables.dll"), platform + " dependency compiles");
                    Assert(result.assemblies.Any(path => Path.GetFileName(path) == "Assembly-CSharp.dll"), platform + " external consumer compiles");
                }

                File.WriteAllLines("../player-results.txt", results);
                EditorApplication.Exit(0);
            } catch (Exception exception) {
                Console.Error.WriteLine(exception);
                Debug.LogException(exception);
                EditorApplication.Exit(1);
            }
        }

        private static void Assert(bool condition, string message) {
            if (!condition)
                throw new InvalidOperationException(message);
            results.Add("PASS " + message);
        }
    }
}