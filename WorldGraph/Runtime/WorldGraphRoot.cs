using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class WorldGraphRoot : MonoBehaviour
{
    [Header("Optional: favorite layout asset")]
    public WorldGraphLayout layoutAsset;

    [Header("Prefab palette (kind -> prefab)")]
    public List<KindPrefab> prefabs = new();

    [System.Serializable]
    public struct KindPrefab
    {
        public WorldNodeKind kind;
        public WorldNode prefab;
    }

    private Dictionary<WorldNodeKind, WorldNode> _prefabLookup;

    public WorldNode PrefabFor(WorldNodeKind kind)
    {
        _prefabLookup ??= BuildLookup();
        return _prefabLookup.TryGetValue(kind, out var p) ? p : null;
    }

    private Dictionary<WorldNodeKind, WorldNode> BuildLookup()
    {
        var d = new Dictionary<WorldNodeKind, WorldNode>();
        foreach (var kp in prefabs)
        {
            if (kp.prefab && !d.ContainsKey(kp.kind))
                d.Add(kp.kind, kp.prefab);
        }
        return d;
    }

    /// <summary>
    /// Hierarchy rule: choose the parent kind for a newly placed node.
    /// This matches your world → marketplace → stall → internal node structure.
    /// </summary>
    public static WorldNodeKind? ParentKindFor(WorldNodeKind child)
    {
        return child switch
        {
            WorldNodeKind.Marketplace   => WorldNodeKind.WorldLocation,
            WorldNodeKind.ShopStall     => WorldNodeKind.Marketplace,
            WorldNodeKind.Attraction    => WorldNodeKind.Marketplace,

            WorldNodeKind.Delivery      => WorldNodeKind.ShopStall,
            WorldNodeKind.Storage       => WorldNodeKind.ShopStall,
            WorldNodeKind.Workbench     => WorldNodeKind.ShopStall,
            WorldNodeKind.ItemNode      => WorldNodeKind.ShopStall,

            // PathNodes should live under the “lowest sensible layer” (editor will choose);
            // return null here so the editor decides based on the connection context.
            WorldNodeKind.PathNode      => null,

            _ => null
        };
    }
}
