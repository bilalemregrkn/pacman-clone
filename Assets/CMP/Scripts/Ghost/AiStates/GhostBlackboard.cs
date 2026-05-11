using System;
using App;
using UnityEngine;

namespace CMP.Scripts.AiStates
{
    public class GhostBlackboard
    {
        public GhostMovement Movement;
        public GridData GridData;
        public Transform PacmanTransform;
        public int GhostIndex;
        public GhostState CurrentState { get; internal set; }
        public GameSettings Settings;
        public Vector2Int SpawnPosition;
        public Action OnJoinedGame;
        public ISignalBus SignalBus;
        public IUpdateManager UpdateManager;
        public ISFXManager SFXManager;
        public ScoreManager ScoreManager;
    }
}
