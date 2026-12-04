using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace RiseOn.Propositions {
    [Serializable, TypeRegistryItem("Not")]
    public class PropositionNot : Proposition {
        [SerializeReference, Required]
        internal IProposition proposition;

        public IProposition Proposition => proposition;

        public override bool Evaluate() {
            return !proposition.Evaluate();
        }
    }
}