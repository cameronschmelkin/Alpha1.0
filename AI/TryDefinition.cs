using UnityEngine;
using System.Collections;

public abstract class TryDefinition : ScriptableObject
{
    public string tryName;
    public string description;
    private ButClasses[] butConditions;
    private BecauseClasses[] becauseConditions;
    public ButClasses[] ButConditions;
    public BecauseClasses[] BecauseConditions;

    public bool CanTry(CharacterAgent agent)
    {
        foreach (var because in becauseConditions)
        {
            if (because.cleared(agent))
            {
                return true;
            }
            
        }return false;
    }

    public abstract IEnumerator Execute(CharacterAgent agent);
}
