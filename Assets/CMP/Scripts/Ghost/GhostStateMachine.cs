using App;
using CMP.Scripts.AiStates;
using UnityEngine;

namespace CMP.Scripts
{
    public enum GhostStateType
    {
        InHouse,
        JoiningGame,
        Scatter,
        Chase,
        Frightened,
    }

    public class GhostStateMachine : IUpdatable
    {
        private readonly GhostBlackboard _blackboard;
        private readonly GhostDisplay _display;
        private readonly ISignalBus _signalBus;
        private readonly IUpdateManager _updateManager;
        private readonly ISFXManager _sfxManager;
        private readonly ScoreManager _scoreManager;

        private float _joinTimer;
        private bool _joinedGame;
        private bool _stopped;
        private bool _frightened;
        private bool _chasing;

        public GhostStateType StateType { get; private set; } = GhostStateType.InHouse;

        public GhostStateMachine(
            GhostMovement movement,
            GridData gridData,
            Transform pacmanTransform,
            int index,
            Vector2Int spawnPosition,
            ISignalBus signalBus,
            IUpdateManager updateManager,
            ISFXManager sfxManager,
            ScoreManager scoreManager,
            GhostDisplay display = null)
        {
            _signalBus = signalBus;
            _updateManager = updateManager;
            _sfxManager = sfxManager;
            _scoreManager = scoreManager;
            _display = display;

            _blackboard = new GhostBlackboard
            {
                Movement = movement,
                GridData = gridData,
                PacmanTransform = pacmanTransform,
                GhostIndex = index,
                Settings = AssetDatabase.Instance.GameSettings,
                SpawnPosition = spawnPosition,
                OnJoinedGame = OnJoinedGame,
            };
            TransitionTo(new InHouseState(_blackboard), GhostStateType.InHouse);

            _signalBus.Subscribe<ChaseModeSignal>(OnChaseMode);
            _signalBus.Subscribe<ScatterModeSignal>(OnScatterMode);
            _signalBus.Subscribe<FrightenedModeSignal>(OnFrightenedMode);
            _signalBus.Subscribe<FrightenedModeEndedSignal>(OnFrightenedModeEnded);
        }

        public void Stop()
        {
            _stopped = true;
            _signalBus.Unsubscribe<ChaseModeSignal>(OnChaseMode);
            _signalBus.Unsubscribe<ScatterModeSignal>(OnScatterMode);
            _signalBus.Unsubscribe<FrightenedModeSignal>(OnFrightenedMode);
            _signalBus.Unsubscribe<FrightenedModeEndedSignal>(OnFrightenedModeEnded);
            _updateManager.Unregister(this);
        }

        public void Tick()
        {
            if (_stopped) return;

            if (!_joinedGame)
            {
                _joinTimer += Time.deltaTime;
                if (_joinTimer >= _blackboard.Settings.AiJoinDelays[_blackboard.GhostIndex])
                {
                    _joinedGame = true;
                    TransitionTo(new JoiningGameState(_blackboard), GhostStateType.JoiningGame);
                }
            }

            _blackboard.Movement.Tick();
            _blackboard.CurrentState.Update();
            _display?.UpdateDisplay(_blackboard.Movement.CurrentDirection);

            CheckCatchDistance();
        }

        private void CheckCatchDistance()
        {
            if (StateType is GhostStateType.InHouse or GhostStateType.JoiningGame)
                return;

            var ghostPos = _blackboard.Movement.WorldPosition;
            var pacmanPos = _blackboard.PacmanTransform.position;
            var dist = Vector3.Distance(ghostPos, pacmanPos);

            if (dist > _blackboard.Settings.CatchDistance) return;

            if (_frightened)
                SendToSpawn();
            else
                _signalBus.Fire(new GameOverSignal());
        }

        private void SendToSpawn()
        {
            _blackboard.Movement.Teleport(_blackboard.SpawnPosition);
            _blackboard.Movement.MovementDurationOverride = -1f;
            _joinedGame = false;
            _joinTimer = 0f;
            _display?.ResetColor();
            TransitionTo(new InHouseState(_blackboard), GhostStateType.InHouse);
            _scoreManager.AddScore(_blackboard.Settings.GhostEatenScore);
            _sfxManager.Play(SFXType.GHOST_EATEN);
        }

        private void OnJoinedGame()
        {
            if (_chasing)
                TransitionTo(new ChaseState(_blackboard), GhostStateType.Chase);
            else
                TransitionTo(new ScatterState(_blackboard), GhostStateType.Scatter);
        }

        private void OnChaseMode(ChaseModeSignal _)
        {
            _chasing = true;
            if (StateType == GhostStateType.Scatter)
                TransitionTo(new ChaseState(_blackboard), GhostStateType.Chase);
        }

        private void OnScatterMode(ScatterModeSignal _)
        {
            _chasing = false;
            if (StateType == GhostStateType.Chase)
                TransitionTo(new ScatterState(_blackboard), GhostStateType.Scatter);
        }

        private void OnFrightenedMode(FrightenedModeSignal _)
        {
            _frightened = true;
            if (StateType is GhostStateType.Chase or GhostStateType.Scatter)
                TransitionTo(new FrightenedState(_blackboard), GhostStateType.Frightened);
        }

        private void OnFrightenedModeEnded(FrightenedModeEndedSignal _)
        {
            _frightened = false;
            if (StateType == GhostStateType.Frightened)
            {
                _blackboard.Movement.MovementDurationOverride = -1f;
                if (_chasing)
                    TransitionTo(new ChaseState(_blackboard), GhostStateType.Chase);
                else
                    TransitionTo(new ScatterState(_blackboard), GhostStateType.Scatter);
            }
        }

        private void TransitionTo(GhostState next, GhostStateType type)
        {
            StateType = type;
            _blackboard.CurrentState = next;
            next.OnEnter();
        }
    }
}
