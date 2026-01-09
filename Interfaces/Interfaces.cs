using UnityEngine;
using System.Collections.Generic;

public interface IAgentMovement
{
    void OnArrived();
}
public interface IActionProvider
{
    IReadOnlyList<NodeActionDefinition> GetActions(in ActionContext context);
}
public interface IActionSource
{
    IReadOnlyList<NodeActionDefinition> GetAdditionalActions(in ActionContext context);
}