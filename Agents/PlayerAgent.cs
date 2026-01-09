using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class PlayerAgent : MonoBehaviour
{
    [Header("Identity")]
    //[SerializeField] private int playerIndex = 0; // future multiplayer slot

    [Header("Input")]
    public Camera cam;
    public LayerMask clickableMask;
    public InputActionAsset inputActions;
    private InputAction clickAction;
    private bool _clickQueued;
    private Vector2 _queuedScreenPos;

    [Header("UI")]
    public HudManager hudManager;

    private CharacterAgent _boundAgent;

    private CharacterAgent Controlled => GameController.Instance != null
        ? GameController.Instance.GetControlled(this)
        : null;

    private void OnEnable()
    {
        if (cam == null) cam = Camera.main;
        if (cam == null || inputActions == null) return;

        var map = inputActions.FindActionMap("Gameplay");
        map?.Enable();

        clickAction = map?.FindAction("onClick") ?? inputActions.FindAction("Gameplay/onClick");
        if (clickAction != null)
        {
            clickAction.performed += OnClick;
            clickAction.Enable();
        }

        if (GameController.Instance != null)
            GameController.Instance.OnControlChanged += OnControlChanged;

        // If we already control someone (eg scene reload), bind UI.
        BindToControlledCharacter(Controlled);
    }

    private void OnDisable()
    {
        if (clickAction != null)
            clickAction.performed -= OnClick;
        clickAction?.Disable();

        var map = inputActions.FindActionMap("Gameplay");
        map?.Disable();

        if (GameController.Instance != null)
            GameController.Instance.OnControlChanged -= OnControlChanged;

        BindToControlledCharacter(null);
    }
    private void Update()
    {
        if (!_clickQueued) return;
        _clickQueued = false;

        // Now the EventSystem has updated for this frame, so this is reliable.
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        var agent = Controlled;
        if (agent == null || cam == null) return;

        Ray ray = cam.ScreenPointToRay(_queuedScreenPos);

        if (!Physics.Raycast(ray, out RaycastHit hit, 1000f, clickableMask))
            return;

        var node = hit.collider.GetComponent<NodeManager>()
                ?? hit.collider.GetComponentInParent<NodeManager>();

        if (node != null)
            agent.feet.MoveToNode(node, agent);
    }


    public void CycleActiveAgent()
    {
        if (GameController.Instance == null) return;
        GameController.Instance.CycleNext(this);
    }

    private void OnControlChanged(PlayerAgent player, CharacterAgent newAgent)
    {
        if (player != this) return;
        BindToControlledCharacter(newAgent);
    }

    private void BindToControlledCharacter(CharacterAgent agent)
    {
        // 🔴 Unsubscribe from previous agent
        if (_boundAgent != null)
            _boundAgent.OnActionsChanged -= OnAgentActionsChanged;

        _boundAgent = agent;

        // Clear UI immediately so old buttons vanish
        if (hudManager != null && hudManager.actionPanelUI != null)
            hudManager.actionPanelUI.Clear();

        if (_boundAgent == null)
        {
            if (hudManager != null)
                hudManager.UpdateActiveCharacterName("—");
            return;
        }

        if (hudManager != null)
            hudManager.UpdateActiveCharacterName(_boundAgent.characterName);

        // 🟢 Subscribe to new agent
        _boundAgent.OnActionsChanged += OnAgentActionsChanged;

        // Force immediate rebuild
        _boundAgent.RefreshActionsForActiveNode();
    }


private void OnAgentActionsChanged(
    IReadOnlyList<NodeActionDefinition> actions,
    ActionContext ignored)
{
    if (hudManager == null || hudManager.actionPanelUI == null)
        return;

    hudManager.actionPanelUI.SetActions(actions, ignored, (def, _) =>
    {
        var agent = Controlled;
        if (agent == null) return;

        var freshCtx = new ActionContext(agent, agent.currentNode);

        if (!def.CanExecute(in freshCtx)) return;

        def.Execute(in freshCtx);

        // refresh after action
        agent.RefreshActionsForActiveNode();
    });
}


    private void OnClick(InputAction.CallbackContext ctx)
    {
        // Just queue; do NOT raycast or query UI here.
        _clickQueued = true;
        _queuedScreenPos = Mouse.current.position.ReadValue();
    }


}
