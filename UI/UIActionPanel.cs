using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIActionPanel : MonoBehaviour
{
    [Header("Wiring")]
    [SerializeField] private Transform buttonContainer;
    [SerializeField] private Button buttonPrefab;

    // pooled buttons
    private readonly List<Button> _pool = new();
    private int _activeCount = 0;

    // simple change detection to avoid rebuilding every time if identical
    private readonly List<NodeActionDefinition> _last = new();
    private int _lastCtxHash;

    public void SetActions(
        IReadOnlyList<NodeActionDefinition> actions,
        ActionContext context,
        Action<NodeActionDefinition, ActionContext> onActionClicked)
    {
        if (actions == null)
        {
            Clear();
            return;
        }

        int ctxHash = HashContext(context);
        if (IsSame(actions, ctxHash))
            return;

        Cache(actions, ctxHash);

        _activeCount = 0;

        for (int i = 0; i < actions.Count; i++)
        {
            var def = actions[i];
            if (def == null) continue;
            if (!def.IsVisible(in context)) continue;

            var btn = GetOrCreate(_activeCount++);
            btn.gameObject.SetActive(true);

            var tmp = btn.GetComponentInChildren<TMP_Text>();
            if (tmp != null) tmp.text = def.displayName;

            btn.interactable = def.CanExecute(in context);

            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() =>
{
    onActionClicked?.Invoke(def, default);
});
        }

        // hide unused pooled buttons
        for (int i = _activeCount; i < _pool.Count; i++)
        {
            if (_pool[i] != null)
                _pool[i].gameObject.SetActive(false);
        }
    }

    public void Clear()
    {
        _activeCount = 0;
        _last.Clear();
        _lastCtxHash = 0;

        for (int i = 0; i < _pool.Count; i++)
        {
            if (_pool[i] != null)
                _pool[i].gameObject.SetActive(false);
        }
    }

    private Button GetOrCreate(int index)
    {
        while (_pool.Count <= index)
        {
            var btn = Instantiate(buttonPrefab, buttonContainer);
            btn.gameObject.SetActive(false);
            _pool.Add(btn);
        }
        return _pool[index];
    }

private int HashContext(ActionContext ctx)
{
    unchecked
    {
        int h = 17;
        h = h * 31 + (ctx.Agent != null ? ctx.Agent.GetInstanceID() : 0);
        h = h * 31 + (ctx.Node != null ? ctx.Node.GetInstanceID() : 0);
        return h;
    }
}

    private bool IsSame(IReadOnlyList<NodeActionDefinition> actions, int ctxHash)
    {
        if (ctxHash != _lastCtxHash) return false;
        if (actions.Count != _last.Count) return false;

        for (int i = 0; i < actions.Count; i++)
            if (actions[i] != _last[i]) return false;

        return true;
    }

    private void Cache(IReadOnlyList<NodeActionDefinition> actions, int ctxHash)
    {
        _lastCtxHash = ctxHash;
        _last.Clear();
        for (int i = 0; i < actions.Count; i++)
            _last.Add(actions[i]);
    }
}
