using UnityEngine;
using UnityEngine.AI;

namespace FSM
{
    public class MoveToState : State
    {
        protected NavMeshAgent agent;
        private bool followMovingTarget;

        public MoveToState(NavMeshAgent navMeshAgent, Blackboard blackboard, bool followMovingTarget = false)
        {
            this.agent = navMeshAgent;
            this.blackboard = blackboard;
            this.followMovingTarget = followMovingTarget;
        }

        public override void Step()
        {
            if (!followMovingTarget)
            {
                //static position
                agent.SetDestination(blackboard.TargetPosition);
            }
            else
            {
                //moving position
                agent.SetDestination(blackboard.player.position);
            }
            
            base.Step();
        }

        public bool TargetReahed()
        {
            if (!followMovingTarget)
            {
                return Vector3.Distance(agent.transform.position, blackboard.TargetPosition) < blackboard.distanceThreshold;
            }
            else
            {
                return Vector3.Distance(agent.transform.position, blackboard.player.position) < blackboard.distanceThreshold;
            }
        }
    }
}
