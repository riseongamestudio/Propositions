using System;
using RiseOn.Serializables;

namespace RiseOn.Propositions {
    /// <summary>
    /// Restricts every proposition below a field, including referenced holders.<br/>
    /// List structural nodes explicitly, or include a marker shared by the allowed nodes.
    /// </summary>
    public sealed class AllowedPropositionTypesAttribute : ReferenceTypePolicyAttribute {
        private readonly AllowedReferenceTypesAttribute policy;

        public AllowedPropositionTypesAttribute(params Type[] types) : base(typeof(IProposition)) {
            policy = new AllowedReferenceTypesAttribute(typeof(IProposition), types);
        }

        public override bool Allows(Type type) {
            return policy.Allows(type);
        }
    }
}