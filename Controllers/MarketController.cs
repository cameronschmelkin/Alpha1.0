using System.Collections.Generic;
using UnityEngine;

public class MarketController : MonoBehaviour
{
    public List<StallManager> marketStalls;
    public ClaimManager marketEntrance;
    public GameObject spawnPoint;
    public GameObject despawnPoint;


    void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        foreach (StallManager stall in marketStalls)
        {
            if (stall.stallEntrance != null)
            {

                Gizmos.DrawLine(stall.stallEntrance.Transform.position, marketEntrance.Transform.position);
            }

        }
        Gizmos.DrawLine(spawnPoint.transform.position, marketEntrance.Transform.position);
        Gizmos.DrawLine(despawnPoint.transform.position, marketEntrance.Transform.position);
    }
}
