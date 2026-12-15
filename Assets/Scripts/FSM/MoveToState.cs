using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Assertions.Must;

namespace FSM
{
    public class MoveToState : State
    {
        protected NavMeshAgent navMeshAgent;
        private bool followMovingTarget;

        public MoveToState(NavMeshAgent navMeshAgent, Blackboard blackboard, bool followMovingTarget = false)
        {
            this.navMeshAgent = navMeshAgent;
            this.blackboard = blackboard;
            this.followMovingTarget = followMovingTarget;
        }

        public override void Enter()
        {
            base.Enter();
            navMeshAgent.speed = blackboard.movementSpeed;
            Debug.Log("move to state reached");
        }

        public override void Exit()
        {
            base.Exit();
            navMeshAgent.ResetPath();
            navMeshAgent.velocity = Vector3.zero;
        }

        public override void Step()
        {
            if (!followMovingTarget)
            {
                //static position
                navMeshAgent.SetDestination(blackboard.targetPosition);
            }
            else
            {
                //moving position
                navMeshAgent.SetDestination(blackboard.player.position);
            }
            
            base.Step();
        }

        public bool TargetReached()
        {
            if (!followMovingTarget)
            {
                return Vector3.Distance(navMeshAgent.transform.position, blackboard.targetPosition) < blackboard.distanceThreshold;
            }
            else
            {
                return Vector3.Distance(navMeshAgent.transform.position, blackboard.player.position) < blackboard.distanceThreshold;
            }
        }
    }
}
