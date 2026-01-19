#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(WorldGraphRoot))]
public class WorldGraphRootEditor : Editor
{
    private enum ToolMode { None, PlaceNode, Connect, InsertPath }

    private ToolMode _mode = ToolMode.None;
    private WorldNodeKind _placeKind = WorldNodeKind.WorldLocation;
    private bool _placeTransitOnly = false;

    private WorldNode _first; // connect selection
    private int _pathCount = 2;
    private bool _pathNodesTransitOnly = true;

    private static readonly Dictionary<WorldNodeKind, string> KindShort = new()
    {
        { WorldNodeKind.WorldLocation, "World" },
        { WorldNodeKind.Marketplace, "Market" },
        { WorldNodeKind.ShopStall, "Stall" },
        { WorldNodeKind.Attraction, "Attr" },
        { WorldNodeKind.Delivery, "Deliv" },
        { WorldNodeKind.Storage, "Store" },
        { WorldNodeKind.Workbench, "Bench" },
        { WorldNodeKind.ItemNode, "Item" },
        { WorldNodeKind.PathNode, "Path" }
    };

    public override void OnInspectorGUI()
    {
        var root = (WorldGraphRoot)target;

        EditorGUILayout.Space(6);
        DrawDefaultInspector();

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("World Graph Tool", EditorStyles.boldLabel);

        using (new EditorGUILayout.VerticalScope("box"))
        {
            EditorGUILayout.LabelField("Mode", EditorStyles.miniBoldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Toggle(_mode == ToolMode.PlaceNode, "Place", "Button")) _mode = ToolMode.PlaceNode;
                if (GUILayout.Toggle(_mode == ToolMode.Connect, "Connect", "Button")) _mode = ToolMode.Connect;
                if (GUILayout.Toggle(_mode == ToolMode.InsertPath, "Insert Path", "Button")) _mode = ToolMode.InsertPath;
                if (GUILayout.Toggle(_mode == ToolMode.None, "Off", "Button")) _mode = ToolMode.None;
            }

            EditorGUILayout.Space(6);

            if (_mode == ToolMode.PlaceNode)
            {
                _placeKind = (WorldNodeKind)EditorGUILayout.EnumPopup("Kind", _placeKind);
                _placeTransitOnly = EditorGUILayout.Toggle("Transit Only", _placeTransitOnly);
                EditorGUILayout.HelpBox("Click in Scene to place a node prefab for that kind.", MessageType.Info);
            }

            if (_mode == ToolMode.Connect)
            {
                EditorGUILayout.HelpBox("Click Node A, then click Node B to connect.", MessageType.Info);
                if (_first) EditorGUILayout.LabelField("First: " + _first.name);
                else EditorGUILayout.LabelField("First: (none)");
                if (GUILayout.Button("Clear Selection")) _first = null;
            }

            if (_mode == ToolMode.InsertPath)
            {
                _pathCount = Mathf.Clamp(EditorGUILayout.IntField("Path Nodes", _pathCount), 1, 64);
                _pathNodesTransitOnly = EditorGUILayout.Toggle("Path Nodes Transit Only", _pathNodesTransitOnly);
                EditorGUILayout.HelpBox("Click Node A, then Node B: creates PathNodes between them and connects the chain.", MessageType.Info);
                if (_first) EditorGUILayout.LabelField("First: " + _first.name);
                else EditorGUILayout.LabelField("First: (none)");
                if (GUILayout.Button("Clear Selection")) _first = null;
            }
        }

        EditorGUILayout.Space(10);
        using (new EditorGUILayout.VerticalScope("box"))
        {
            EditorGUILayout.LabelField("Layout Asset", EditorStyles.miniBoldLabel);

            using (new EditorGUILayout.HorizontalScope())
            {
                GUI.enabled = root.layoutAsset != null;
                if (GUILayout.Button("Save To Asset")) SaveToAsset(root);
                if (GUILayout.Button("Load From Asset")) LoadFromAsset(root);
                GUI.enabled = true;
            }
        }

