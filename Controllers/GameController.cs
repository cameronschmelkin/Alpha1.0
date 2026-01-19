using System;
using System.Collections.Generic;
using UnityEngine;

    [DefaultExecutionOrder(-100)]
    [DisallowMultipleComponent]
    public class GameController : MonoBehaviour
    {
        public static GameController Instance { get; private set; }

        [Header("Registered Characters")]
        [SerializeField] private List<CharacterAgent> controllableCharacters = new();

        // Future-proof: map each PlayerAgent to the character they currently control.
        private readonly Dictionary<PlayerAgent, CharacterAgent> _controlledByPlayer = new();
        public CharacterAgent ControlledCharacter;

        public event Action<PlayerAgent, CharacterAgent> OnControlChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void RegisterControllable(CharacterAgent agent)
        {
            if (agent == null) return;
            if (!controllableCharacters.Contains(agent))
                controllableCharacters.Add(agent);
        }

        public void UnregisterControllable(CharacterAgent agent)
        {
            if (agent == null) return;
            controllableCharacters.Remove(agent);
        }

        public CharacterAgent GetControlled(PlayerAgent player)
        {
            if (player == null) return null;
            _controlledByPlayer.TryGetValue(player, out var agent);
            return agent;
        }

        public bool TryControl(PlayerAgent player, CharacterAgent agent)
        {
            if (player == null || agent == null) return false;
            if (!controllableCharacters.Contains(agent)) return false;

            // Release any current control first.
            ReleaseControl(player);

            _controlledByPlayer[player] = agent;
            agent.SetPlayerControl(player);

            OnControlChanged?.Invoke(player, agent);
            return true;
        }

        public void ReleaseControl(PlayerAgent player)
        {
            if (player == null) return;

            if (_controlledByPlayer.TryGetValue(player, out var current) && current != null)
                current.ClearPlayerControl(player);

            _controlledByPlayer.Remove(player);
            OnControlChanged?.Invoke(player, null);
        }

        public CharacterAgent CycleNext(PlayerAgent player)
        {
            if (player == null) return null;
            if (controllableCharacters.Count == 0) return null;

            var current = GetControlled(player);
            int startIndex = Mathf.Max(0, controllableCharacters.IndexOf(current));
            int nextIndex = (startIndex + 1) % controllableCharacters.Count;
            Debug.Log($"Now controlling character index: {nextIndex}");
            var next = controllableCharacters[nextIndex];
            TryControl(player, next);
            ControlledCharacter = next;
            return next;
        }
    }

