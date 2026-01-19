using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Curio/World Graph Layout")]
public class WorldGraphLayout : ScriptableObject
{
    [Serializable]
    public struct NodeRecord
    {
        public string id;
        public WorldNodeKind kind;

        // World-space position for simplicity (works across parent transforms if you re-parent later)
        public Vector3 position;
        public Quaternion rotation;

        public string parentId;   // preserve hierarchy
        public bool transitOnly;
    }

    [Serializable]
    public struct EdgeRecord
    {
        public string a;
        public string b;
    }

    public List<NodeRecord> nodes = new();
    public List<EdgeRecord> edges = new();
}
