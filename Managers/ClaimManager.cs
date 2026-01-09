using UnityEngine;

public class ClaimManager : MonoBehaviour
{
    [Header("Slot")]

    [SerializeField] public NodeManager parentNode;
    [SerializeField] public SlotType slotType = SlotType.StaffClaimable;
    [SerializeField] private Transform slotTransform;

    // --------------------------------------------------------------------
    // Claim Rules
    // --------------------------------------------------------------------

    [Header("Rules")]
    [SerializeField] private bool isClaimable = true;
    [SerializeField] private bool allowShopkeepers = true;
    [SerializeField] private bool allowCustomers = true;

    // --------------------------------------------------------------------
    // Runtime State
    // --------------------------------------------------------------------

    private CharacterAgent occupant;

    // --------------------------------------------------------------------
    // Public Accessors
    // --------------------------------------------------------------------

    public SlotType Type => slotType;
    public Transform Transform => slotTransform != null ? slotTransform : transform;
    public bool IsOccupied => occupant != null;
    public CharacterAgent Occupant => occupant;

    // --------------------------------------------------------------------
    // Claim Logic
    // --------------------------------------------------------------------

    public ClaimContext TryClaim(CharacterAgent agent)
    {   
        if (IsAllowed(agent) == true && IsOccupied == false && isClaimable)
        {
            occupant = agent;
            agent.activeClaim = this;
            return new ClaimContext(agent, this, Transform.position);
        }
        if (!isClaimable)
        {
            return new ClaimContext(agent, this, Transform.position);
        }
        return new ClaimContext(occupant, null, new Vector3(float.NaN, float.NaN, float.NaN));
    }
    public void Release(CharacterAgent agent)
    {
        if (agent == null) return;

        if (occupant == agent)
            occupant = null;
    }

    public void ForceClear() => occupant = null;
    private bool IsAllowed(CharacterAgent agent)
    {
        switch (agent.role)
        {
            case CharacterRole.Employee:
                return allowShopkeepers;
            case CharacterRole.Player:
                return allowShopkeepers;
            case CharacterRole.NPC:
                return allowCustomers;
            case CharacterRole.Customer:
                return allowCustomers;
            case CharacterRole.ShopOwner:
                return allowShopkeepers;
            case CharacterRole.Hero:
                return allowCustomers;
            default:
                return false;
        }
    }

#if UNITY_EDITOR
    // --------------------------------------------------------------------
    // Editor Visualization
    // --------------------------------------------------------------------

    private void OnDrawGizmos()
    {
        switch (slotType)
        {
            case SlotType.StaffClaimable:
                Gizmos.color = IsOccupied ? Color.red : Color.cyan;
                Gizmos.DrawWireSphere(Transform.position, 0.12f);
                break;

            case SlotType.StaffPath:
                Gizmos.color = Color.cyan;
                Gizmos.DrawSphere(Transform.position, 0.12f);
                break;

            case SlotType.StaffQueue:
                Gizmos.color = IsOccupied ? Color.red : Color.cyan;
                Gizmos.DrawWireSphere(Transform.position, 0.12f);
                break;

            case SlotType.CustomerClaimable:
                Gizmos.color = IsOccupied ? Color.red : Color.magenta;
                Gizmos.DrawWireSphere(Transform.position, 0.12f);
                break;

            case SlotType.PublicPath:
                Gizmos.color = Color.magenta;
                Gizmos.DrawSphere(Transform.position, 0.12f);
                break;

            case SlotType.CustomerQueue:
                Gizmos.color = IsOccupied ? Color.red : Color.magenta;
                Gizmos.DrawWireSphere(Transform.position, 0.12f);
                break;
        }
    }

    private void OnValidate()
    {
        switch (slotType)
        {
            case SlotType.StaffClaimable:
                allowShopkeepers = true;
                allowCustomers = false;
                isClaimable = true;
                break;

            case SlotType.StaffPath:
                allowShopkeepers = true;
                allowCustomers = false;
                isClaimable = false;
                break;

            case SlotType.CustomerClaimable:
                allowShopkeepers = false;
                allowCustomers = true;
                isClaimable = true;
                break;

            case SlotType.PublicPath:
                allowShopkeepers = false;
                allowCustomers = true;
                isClaimable = false;
                break;
        }

        // Default the slot transform to this object if not manually assigned.
        slotTransform = this.transform;
    }
#endif
}
