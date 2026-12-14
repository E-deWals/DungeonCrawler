using UnityEngine;
using UnityEngine.AI;

namespace FSM
{
    public class EnemyFSM : FSM
    {
        public PatrolFSM patrolFSM;

        public EnemyFSM(NavMeshAgent navmeshAgent, Blackboard blackboard)
        {
            patrolFSM = new PatrolFSM(navmeshAgent, blackboard);
        }

        public override void Enter()
        {
            base.Enter();
            currentState = patrolFSM;
            currentState.Enter();
        }
    }
}
