using FSM;
using Health;
using UnityEngine;

public class EnemyAnimationController : MonoBehaviour
{
    private Animator animator;
    private EnemyController enemyController;
    private HealthContainer healthContainer;

    private void Start() // on start since the enemy controller would have a null reference otherwise
    {
        enemyController = GetComponentInParent<EnemyController>();
        animator = GetComponent<Animator>();
        healthContainer = GetComponent<HealthContainer>();

        enemyController.enemyFSM.patrolFSM.onStartMoving += PlayWalkingAnimation;
        enemyController.enemyFSM.patrolFSM.onStartIdling += PlayIdleAnimation;
        enemyController.enemyFSM.attackFSM.onStartMoving += PlayRunningAnimation;
        enemyController.enemyFSM.attackFSM.onStartIdling += PlayFightIdleAnimation;
        enemyController.enemyFSM.attackFSM.onStartAttacking += PlayFightAnimation;
        healthContainer.OnDeath += PlayDeathAnimation;
        healthContainer.OnHealthChanged += PlayHurtAnimation;
    }

    private void OnDisable()
    {
        enemyController.enemyFSM.patrolFSM.onStartMoving -= PlayWalkingAnimation;
        enemyController.enemyFSM.patrolFSM.onStartIdling -= PlayIdleAnimation;
        enemyController.enemyFSM.attackFSM.onStartMoving -= PlayRunningAnimation;
        enemyController.enemyFSM.attackFSM.onStartIdling -= PlayFightIdleAnimation;
        enemyController.enemyFSM.attackFSM.onStartAttacking -= PlayFightAnimation;
        healthContainer.OnDeath -= PlayDeathAnimation;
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

    private void PlayDeathAnimation()
    {
        animator.SetBool("isRunning", false);
        animator.SetBool("isDying", true);
    }

    private void PlayHurtAnimation(float currentHealth, float maxHealth)
    {
        animator.Play("GetHit");
    }
}
