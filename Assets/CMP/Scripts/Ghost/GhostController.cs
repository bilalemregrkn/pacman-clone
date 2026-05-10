using App;
using CMP.Scripts.AiStates;
using UnityEngine;

namespace CMP.Scripts
{
    public class GhostController : IUpdatable
    {
        private readonly GhostBlackboard _blackboard;
        private float _joinTimer;
        private bool _joinedGame;
        private bool _stopped;

        public GhostController(GhostMovement movement, GridData gridData, Transform pacmanTransform, int index)
        {
            _blackboard = new GhostBlackboard
            {
                Movement = movement,
                GridData = gridData,
                PacmanTransform = pacmanTransform,
                GhostIndex = index,
            };
            _blackboard.CurrentState = new InHouseState(_blackboard);
            _blackboard.CurrentState.OnEnter();

            SignalBus.Instance.Subscribe<ChaseModeSignal>(OnChaseMode);
            SignalBus.Instance.Subscribe<ScatterModeSignal>(OnScatterMode);
        }

        public void Stop()
        {
            _stopped = true;
            SignalBus.Instance.Unsubscribe<ChaseModeSignal>(OnChaseMode);
            SignalBus.Instance.Unsubscribe<ScatterModeSignal>(OnScatterMode);
            ServiceLocator.Get<UpdateManager>().Unregister(this);
        }

        public void Tick()
        {
            if (_stopped) return;

            if (!_joinedGame)
            {
                _joinTimer += Time.deltaTime;
                if (_joinTimer >= GameSettings.AiJoinDelays[_blackboard.GhostIndex])
                {
                    _joinedGame = true;
                    TransitionTo(new JoiningGameState(_blackboard));
                }
            }

            _blackboard.Movement.Tick();
            _blackboard.CurrentState.Update();

            CheckCatchDistance();
        }

        private void CheckCatchDistance()
        {
            if (_blackboard.CurrentState is InHouseState || _blackboard.CurrentState is JoiningGameState)
                return;

            var ghostPos = _blackboard.Movement.WorldPosition;
            var pacmanPos = _blackboard.PacmanTransform.position;
            var dist = Vector3.Distance(ghostPos, pacmanPos);

            if (dist <= GameSettings.CatchDistance)
                SignalBus.Instance.Fire(new GameOverSignal());
        }

        private void OnChaseMode(ChaseModeSignal _)
        {
            if (_blackboard.CurrentState is ScatterState)
                TransitionTo(new ChaseState(_blackboard));
        }

        private void OnScatterMode(ScatterModeSignal _)
        {
            if (_blackboard.CurrentState is ChaseState)
                TransitionTo(new ScatterState(_blackboard));
        }

        private void TransitionTo(GhostState next)
        {
            _blackboard.CurrentState = next;
            next.OnEnter();
        }
    }
}
