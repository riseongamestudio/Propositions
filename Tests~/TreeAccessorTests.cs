using NUnit.Framework;
using RiseOn.Propositions;
using UnityEditor;
using UnityEngine;

namespace RiseOn.Propositions.Tests {
    public class TreeAccessorTests {
        [Test] public void FormulaExposesItsActualConnectiveAndReadOnlyOperandView() {
            var holder = ScriptableObject.CreateInstance<PropositionSO>();
            var serialized = new SerializedObject(holder);
            serialized.FindProperty("proposition").managedReferenceValue = new PropositionFormula();
            serialized.ApplyModifiedPropertiesWithoutUndo();
            var formula = (PropositionFormula)holder.Proposition;
            var nested = new SerializedObject(holder);
            nested.FindProperty("proposition.connective").managedReferenceValue = new ConnectiveAnd();
            nested.ApplyModifiedPropertiesWithoutUndo();
            Assert.That(formula.Connective, Is.TypeOf<ConnectiveAnd>());
            Assert.That(typeof(PropositionFormula).GetProperty(nameof(PropositionFormula.Operands)).CanWrite, Is.False);
            Object.DestroyImmediate(holder);
        }
        [Test] public void DefaultsPreserveEvaluateSemanticsAndReadOnlyCounts() {
            Assert.That(new ConnectiveAtLeast().Count, Is.EqualTo(1));
            Assert.That(new ConnectiveAtMost().Count, Is.EqualTo(1));
            Assert.That(new ConnectiveAtLeast().Evaluate(new IProposition[] { new PropositionTrue() }), Is.True);
            Assert.That(new ConnectiveAtMost().Evaluate(new IProposition[] { new PropositionTrue(), new PropositionTrue() }), Is.False);
            Assert.That(new PropositionExternal().Source, Is.Null);
            Assert.That(new PropositionNot().Proposition, Is.Null);
        }
    }
}