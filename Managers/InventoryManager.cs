using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public int gold = 100;
    public bool IsEmpty()
    {
        // Placeholder logic for checking if inventory is empty
        return gold <= 0;
    }
}
