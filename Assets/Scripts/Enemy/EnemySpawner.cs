using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;


    private Collider collider;

    private void Awake()
    {
        collider = GetComponent<Collider>();
    }
    public void SpawnEnemy()
    {
        Vector3 randomPoint = RandomPointInCollider.GetRandomPoint(collider);
        Debug.Log(randomPoint);

        Instantiate(enemyPrefab, randomPoint, transform.rotation);
    }
}
