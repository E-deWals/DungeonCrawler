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
        enemyFSM.attackFSM.onStartMoving += PlayRunningAnimation;
        enemyFSM.attackFSM.onStartIdling += PlayFightIdleAnimation;
        enemyFSM.attackFSM.onStartAttacking += PlayFightAnimation;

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

    private void PlayRunningAnimation()
    {
        animator.Play("RunFWD");
    }

    private void PlayFightIdleAnimation()
    {
        animator.Play("IdleBattle");
    }

    private void PlayFightAnimation()
    {
        animator.Play("Attack02");
    }
}
