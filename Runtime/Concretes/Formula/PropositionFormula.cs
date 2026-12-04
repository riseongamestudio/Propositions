using System;
using RiseOn.Serializables;
using Sirenix.OdinInspector;
using UnityEngine;

namespace RiseOn.Propositions {
    [Serializable, TypeRegistryItem("Formula")]
    public class PropositionFormula : Proposition {
        [SerializeReference, Required]
        internal IConnective connective;

        [SerializeField, Required]
        internal ListSerRef<IProposition> operands;

        public IConnective Connective => connective;
        public System.Collections.Generic.IReadOnlyList<IProposition> Operands => operands == null ? null : new System.Collections.ObjectModel.ReadOnlyCollection<IProposition>(operands);

        public override bool Evaluate() {
            return connective.Evaluate(operands);
        }
    }
}