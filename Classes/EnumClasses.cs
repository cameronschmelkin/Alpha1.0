
public enum Elements
{
    Water,
    Air,
    Earth,
    Fire,
    Light,
    None,
}
public enum Philosophies
{
    Alchemic,
    Runic,
    Mnemonic,
    Ferric,
    Harmonic,
    None,
}
public enum CharacterRole
{
    Player,
    Employee,
    ShopOwner,
    Hero,
    Customer,
    NPC,
}
public enum AIBut
{
    None = 0,

    // Inventory / body
    HandsFull,
    InventoryFull,

    // World / navigation
    NoPathToTarget,
    NodeClaimedByOther,

    // Actors
    NoStaffAvailable,
    NoCustomerAvailable,

    // Requirements
    MissingRequiredItem,
    MissingWorkbench,

    // Time / pacing
    OnCooldown,
    TooImpatientToWait,
    Timeout,
}

public class ActionResult
{
    public bool succeeded;
    public string message;
}
public enum SlotType
{
    StaffClaimable,     // A staff member stands here and performs an action
    StaffPath,          // A non-claimable waypoint for staff movement
    StaffQueue,         // A claimable waiting position for staff
    CustomerClaimable,  // A customer stands here to interact
    CustomerQueue,      // A claimable waiting position for customers
    PublicPath,         // A non-claimable waypoint for any character
}
public enum AIBecause
{
    None = 0,

    // Inventory / readiness
    HasFreeHands,
    HasRequiredItems,
    HasRequiredGold,

    // World state
    ItemAvailable,
    StallAvailable,
    WorkbenchAvailable,

    // Social / actor state
    StaffPresent,
    CustomerPresent
}
