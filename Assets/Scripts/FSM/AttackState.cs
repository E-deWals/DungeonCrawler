using System;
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
            this.blackboard = blackBoard;
        }

        public override void Enter()
        {
            base.Enter();
            attackStartTime = Time.time;
            onAttack?.Invoke();
            //add attacking mechanics here?
            Debug.Log(transform.gameObject.name + " is attacking " + target.gameObject.name);
        }

        public bool FinishedAttacking()
        {
            Debug.Log("attack finished");
            return Time.time > attackStartTime + blackboard.attackInterval;
        }
    }
}
