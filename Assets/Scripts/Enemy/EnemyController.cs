using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using FSM;
using UnityEngine.InputSystem.iOS;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private NavMeshAgent navMeshAgent;
    [SerializeField] private Animator animator;
    [SerializeField] private Blackboard blackBoard;

    [Header("Movement speed")]
    [SerializeField] private float patrolMoveSpeed;
    [SerializeField] private float attackMoveSpeed;

    private EnemyFSM enemyFSM;

    private void OnEnable()
    {
        if (navMeshAgent == null) 
        {
            navMeshAgent = GetComponent<NavMeshAgent>();
        }
        if (enemyFSM  == null)
        {
            enemyFSM = new EnemyFSM(navMeshAgent, blackBoard);
        }

        enemyFSM.patrolFSM.onStartMoving += PlayWalkingAnimation;
        enemyFSM.patrolFSM.onStartIdling += PlayIdleAnimation;
        enemyFSM.attackFSM.onStartMoving += playRunningAnimation;
        enemyFSM.attackFSM.onStartIdling += playFightIdleAnimation;

        enemyFSM.Enter();
    }

    private void OnDisable()
    {
        enemyFSM.patrolFSM.onStartMoving -= PlayWalkingAnimation;
        enemyFSM.patrolFSM.onStartIdling -= PlayIdleAnimation;
    }

    void Update()
    {
        enemyFSM.Step();
        //Debug.Log(blackBoard.patrolPointIndex = 0);
    }
    private void PlayWalkingAnimation()
    {
        animator.Play("WalkFWD");
    }

    private void PlayIdleAnimation()
    {
        animator.Play("IdleNormal");
    }

    private void playRunningAnimation()
    {
        animator.Play("RunFWD");
    }

    private void playFightIdleAnimation()
    {
        animator.Play("IdleBattle");
    }
}
