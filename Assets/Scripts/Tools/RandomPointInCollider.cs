using UnityEngine;

public class RandomPointInCollider
{
    public static Vector3 GetRandomPoint(Collider collider)
    {
        float x = Random.Range(collider.bounds.min.x, collider.bounds.max.x);
        float z = Random.Range(collider.bounds.min.z, collider.bounds.max.z);

        return new Vector3(x,0,z);
    }
}
