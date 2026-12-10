using UnityEngine;

namespace FSM {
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
                SetTarget(blackboard.TargetPosition);
            }
            else
            {
                SetTarget(blackboard.player.position);
            }
        }


        public void SetTarget(Vector3 targetPosition)
        {
            this.targetPosition = targetPosition;

            direction = (this.targetPosition - transform.position).normalized;

            rotationsign = Mathf.Sign(Vector3.Dot(transform.right, direction));
        }
    }
}
