using System.Collections.Generic;
using UnityEngine;

public class PathManager : NodeManager
{
    public List<ClaimManager> pathwayDefinition;
    public SlotType slotType = SlotType.StaffPath;
    [ContextMenu("Travel This Path")]
    public void travelThispath()
    {
        if (GameController.Instance.ControlledCharacter.role == CharacterRole.Employee || GameController.Instance.ControlledCharacter.role == CharacterRole.ShopOwner)
        {
                    Debug.Log($"Traveling Path with {GameController.Instance.ControlledCharacter.characterName}");
                     //create reversed path for staff to return
                     var reversedPath = new List<ClaimManager>(pathwayDefinition);
                     reversedPath.Reverse();
                     GameController.Instance.ControlledCharacter.role = CharacterRole.Customer;
        GameController.Instance.ControlledCharacter.feet.travelAlongPath(reversedPath, GameController.Instance.ControlledCharacter);
        }
        else
        {
                   Debug.Log($"Traveling Path with {GameController.Instance.ControlledCharacter.characterName}");
                   GameController.Instance.ControlledCharacter.role = CharacterRole.Employee;
        GameController.Instance.ControlledCharacter.feet.travelAlongPath(pathwayDefinition, GameController.Instance.ControlledCharacter); 
        }
  
    }
    void OnDrawGizmos()
    {
        switch (slotType)
        {
            case SlotType.StaffPath:
                Gizmos.color = Color.cyan;
                for (int i = 0; i < pathwayDefinition.Count - 1; i++)
                {
                    Gizmos.DrawLine(pathwayDefinition[i].Transform.position, pathwayDefinition[i + 1].Transform.position);
                }
                break;
            case SlotType.PublicPath:
                Gizmos.color = Color.magenta;
                for (int i = 0; i < pathwayDefinition.Count - 1; i++)
                {
                    Gizmos.DrawLine(pathwayDefinition[i].Transform.position, pathwayDefinition[i + 1].Transform.position);
                }
                break;
        }
    }
}
