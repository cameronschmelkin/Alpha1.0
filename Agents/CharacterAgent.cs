using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

[DisallowMultipleComponent]
[RequireComponent(typeof(MovementManager))]
[RequireComponent(typeof(InventoryManager))]
[RequireComponent(typeof(PersonalityManager))]
[RequireComponent(typeof(JournalManager))]
public class CharacterAgent : MonoBehaviour, IAgentMovement
{
    private Coroutine _flow;

    [Header("Identity")]
    public CharacterRole role = CharacterRole.NPC;
    public string characterName;

    [Header("Managers")]
    public MovementManager feet;
    public InventoryManager hands;
    public PersonalityManager brain;
    public JournalManager memory;

    [Header("State")]
    public NodeManager currentNode;
    public ClaimManager activeClaim;
    public ClaimManager lastClaim;

    [Header("Actions")]
    [SerializeField] private List<NodeActionDefinition> intrinsicActions = new(); // “inherited actions”
    public List<NodeActionDefinition> availableActions = new();

    public event Action<IReadOnlyList<NodeActionDefinition>, ActionContext> OnActionsChanged;

    [Header("Tick")]
    public int tickpersecond = 5;

    public Vector3 targetPosition;
    [SerializeField] private float repathDistance = 0.05f;

    private PlayerAgent playerControlled;
    public bool IsPlayerControlled => playerControlled != null;

    private void Awake()
    {
        findReferences();

        targetPosition = transform.position;
    }

    private void OnEnable()
    {
        if (GameController.Instance != null)
            GameController.Instance.RegisterControllable(this);

        if (_flow != null) StopCoroutine(_flow);
        _flow = StartCoroutine(Flow());
    }

    private void OnDisable()
    {
        if (GameController.Instance != null)
            GameController.Instance.UnregisterControllable(this);

        if (_flow != null) StopCoroutine(_flow);
        _flow = null;
    }


    public void SetPlayerControl(PlayerAgent player)
    {
        playerControlled = player;

        // When possessed: stop AI (you said “fully stop”), but still allow movement from player commands.
        // So we do NOT stop the Flow coroutine; we just don’t do any AI decision-making in it.
        // Also evaluate objectives fresh on release (handled on ClearPlayerControl).
    }

    public void ClearPlayerControl(PlayerAgent player)
    {
        if (playerControlled == player)
            playerControlled = null;

        // On release, evaluate objectives fresh: that’s your AI system’s job.
        // Here we just ensure the agent is in a clean state.
        // (Hook your AI brain here later.)
    }

    private IEnumerator Flow()
    {
        var wait = new WaitForSeconds(1f / Mathf.Max(1, tickpersecond));

        while (true)
        {
            // Movement is allowed whether AI or Player is driving, because both set targetPosition.
            float dist = Vector3.Distance(transform.position, targetPosition);
            if (dist > repathDistance)
            {
                yield return feet.MoveTo(targetPosition, this);
            }

            // AI decision-making would go here ONLY when not player-controlled.
            // if (!IsPlayerControlled) { ... AI ... }
            if (!IsPlayerControlled)
            {
                Debug.Log($"{characterName} is thinking...");
                yield return brain.tryAction();
            }

            yield return wait;
        }
    }

    public void OnArrived()
    {
        Vector3 direction = currentNode.transform.position - transform.position;
        direction.y = 0f; // critical: prevents tilting up/down
        brain.isTrying = false;
        if (direction.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
        RefreshActionsForActiveNode();
    }

    public void RefreshActionsForActiveNode()
    {
        availableActions.Clear();

        // Node actions
        if (currentNode != null && currentNode.nodeActions != null)
        {
            for (int i = 0; i < currentNode.nodeActions.Length; i++)
            {
                var a = currentNode.nodeActions[i];
                if (a != null) availableActions.Add(a);
            }
        }

        // Intrinsic / inherited actions
        for (int i = 0; i < intrinsicActions.Count; i++)
        {
            var a = intrinsicActions[i];
            if (a != null) availableActions.Add(a);
        }

        var ctx = new ActionContext(this, currentNode);
        OnActionsChanged?.Invoke(availableActions.AsReadOnly(), ctx);
    }

    public void ClearActions()
    {
        availableActions.Clear();
        var ctx = new ActionContext(this, currentNode);
        OnActionsChanged?.Invoke(availableActions.AsReadOnly(), ctx);
    }

    private void findReferences()
    {
        if (feet == null) feet = GetComponent<MovementManager>();
        if (hands == null) hands = GetComponent<InventoryManager>();
        if (brain == null) brain = GetComponent<PersonalityManager>();
        if (memory == null) memory = GetComponent<JournalManager>();
    }
}