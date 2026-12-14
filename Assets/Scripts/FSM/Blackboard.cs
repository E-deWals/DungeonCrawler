using UnityEngine;

namespace FSM
{
    public class Blackboard : MonoBehaviour
    {
        //shared data container (enemies hold different data but same container)
        [Tooltip("player for the enemy to chase")]
        public Transform player;

        [Tooltip("The transform of the FSM owner (get's added by code don't touch)")]
        public Transform stateOwnerTransform;

        [Tooltip("Time between attacks")]
        public float attackInterval = 0.5f;

        [Header("Movement")]
        [Tooltip("Target position for movement")]
        public Vector3 targetPosition;

        [Tooltip("Distance tolerance for reaching a destination")]
        public float distanceThreshold = 0.2f;

        [Tooltip("speed of the enemy when it rotates")]
        public float rotationSpeed = 5;

        [Tooltip("Movement speed so code can change it based on the state")]
        public float movementSpeed = 1;

        [Header("Patroling")]
        [Tooltip("transform points for the enemy to patrol")]
        public Transform[] patrolPoints;

        [Tooltip("current index of the patrol points")]
        public int patrolPointIndex;

        [Tooltip("times for enemy to wait before going back to patroling")]
        public float[] waitingTimes;

        [Tooltip("Current time at a patrol point")]
        public float waitingTime;

        //#region "For boss Only"
        //[SerializeField] private bool isBoss;
        ////add boss information here
        //#endregion
    }
}
