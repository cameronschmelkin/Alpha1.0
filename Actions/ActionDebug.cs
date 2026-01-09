using UnityEngine;

[CreateAssetMenu(fileName = "Act_Debug", menuName = "Curio/Node Actions/Action Debug", order = 1)]
public class ActionDebug : NodeActionDefinition
{
    public string debugText ;
    public override void Execute(in ActionContext context)
    {
        Debug.Log($"Executing {debugText} for {context.Agent.characterName}");
    }
}
