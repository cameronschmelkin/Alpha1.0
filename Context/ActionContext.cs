using UnityEngine;

public readonly struct ActionContext
{
    public readonly CharacterAgent Agent;
    public readonly NodeManager Node;

    public ActionContext(CharacterAgent agent, NodeManager node)
    {
        Agent = agent;
        Node = node;
    }
    public T AgentAs<T>() where T : MonoBehaviour
    {
        return Agent as T;
    }
}