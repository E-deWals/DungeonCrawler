using System;
using UnityEngine;
using UnityEngine.AI;

namespace FSM
{
    public class AttackFSM : FSM
    {

        private MoveToState chaseState;
        private AlignToState alignToTargetState;
        private AttackState attackState;
        private MoveToState seekState;
        private IdleState seekIdleState;
        private AlignToState alignToNextSeekPositionState;

        public event Action onStartMoving;
        public event Action onStartIdling;
        public event Action onStartAttacking;

        private Transform enemyTransform;
        private Transform player;

        public AttackFSM(NavMeshAgent navMeshAgent, ref Blackboard pBlackboard)
        {
            enemyTransform = pBlackboard.stateOwnerTransform;
            player = pBlackboard.player;
            blackboard = pBlackboard;

            //create the FSM states
            chaseState = new MoveToState(navMeshAgent, blackboard, true);
            alignToTargetState = new AlignToState(enemyTransform, blackboard, true);
            attackState = new AttackState(enemyTransform, player, blackboard);
            seekState = new MoveToState(navMeshAgent, blackboard);
            seekIdleState = new IdleState(blackboard);
            alignToNextSeekPositionState = new AlignToState(enemyTransform, blackboard);


            alignToTargetState.transitions.Add(new Transition(() =>
            {
                return IsAttakTargetFound() && alignToTargetState.IsAlignedWithTarget(); 
            }, attackState));
            alignToTargetState.transitions.Add(new Transition(IsAttackTargetLost, chaseState)); 
            attackState.transitions.Add(new Transition(attackState.FinishedAttacking, alignToTargetState));

            alignToTargetState.transitions.Add(new Transition(IsChaseTargetLost, chaseState)); 
            alignToTargetState.transitions.Add(new Transition(alignToTargetState.IsAlignedWithTarget, attackState)); 

            chaseState.transitions.Add(new Transition(IsAttakTargetFound, alignToTargetState));
            chaseState.transitions.Add(new Transition(IsChaseTargetLost, seekIdleState));

            seekIdleState.transitions.Add(new Transition(ChaseTargetFound, chaseState));
            seekIdleState.transitions.Add(new Transition(seekIdleState.IdleTimeReached, alignToNextSeekPositionState));

            alignToNextSeekPositionState.transitions.Add(new Transition(ChaseTargetFound, chaseState));
            alignToNextSeekPositionState.transitions.Add(new Transition(alignToNextSeekPositionState.IsAlignedWithTarget, seekState));

            seekState.transitions.Add(new Transition(seekState.TargetReached, seekIdleState));
            seekState.transitions.Add(new Transition(ChaseTargetFound, chaseState));

            // Set random position around waypoint when entering seek alignment state
            alignToNextSeekPositionState.onEnter += SetNextSeekPosition;

            // Animation/VFX event hooks
            alignToNextSeekPositionState.onEnter += () => { onStartIdling?.Invoke(); };
            seekState.onEnter += () => { onStartMoving?.Invoke(); };
            alignToTargetState.onEnter += () => { onStartIdling?.Invoke(); };
            chaseState.onEnter += () => { onStartMoving?.Invoke(); };
            seekIdleState.onEnter += () => { onStartIdling?.Invoke(); };
            alignToTargetState.onEnter += () => { onStartAttacking?.Invoke(); };
            alignToNextSeekPositionState.onEnter += () => { onStartIdling?.Invoke(); };
        }

        public override void Enter()
        {
            base.Enter();
            currentState = chaseState;
            currentState.Enter();
        }

        private void SetNextSeekPosition()
        {
            blackboard.targetPosition = blackboard.GetRandomPointAroundCurrentWaypoint();
        }

        private bool IsAttakTargetFound()
        {
            return Vector3.Distance(enemyTransform.position, player.position) <= blackboard.attackRange;
        }
        private bool IsAttackTargetLost()
        {
            return Vector3.Distance(enemyTransform.position, player.position) > blackboard.attackRange;
        }

        private bool ChaseTargetFound()
        {
            return Vector3.Distance(enemyTransform.position, player.position) <= blackboard.chaseRange;
        }

        private bool IsChaseTargetLost()
        {
            return Vector3.Distance(enemyTransform.position, player.position) > blackboard.chaseRange;
        }
        
    }
}
