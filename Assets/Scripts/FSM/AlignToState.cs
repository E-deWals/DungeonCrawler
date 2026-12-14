using UnityEngine;

namespace FSM
{
    public class AlignToState : State
    {
        private Vector3 targetPosition;

        private Transform transform;

        private Vector3 direction;

        private bool aligningToMovingTarget;

        private float rotationsign;

        public AlignToState(Transform transform, Blackboard blackboard, bool aligningToMovingTarget = false)
        {
            this.transform = transform;
            this.blackboard = blackboard;
            this.aligningToMovingTarget = aligningToMovingTarget;
        }

        public override void Enter()
        {
            base.Enter();

            if (!aligningToMovingTarget)
            {
                SetTarget(blackboard.targetPosition);
            }
            else
            {
                SetTarget(blackboard.player.position);
            }

            Debug.Log("AlignStateReached");
        }


        public void SetTarget(Vector3 targetPosition)
        {
            this.targetPosition = targetPosition;

            direction = (this.targetPosition - transform.position).normalized;

            rotationsign = Mathf.Sign(Vector3.Dot(transform.right, direction));
        }

        public override void Step()
        {
            base.Step();

            if (aligningToMovingTarget)
            {
                SetTarget(blackboard.player.position);
            }

            transform.Rotate(transform.up, rotationsign * blackboard.rotationSpeed * Time.deltaTime);
        }

        public bool isAlignedWithTarget()
        {
            // Dot product close to 1 means the object is almost facing the target direction
            return Vector3.Dot(transform.forward, direction) >= 0.95f;
        }
    }
}

