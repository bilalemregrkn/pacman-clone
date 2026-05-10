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
        private float _joinTimer;
        private bool _joinedGame;
        private bool _stopped;
        private bool _frightened;
        private bool _chasing;

        public GhostStateType StateType { get; private set; } = GhostStateType.InHouse;

        public GhostStateMachine(GhostMovement movement, GridData gridData, Transform pacmanTransform, int index, Vector2Int spawnPosition, GhostDisplay display = null)
        {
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

            SignalBus.Instance.Subscribe<ChaseModeSignal>(OnChaseMode);
            SignalBus.Instance.Subscribe<ScatterModeSignal>(OnScatterMode);
            SignalBus.Instance.Subscribe<FrightenedModeSignal>(OnFrightenedMode);
            SignalBus.Instance.Subscribe<FrightenedModeEndedSignal>(OnFrightenedModeEnded);
        }

        public void Stop()
        {
            _stopped = true;
            SignalBus.Instance.Unsubscribe<ChaseModeSignal>(OnChaseMode);
            SignalBus.Instance.Unsubscribe<ScatterModeSignal>(OnScatterMode);
            SignalBus.Instance.Unsubscribe<FrightenedModeSignal>(OnFrightenedMode);
            SignalBus.Instance.Unsubscribe<FrightenedModeEndedSignal>(OnFrightenedModeEnded);
            ServiceLocator.Get<UpdateManager>().Unregister(this);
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
                SignalBus.Instance.Fire(new GameOverSignal());
        }

        private void SendToSpawn()
        {
            _blackboard.Movement.Teleport(_blackboard.SpawnPosition);
            _blackboard.Movement.MovementDurationOverride = -1f;
            _joinedGame = false;
            _joinTimer = 0f;
            _display?.ResetColor();
            TransitionTo(new InHouseState(_blackboard), GhostStateType.InHouse);
            ServiceLocator.Get<ScoreManager>().AddScore(_blackboard.Settings.GhostEatenScore);
            ServiceLocator.Get<SFXManager>()?.Play(SFXType.GHOST_EATEN);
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
