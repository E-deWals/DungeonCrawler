using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using FSM;
using UnityEngine.InputSystem.iOS;
using System;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private NavMeshAgent navMeshAgent;
    //[SerializeField] private Animator animator;
    [SerializeField] private Blackboard blackBoard;

    [Header("Movement speed")]
    [SerializeField] private float patrolMoveSpeed;
    [SerializeField] private float attackMoveSpeed;

    [NonSerialized] public EnemyFSM enemyFSM;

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
        enemyFSM.Enter();
    }

    void Update()
    {
        enemyFSM.Step();
    }
}
