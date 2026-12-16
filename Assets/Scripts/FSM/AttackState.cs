using Health;
using System;
using Unity.VisualScripting;
using UnityEngine;

namespace FSM
{
    public class AttackState : State
    {
        private Transform transform;
        private Transform target;
        public static Action onAttack;
        private float attackStartTime;

        public AttackState(Transform transform, Transform target, Blackboard blackBoard)
        {
            this.transform = transform;
            this.target = target;
            blackboard = blackBoard;
        }

        public override void Enter()
        {
            base.Enter();
            attackStartTime = Time.time;
            onAttack?.Invoke();
            //add attacking mechanics here?
            Physics.OverlapSphere(transform.position, blackboard.attackRange);
            foreach (Collider collider in Physics.OverlapSphere(transform.position, blackboard.attackRange, blackboard.PlayerLayer))
            {
                if (collider.gameObject.TryGetComponent(out HealthContainer healthContainer))
                {
                    Debug.Log(collider.gameObject.name);
                    healthContainer.CurrentHealth = healthContainer.CurrentHealth -= blackboard.attackDamage;
                } 
            }
            Debug.Log("is Attacking");
        }

        public bool FinishedAttacking()
        {
            return Time.time > attackStartTime + blackboard.attackInterval;
        }
    }
}