        // Keep Scene interaction alive
        if (GUI.changed) SceneView.RepaintAll();
    }

    private void OnEnable()
    {
        SceneView.duringSceneGui += DuringSceneGUI;
    }

    private void OnDisable()
    {
        SceneView.duringSceneGui -= DuringSceneGUI;
    }

    private void DuringSceneGUI(SceneView sv)
    {
        if (_mode == ToolMode.None) return;

        Event e = Event.current;
        if (e == null) return;

        // Don’t steal mouse when alt/ctrl for orbit/pan
        if (e.alt) return;

        // Left click only
        if (e.type != EventType.MouseDown || e.button != 0) return;

        // Avoid clicking through UI
        if (GUIUtility.hotControl != 0) return;

        var root = (WorldGraphRoot)target;
        if (!root) return;

        // Raycast against scene colliders; fallback to ground plane at root.y
        Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);

        if (_mode == ToolMode.PlaceNode)
        {
            if (!TryGetPlacementPoint(ray, root.transform.position.y, out var point, out var rot))
                return;

            PlaceNode(root, _placeKind, point, rot, _placeTransitOnly, contextA: null, contextB: null);
            e.Use();
            return;
        }

        // For connect/path, we need a clicked node
        var clicked = PickNodeUnderMouse(ray);
        if (!clicked) return;

        if (_mode == ToolMode.Connect)
        {
            HandleConnect(clicked);
            e.Use();
            return;
        }

        if (_mode == ToolMode.InsertPath)
        {
            HandleInsertPath(root, clicked);
            e.Use();
            return;
        }
    }

    private static bool TryGetPlacementPoint(Ray ray, float fallbackY, out Vector3 point, out Quaternion rot)
    {
        if (Physics.Raycast(ray, out var hit, 10000f))
        {
            point = hit.point;
            rot = Quaternion.LookRotation(Vector3.ProjectOnPlane(hit.normal, Vector3.up).sqrMagnitude > 0.001f
                ? Vector3.ProjectOnPlane(-ray.direction, Vector3.up).normalized
                : Vector3.forward);
            return true;
        }

        // Fallback plane
        Plane plane = new Plane(Vector3.up, new Vector3(0, fallbackY, 0));
        if (plane.Raycast(ray, out float enter))
        {
            point = ray.GetPoint(enter);
            rot = Quaternion.identity;
            return true;
        }

        point = default;
        rot = default;
        return false;
    }

    private static WorldNode PickNodeUnderMouse(Ray ray)
    {
        if (Physics.Raycast(ray, out var hit, 10000f))
        {
            return hit.collider.GetComponentInParent<WorldNode>();
        }

        // If no collider, try handle picking via selection under cursor:
        // (Optional: you can add a small handle picker later; keeping compact.)
        return null;
    }

    private void HandleConnect(WorldNode clicked)
    {
        if (_first == null)
        {
            _first = clicked;
            Selection.activeObject = clicked.gameObject;
            return;
        }

        if (_first == clicked)
        {
            _first = null;
            return;
        }

        Undo.RecordObject(_first, "Connect Nodes");
        Undo.RecordObject(clicked, "Connect Nodes");
        _first.Connect(clicked);
        EditorUtility.SetDirty(_first);
        EditorUtility.SetDirty(clicked);

        _first = null;
    }

    private void HandleInsertPath(WorldGraphRoot root, WorldNode clicked)
    {
        if (_first == null)
        {
            _first = clicked;
            Selection.activeObject = clicked.gameObject;
            return;
        }

        if (_first == clicked)
        {
            _first = null;
            return;
        }

        // Remove any direct connection to avoid parallel routes unless you want them.
        Undo.RecordObject(_first, "Insert Path");
        Undo.RecordObject(clicked, "Insert Path");
        _first.Disconnect(clicked);

        // Create intermediate path nodes evenly spaced
        var aPos = _first.Anchor.position;
        var bPos = clicked.Anchor.position;
        var dir = (bPos - aPos);

        WorldNode prev = _first;
        for (int i = 0; i < _pathCount; i++)
        {
            float t = (i + 1f) / (_pathCount + 1f);
            var p = aPos + dir * t;

            var n = PlaceNode(root, WorldNodeKind.PathNode, p, Quaternion.identity, _pathNodesTransitOnly, _first, clicked);
            if (n)
            {
                Undo.RecordObject(prev, "Insert Path");
                Undo.RecordObject(n, "Insert Path");
                prev.Connect(n);
                prev = n;
            }
        }

        Undo.RecordObject(prev, "Insert Path");
        Undo.RecordObject(clicked, "Insert Path");
        prev.Connect(clicked);

        _first = null;
    }

    private static WorldNode PlaceNode(
        WorldGraphRoot root,
        WorldNodeKind kind,
        Vector3 position,
        Quaternion rotation,
        bool transitOnly,
        WorldNode contextA,
        WorldNode contextB)
    {
        var prefab = root.PrefabFor(kind);
        if (!prefab)
        {
            Debug.LogWarning($"No prefab mapped for {kind} on {root.name}.");
            return null;
        }

        // Determine parent transform based on hierarchy rule + context (especially for PathNodes)
        Transform parent = ChooseParent(root, kind, contextA, contextB);

        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab.gameObject, parent);
        Undo.RegisterCreatedObjectUndo(go, "Place Node");

        go.transform.position = position;
        go.transform.rotation = rotation;

        var node = go.GetComponent<WorldNode>();
        node.SetKind(kind);
        node.SetTransitOnly(transitOnly);

        // Nice naming
        string shortName = KindShort.TryGetValue(kind, out var s) ? s : kind.ToString();
        go.name = $"{shortName}_{node.Id[..6]}";

        Selection.activeObject = go;
        EditorUtility.SetDirty(node);

        return node;
    }

    private static Transform ChooseParent(WorldGraphRoot root, WorldNodeKind kind, WorldNode a, WorldNode b)
    {
        // If placing a PathNode between two nodes, parent it under their shared “lowest layer” container.
        if (kind == WorldNodeKind.PathNode && a && b)
        {
            // If same parent, use it. Otherwise use root.
            if (a.transform.parent == b.transform.parent && a.transform.parent != null)
                return a.transform.parent;

            // If one is inside the other (rare), pick the deeper
            if (b.transform.IsChildOf(a.transform)) return a.transform;
            if (a.transform.IsChildOf(b.transform)) return b.transform;

            return root.transform;
        }

        // For regular nodes, use the explicit hierarchy rules:
        var parentKind = WorldGraphRoot.ParentKindFor(kind);
        if (parentKind == null)
            return root.transform;

        // Prefer: if selection has a suitable parent, use it
        var selected = Selection.activeGameObject ? Selection.activeGameObject.GetComponentInParent<WorldNode>() : null;
        if (selected && selected.Kind == parentKind.Value)
            return selected.transform;

        // Otherwise find a node of that kind under root (first match)
        var candidates = root.GetComponentsInChildren<WorldNode>(true);
        foreach (var c in candidates)
            if (c.Kind == parentKind.Value)
                return c.transform;

        // Fallback to root if no parent kind exists yet
        return root.transform;
    }

    private static void SaveToAsset(WorldGraphRoot root)
    {
        var asset = root.layoutAsset;
        if (!asset) return;

        var all = root.GetComponentsInChildren<WorldNode>(true);
        var byId = all.ToDictionary(n => n.Id, n => n);

        asset.nodes.Clear();
        asset.edges.Clear();

        // Nodes
        foreach (var n in all)
        {
            var parentNode = n.transform.parent ? n.transform.parent.GetComponentInParent<WorldNode>() : null;

            asset.nodes.Add(new WorldGraphLayout.NodeRecord
            {
                id = n.Id,
                kind = n.Kind,
                position = n.transform.position,
                rotation = n.transform.rotation,
                parentId = parentNode ? parentNode.Id : "",
                transitOnly = n.TransitOnly
            });
        }

        // Undirected edges (store once)
        var edgeSet = new HashSet<(string a, string b)>();
        foreach (var n in all)
        {
            foreach (var nb in n.Neighbors)
            {
                if (!nb) continue;
                string a = n.Id;
                string b = nb.Id;
                if (string.CompareOrdinal(a, b) > 0) (a, b) = (b, a);
                if (edgeSet.Add((a, b)))
                    asset.edges.Add(new WorldGraphLayout.EdgeRecord { a = a, b = b });
            }
        }

        EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssets();
        Debug.Log($"Saved layout: {asset.nodes.Count} nodes, {asset.edges.Count} edges -> {asset.name}");
    }

    private static void LoadFromAsset(WorldGraphRoot root)
    {
        var asset = root.layoutAsset;
        if (!asset) return;

        // Destroy existing nodes under root (but keep the root itself)
        var existing = root.GetComponentsInChildren<WorldNode>(true)
            .Where(n => n.gameObject != root.gameObject)
            .ToArray();

        foreach (var n in existing)
        {
            Undo.DestroyObjectImmediate(n.gameObject);
        }

        // Recreate nodes
        var created = new Dictionary<string, WorldNode>();

        // First pass: create all nodes under root temporarily
        foreach (var rec in asset.nodes)
        {
            var prefab = root.PrefabFor(rec.kind);
            if (!prefab)
            {
                Debug.LogWarning($"Missing prefab for {rec.kind}. Skipping node {rec.id}.");
                continue;
            }

            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab.gameObject, root.transform);
            Undo.RegisterCreatedObjectUndo(go, "Load Layout");

            go.transform.position = rec.position;
            go.transform.rotation = rec.rotation;

            var node = go.GetComponent<WorldNode>();
            node.SetKind(rec.kind);
            node.SetTransitOnly(rec.transitOnly);

            go.name = $"{rec.kind}_{rec.id[..6]}";
            created[rec.id] = node;
        }

        // Second pass: restore parenting by parentId
        foreach (var rec in asset.nodes)
        {
            if (!created.TryGetValue(rec.id, out var node)) continue;

            if (!string.IsNullOrEmpty(rec.parentId) && created.TryGetValue(rec.parentId, out var parent))
            {
                node.transform.SetParent(parent.transform, true);
            }
            else
            {
                node.transform.SetParent(root.transform, true);
            }
        }

        // Third pass: restore edges
        foreach (var e in asset.edges)
        {
            if (!created.TryGetValue(e.a, out var a)) continue;
            if (!created.TryGetValue(e.b, out var b)) continue;

            Undo.RecordObject(a, "Load Layout");
            Undo.RecordObject(b, "Load Layout");
            a.Connect(b);
            EditorUtility.SetDirty(a);
            EditorUtility.SetDirty(b);
        }

        Debug.Log($"Loaded layout: {created.Count} nodes, {asset.edges.Count} edges from {asset.name}");
    }
}
#endif
