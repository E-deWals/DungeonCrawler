using UnityEngine;
using UnityEngine.AI;

namespace FSM
{
    public class EnemyFSM : FSM
    {
        public PatrolFSM patrolFSM;
        public AttackFSM attackFSM;

        public EnemyFSM(NavMeshAgent navmeshAgent, Blackboard blackboard)
        {
            patrolFSM = new PatrolFSM(navmeshAgent, blackboard);
            attackFSM = new AttackFSM(navmeshAgent, ref blackboard);

            // Transition from patrol to seek-and-attack when the dog enters ALERT mode
            patrolFSM.transitions.Add(new Transition(() => EnemyModeController.EnemyMode == EnemyMode.ALERT, attackFSM));

            // Transition from seek-and-attack to patrol when the dog returns to NORMAL mode
            attackFSM.transitions.Add(new Transition(() => EnemyModeController.EnemyMode == EnemyMode.NORMAL, patrolFSM));

            currentState = patrolFSM;
        }

        public override void Enter()
        {
            base.Enter();
            currentState.Enter();
        }
    }
}
