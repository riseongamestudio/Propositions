using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace RiseOn.Propositions.Editor {
    internal sealed class AllowedPropositionTypesDrawer : OdinAttributeDrawer<AllowedPropositionTypesAttribute> {
        protected override void DrawPropertyLayout(GUIContent label) {
            // Wrapper forwarding repeats the attribute; report the graph once at its declared root.
            var forwarded = false;
            for (var ancestor = Property.Parent; ancestor != null; ancestor = ancestor.Parent) {
                if (ReferenceEquals(ancestor.GetAttribute<AllowedPropositionTypesAttribute>(), Attribute)) {
                    forwarded = true;
                    break;
                }
            }

            if (!forwarded) {
                for (var i = 0; i < Property.ValueEntry.WeakValues.Count; i++) {
                    var path = Property.ValueEntry.WeakValues.Count > 1 ? $"{Property.Path} (target {i})" : Property.Path;
                    foreach (var error in PropositionTreeValidation.GetErrors(Property.ValueEntry.WeakValues[i], Attribute, path))
                        EditorGUILayout.HelpBox(error, MessageType.Error);
                }
            }

            CallNextDrawer(label);
        }
    }
}