using System.Collections.Generic;
using UnityEngine;

public class StallManager : MonoBehaviour
{
    public ClaimManager stallEntrance;
    public PathManager stallPath;
    public ClaimManager staffWaitPoint;
    public List<NodeManager> itemPositions;
    public NodeManager storageNode;
    public NodeManager workbenchNode;
    public NodeManager deliveryNode;
    void Start()
    {

    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(stallEntrance.Transform.position, stallPath.pathwayDefinition[0].Transform.position);
        Gizmos.DrawCube(stallEntrance.Transform.position, Vector3.one * 0.5f);
        Gizmos.DrawLine(staffWaitPoint.Transform.position, storageNode.staffNode.Transform.position);
        Gizmos.DrawLine(staffWaitPoint.Transform.position, workbenchNode.staffNode.Transform.position);
        Gizmos.DrawLine(staffWaitPoint.Transform.position, deliveryNode.staffNode.Transform.position);
        foreach (var item in itemPositions)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(item.staffNode.Transform.position, staffWaitPoint.Transform.position);
            Gizmos.color = Color.magenta;
            Gizmos.DrawLine(item.customerNode.Transform.position, stallEntrance.Transform.position);
        }
        Gizmos.color = Color.magenta;
        Gizmos.DrawLine(stallEntrance.Transform.position, deliveryNode.customerNode.Transform.position);

    }
}
