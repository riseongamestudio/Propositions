using RiseOn.Propositions;
using RiseOn.Serializables;
using UnityEngine;

public sealed class PolicyConsumer : MonoBehaviour {
    [SerializeReference, AllowedPropositionTypes(typeof(IBuildKnown), typeof(PropositionFormula), typeof(PropositionNot), typeof(PropositionTrue), typeof(PropositionFalse))]
    private IProposition condition;

    [AllowedPropositionTypes(typeof(IBuildKnown))]
    private ListSerRef<IProposition> conditions = new();

    public bool Evaluate() {
        return condition.Evaluate();
    }
}