using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    private NavMeshAgent navMeshAgent;


    private void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    protected void MoveTo(Vector3 position)
    {
        navMeshAgent.SetDestination(position);
    }
}
