using UnityEngine;

public class PatrolingEnemy : Enemy
{

    [SerializeField] protected GameObject[] patrolPoints;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MoveTo(patrolPoints[1].transform.position);
    }


}
