using System;
using System.Collections.Generic;
using UnityEngine;

public enum WorldNodeKind
{
    // Top layer
    WorldLocation,   // Spawn, Despawn, Marketplace entry, future: Town/Campground

    // Marketplace layer
    Marketplace,     // root container node for the marketplace itself (optional)
    ShopStall,
    Attraction,

    // Stall layer
    Delivery,
    Storage,
    Workbench,
    ItemNode,

    // Pathing
    PathNode         // corridor/avoidance chain nodes
}

/// <summary>
/// Smallest possible “place in the world graph”.
/// Connections are undirected by default (stored as neighbor references).
/// </summary>
[DisallowMultipleComponent]
public class WorldNode : MonoBehaviour
{
    [SerializeField] private string id = Guid.NewGuid().ToString("N");
    [SerializeField] private WorldNodeKind kind;

    [Header("Targeting / Travel Rules")]
    [Tooltip("If true, AI/agents should not select this as a final destination; it's a pass-through node.")]
    [SerializeField] private bool transitOnly = false;

    [Tooltip("Optional. If null, transform is used as the node’s anchor.")]
    [SerializeField] private Transform anchor;

    [Header("Connections (neighbors)")]
    [SerializeField] private List<WorldNode> neighbors = new();

    public string Id => id;
    public WorldNodeKind Kind => kind;
    public bool TransitOnly => transitOnly;
    public Transform Anchor => anchor ? anchor : transform;
    public IReadOnlyList<WorldNode> Neighbors => neighbors;

    public void SetKind(WorldNodeKind k) => kind = k;
    public void SetTransitOnly(bool v) => transitOnly = v;

    public bool HasNeighbor(WorldNode other) => other != null && neighbors.Contains(other);

    public void Connect(WorldNode other)
    {
        if (!other || other == this) return;
        if (!neighbors.Contains(other)) neighbors.Add(other);
        if (!other.neighbors.Contains(this)) other.neighbors.Add(this);
    }

    public void Disconnect(WorldNode other)
    {
        if (!other || other == this) return;
        neighbors.Remove(other);
        other.neighbors.Remove(this);
    }

    public void DisconnectAll()
    {
        for (int i = neighbors.Count - 1; i >= 0; i--)
        {
            var n = neighbors[i];
            if (n) n.neighbors.Remove(this);
        }
        neighbors.Clear();
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        // Keep gizmos cheap.
        Gizmos.matrix = Matrix4x4.identity;

        // Color by kind (simple, readable).
        Gizmos.color = kind switch
        {
            WorldNodeKind.WorldLocation => new Color(0.3f, 0.8f, 1.0f, 0.9f),
            WorldNodeKind.Marketplace   => new Color(0.4f, 1.0f, 0.4f, 0.9f),
            WorldNodeKind.ShopStall     => new Color(1.0f, 0.8f, 0.3f, 0.9f),
            WorldNodeKind.Attraction    => new Color(0.9f, 0.5f, 1.0f, 0.9f),
            WorldNodeKind.PathNode      => new Color(0.8f, 0.8f, 0.8f, 0.9f),
            _                           => new Color(1.0f, 1.0f, 1.0f, 0.9f),
        };

        float r = (kind == WorldNodeKind.PathNode) ? 0.08f : 0.12f;
        if (transitOnly) r *= 0.85f;

        var p = Anchor.position;
        Gizmos.DrawSphere(p, r);

        // Lines to neighbors (draw only one direction to reduce clutter)
        Gizmos.color = new Color(Gizmos.color.r, Gizmos.color.g, Gizmos.color.b, 0.5f);
        for (int i = 0; i < neighbors.Count; i++)
        {
            var n = neighbors[i];
            if (!n) continue;
            if (string.CompareOrdinal(id, n.id) < 0) // avoid double drawing
                Gizmos.DrawLine(p, n.Anchor.position);
        }
    }
#endif
}
