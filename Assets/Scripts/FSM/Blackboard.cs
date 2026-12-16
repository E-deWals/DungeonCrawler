using System.Runtime.CompilerServices;
using UnityEngine;

namespace FSM
{
    public class Blackboard : MonoBehaviour
    {
        //shared data container (enemies hold different data but same container)
        [Tooltip("player for the enemy to chase")]
        public Transform player;

        [Tooltip("Player layer for attacking")]
        public LayerMask PlayerLayer;

        [Tooltip("The transform of the FSM owner (get's added by code don't touch)")]
        public Transform stateOwnerTransform;

        [Tooltip("Xp the player gains upon enemy death")]
        public int xpOnDeath;

        [Tooltip("time before gameobject destroys after death")]
        public float deathTime;

        [Header("Attacking")]
        [Tooltip("Damage the enemy does per attack")]
        public float attackDamage;

        [Tooltip("Time between attacks")]
        public float attackInterval = 0.5f;

        [Tooltip("Distance in wich the enemy can attack (higher for ranged characters)")]
        public float attackRange = 1f;

        [Tooltip("Distance within which the dog will start chasing the target")]
        public float chaseRange = 2.5f;

        [Tooltip("Wait time at a waypoint when in alert mode")]
        public float alertModeWaitingTime = 1f;

        [Header("Movement")]
        [Tooltip("Target position for movement")]
        public Vector3 targetPosition;

        [Tooltip("Distance tolerance for reaching a destination")]
        public float distanceThreshold = 0.2f;

        [Tooltip("speed of the enemy when it rotates")]
        public float rotationSpeed = 5;

        [Tooltip("Movement speed so code can change it based on the state")]
        public float movementSpeed = 1;

        [Tooltip("Movement speed when enemy is attacking")]
        [SerializeField] private float attackMovementSpeed;

        // Movement speed when in normal patrol mode
        [SerializeField]
        private float normalMovementSpeed = 1f;

        [Header("Patroling")]
        [Tooltip("transform points for the enemy to patrol")]
        public Transform[] patrolPoints;

        [Tooltip("current index of the patrol points")]
        public int patrolPointIndex;

        [Tooltip("times for enemy to wait before going back to patroling")]
        public float[] waitingTimes;

        [Tooltip("Current time at a patrol point")]
        public float waitingTime;


        private void OnModeChanged(EnemyMode enemyMode)
        {
            // If the Enemy becomes alert, increase speed and set shorter wait time
            if (enemyMode == EnemyMode.ALERT)
            {
                movementSpeed = attackMovementSpeed;
                waitingTime = alertModeWaitingTime;
            }
            // If the Enemy returns to normal, use default speed and point-specific wait time
            else
            {
                movementSpeed = normalMovementSpeed;
                waitingTime = waitingTimes[patrolPointIndex];
            }
        }
        

        public Vector3 GetRandomPointAroundCurrentWaypoint()
        {
            // Generate a random offset in a 2D circle and scale it
            Vector2 randomOffset = UnityEngine.Random.insideUnitCircle.normalized * 2f;

            // Apply the offset to the current waypoint (on the XZ plane)
            return patrolPoints[patrolPointIndex].position + new Vector3(randomOffset.x, 0f, randomOffset.y);
        }
    }
}
