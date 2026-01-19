using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PersonalityManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public List<TryDefinition> canTry;
    public CharacterAgent agent;
    public bool isTrying;

    public IEnumerator tryAction()
    {
        if (isTrying) yield break;
        Debug.Log($"{agent.characterName} is attempting to try an action...");
        isTrying = true;
        canTry[0].Execute(agent);
        yield break;
    }
}