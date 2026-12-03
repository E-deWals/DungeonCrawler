using UnityEngine;

public class PatrolingEnemy : Enemy
{

    [SerializeField] private GameObject[] patrolPoints;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MoveTo(patrolPoints[0].transform.position);
    }


}
