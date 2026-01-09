using UnityEngine;

public readonly struct ClaimContext
{
    public readonly ClaimManager Claim;
    public readonly Vector3 Position;
    public readonly CharacterAgent Agent;

    public ClaimContext(CharacterAgent agent, ClaimManager claim, Vector3 position)
    {
        Agent = agent;
        Claim = claim;
        Position = position;
    }
    public T AgentAs<T>() where T : MonoBehaviour
    {
        return Agent as T;
    }
}
