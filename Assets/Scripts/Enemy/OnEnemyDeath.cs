using FSM;
using Health;
using UnityEngine;
using UnityEngine.AI;
using XP;

public class OnEnemyDeath : MonoBehaviour
{
    private HealthContainer healthContainer;
    private XpPublisher xpPublisher;
    private Blackboard blackboard;
    private EnemyController enemyController;
    private NavMeshAgent navMeshAgent;

    private void OnEnable()
    {
        enemyController = GetComponent<EnemyController>();
        healthContainer = GetComponent<HealthContainer>();
        xpPublisher = GetComponent<XpPublisher>();
        blackboard = GetComponent<Blackboard>();
        navMeshAgent = GetComponent<NavMeshAgent>();

        healthContainer.OnDeath += OnDeath;
    }

    private void OnDisable()
    {
        healthContainer.OnDeath -= OnDeath;
    }


    public void OnDeath()
    {
        navMeshAgent.enabled = false;
        xpPublisher.OnXPPickedUp(blackboard.xpOnDeath);
        Destroy(gameObject, blackboard.deathTime);
        enemyController.enabled = false;
    }


}
