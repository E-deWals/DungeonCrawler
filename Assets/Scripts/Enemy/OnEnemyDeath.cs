using Health;
using UnityEngine;

public class OnEnemyDeath : MonoBehaviour
{
    private HealthContainer healthContainer;

    private void OnEnable()
    {
        healthContainer = GetComponent<HealthContainer>();
        healthContainer.OnDeath += OnDeath;
    }

    private void OnDisable()
    {
        healthContainer.OnDeath -= OnDeath;
    }


    public void OnDeath()
    {
        Destroy(this.gameObject, 1);
    }


}
