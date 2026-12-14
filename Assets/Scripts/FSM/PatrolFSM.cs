using System;
using UnityEngine;
using UnityEngine.AI;

namespace FSM
{
    public class PatrolFSM : FSM
    {
       //FSM states
       private MoveToState moveToState;
       private AlignToState alignToState;
       private IdleState idleState;


        public event Action onStartMoving;
        public event Action onStartIdling;


        public PatrolFSM(NavMeshAgent navMeshAgent, Blackboard blackboard)
        {
            this.blackboard = blackboard;

            moveToState = new MoveToState(navMeshAgent, blackboard);
            alignToState = new AlignToState(blackboard.stateOwnerTransform, blackboard);
            idleState = new IdleState(blackboard);

            idleState.transitions.Add(new Transition(idleState.IdleTimeReached, alignToState));
            alignToState.transitions.Add(new Transition(alignToState.IsAlignedWithTarget, moveToState));
            moveToState.transitions.Add(new Transition(moveToState.TargetReached, idleState));

            blackboard.targetPosition = blackboard.patrolPoints[0].position;
            blackboard.waitingTime = blackboard.waitingTimes[0];

            moveToState.onEnter += StartMoving;
            idleState.onEnter += StartIdling;

            moveToState.onExit += StopMoving;
        }

        public override void Enter()
        {
            base.Enter();
            currentState = moveToState;
            currentState.Enter();
        }

        public override void Exit()
        {
            base.Exit();
        }

        private void StartIdling()
        {
            onStartIdling?.Invoke();
        }

        private void StartMoving()
        {
            onStartMoving?.Invoke();
        }

        public void StopMoving()
        {
            Debug.Log("stopping moving");
            // Loop through the waypoint array
            if (blackboard.patrolPointIndex < blackboard.patrolPoints.Length - 1)
            {
                blackboard.patrolPointIndex++;
            }
            else
            {
                blackboard.patrolPointIndex = 0;
            }

            // Update blackboard with new target and wait time
            blackboard.targetPosition = blackboard.patrolPoints[blackboard.patrolPointIndex].position;
            blackboard.waitingTime = blackboard.waitingTimes[blackboard.patrolPointIndex];
        }
    }
}
