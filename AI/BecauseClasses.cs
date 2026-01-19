using UnityEngine;


public class BecauseClasses : MonoBehaviour
{
    public enum BecauseType
    {
        None,
        emptyHands,
        LacksItem,
        IsBored,
        IsHungry,
        IsTired
    }
    public BecauseType becauseType;
    public bool cleared(CharacterAgent agent)
    {
        switch (becauseType)
        {
            case BecauseType.None:
                return true;
            case BecauseType.emptyHands:
                return agent.hands.IsEmpty();
            default:
                return false;
        }
    }
}
