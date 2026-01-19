using UnityEngine;
using System.Collections;

[CreateAssetMenu(fileName = "tryWalkDef", menuName = "Curio/AI/Try/Walk")]
public class tryWalkDef : TryDefinition
{
    public NodeManager targetLocation;

    // Update is called once per frame
    public override IEnumerator Execute(CharacterAgent agent)
    {
        agent.feet.MoveToNode(targetLocation, agent);
        yield return null;
    }
}
