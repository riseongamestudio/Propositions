using System;
using RiseOn.Serializables;
using UnityEngine;

namespace RiseOn.Propositions {
    public interface IBuildKnown {
    }

    [Serializable]
    public class BuildLeaf : Proposition, IBuildKnown {
        public int Value = 7;
        public override bool Evaluate() {
            return Value > 0;
        }
    }

    [Serializable]
    public sealed class DerivedBuildLeaf : BuildLeaf {
    }

    [Serializable]
    public sealed class RuntimeLeaf : Proposition {
        public int Value = 42;
        public override bool Evaluate() {
            throw new InvalidOperationException("Validation must not evaluate this leaf.");
        }
    }

    public sealed class PolicyTarget : ScriptableObject {
        [SerializeReference, AllowedPropositionTypes(typeof(IBuildKnown), typeof(PropositionFormula), typeof(PropositionNot), typeof(PropositionTrue), typeof(PropositionFalse), typeof(PropositionExternal))]
        public IProposition Direct;
        [AllowedPropositionTypes(typeof(IBuildKnown), typeof(PropositionFormula), typeof(PropositionNot), typeof(PropositionTrue), typeof(PropositionFalse), typeof(PropositionExternal))]
        public ListSerRef<IProposition> List = new();
        [AllowedPropositionTypes(typeof(IBuildKnown))]
        public SerRef<IProposition> Wrapped;
        [SerializeReference, AllowedPropositionTypes(typeof(RuntimeLeaf), typeof(PropositionExternal))]
        public IProposition Separate;
        [SerializeReference]
        public IProposition Unrestricted;
    }
}