using UnityEngine;

public class NodeManager : MonoBehaviour
{
    public ClaimManager staffNode;
    public ClaimManager customerNode;
    public CharacterAgent customerOccupant;
    public CharacterAgent staffOccupant;
    public NodeActionDefinition[] nodeActions;

    public Vector3 TryClaimNode(CharacterAgent agent)
    {
        var staffClaim = true;
        ClaimContext claimContext = new ClaimContext(null, null, new Vector3(float.NaN, float.NaN, float.NaN));
        Debug.Log("Trying to claim node for " + agent.characterName + " with role " + agent.role);
        switch (agent.role)
        {
            case CharacterRole.Employee:
                if (staffNode != null)
                {
                    claimContext = staffNode.TryClaim(agent);
                    staffClaim = true;
                }
                break;
            case CharacterRole.Player:
                if (staffNode != null)
                {
                    claimContext = staffNode.TryClaim(agent);
                    staffClaim = true;
                }
                break;

            case CharacterRole.NPC:
                if (customerNode != null)
                {
                    claimContext = customerNode.TryClaim(agent);
                    staffClaim = false;
                }
                break;
            case CharacterRole.Customer:
                if (customerNode != null)
                {
                    claimContext = customerNode.TryClaim(agent);
                    staffClaim = false;
                }
                break;
            case CharacterRole.ShopOwner:
                if (staffNode != null)
                {
                    claimContext = staffNode.TryClaim(agent);
                    staffClaim = true;
                }
                break;
            case CharacterRole.Hero:
                if (customerNode != null)
                {
                    claimContext = customerNode.TryClaim(agent);
                    staffClaim = false;
                }
                break;
            default:
                return new Vector3(float.NaN, float.NaN, float.NaN);
        }
        if (claimContext.Agent == agent)
        {
            Debug.Log(agent.characterName + " successfully claimed a node.");
        }
        else
        {
            Debug.Log(claimContext.Agent.characterName + " is occupying the node, " + agent.characterName + " could not claim it.");
        }
        if (claimContext.Claim != null && claimContext.Agent == agent)
        {
            if (staffClaim)
                staffOccupant = agent;
            else
                customerOccupant = agent;
            if (staffOccupant != null && customerOccupant != null) {Debug.Log($"{staffOccupant.characterName} can talk to {customerOccupant.characterName} at node {name}");}

            agent.activeClaim = claimContext.Claim;
            return claimContext.Position;

        }
        return new Vector3(float.NaN, float.NaN, float.NaN); ;
    }
}
