using UnityEngine;

namespace FSM
{
    public class IdleState : State
    {
        private float startTime;

        public IdleState(Blackboard blackboard)
        {
            this.blackboard = blackboard;
        }

        public override void Enter()
        {
            base.Enter();
            startTime = Time.time;
        }

        public bool IdleTimeReached()
        {
            return Time.time > startTime + blackboard.waitingTime;
        }
    }
}
