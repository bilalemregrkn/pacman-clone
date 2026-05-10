using UnityEngine;

namespace CMP.Scripts.AiStates
{
    public class InHouseState : GhostState
    {
        private Direction _bounceDirection = Direction.Up;

        public InHouseState(GhostBlackboard blackboard) : base(blackboard) { }

        public override void OnEnter() { }

        public override void Update()
        {
            if (!GhostBlackboard.Movement.ReachedCell) return;

            if (!GhostBlackboard.Movement.TryMove(_bounceDirection))
            {
                _bounceDirection = _bounceDirection.Reverse();
                GhostBlackboard.Movement.TryMove(_bounceDirection);
            }
        }
    }
}
