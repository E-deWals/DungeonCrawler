using UnityEngine;

namespace FSM
{
    public class Blackboard : MonoBehaviour
    {
        //holds information that is shared across all enemies
        [Tooltip("Target position for movement")]
        public Vector3 TargetPosition;

        [Tooltip("The transform of the FSM owner")]
        public Transform stateOwnerTransform;

        [Tooltip("Time between attacks")]
        public float attackInterval = 0.5f;

        [Tooltip("Distance tolerance for reaching a destination")]
        public float distanceThreshold = 0.2f;

        [Tooltip("time for enemy to wait before going back to patroling")]
        public float waitingTime = 5;

        [Tooltip("player for the enemy to chase")]
        public Transform player;

        [Tooltip("transform points for the enemy to patrol")]
        public Transform[] patrolPoints;

        #region "For boss Only"
        [SerializeField] private bool isBoss;
        //add boss information here
        #endregion
    }
}
