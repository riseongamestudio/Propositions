using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace RiseOn.Propositions {
    [Serializable, TypeRegistryItem("At Least")]
    public class ConnectiveAtLeast : IConnective {
        [SerializeField, MinValue(0)]
        private int count = 1;

        public int Count => count;

        public bool Evaluate(IReadOnlyList<IProposition> operands) {
            var hits = 0;

            for (var i = 0; i < operands.Count && hits < count; ++i) {
                if (operands[i].Evaluate()) ++hits;
            }

            return hits >= count;
        }
    }
}