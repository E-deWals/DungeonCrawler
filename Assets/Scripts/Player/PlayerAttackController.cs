using Health;
using UnityEngine;
using System;

public class PlayerAttackController : MonoBehaviour
{
    [SerializeField] private InputHandler inputHandler;
    //[SerializeField] private GameObject projectile;
    [SerializeField] private float meleeRange;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float attackDamage;

    private void OnEnable()
    {
        inputHandler.onAttack += OnAttack;
    }

    private void OnDisable()
    {
        inputHandler.onAttack -= OnAttack;
    }

    private void OnAttack()
    {
        Debug.Log("Player attacks");
        foreach (Collider collider in Physics.OverlapSphere(transform.position, meleeRange, enemyLayer))
        {
            if (collider.gameObject.TryGetComponent(out HealthContainer healthContainer))
            {
                Debug.Log(collider.gameObject.name);
                healthContainer.CurrentHealth = healthContainer.CurrentHealth -= attackDamage;
            }
        }
    }

}
