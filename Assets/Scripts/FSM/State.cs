using System;
using System.Collections.Generic;
using UnityEngine;

namespace FSM
{
    public abstract class State : MonoBehaviour
    {
        public event Action onEnter;
        public event Action onExit;

        [SerializeReference]
        public List<Transition> transitions = new List<Transition>();
        protected Blackboard blackboard;

        public virtual void Enter()
        {
            onEnter?.Invoke();
        }

        //goes through the conditions and checks if they are met. If they are returns the state
        public State NextState()
        {
            for (int i = 0; i < transitions.Count; i++)
            {
                if (transitions[i].condition())
                {
                    return transitions[i].nextState;
                }
            }
            return null;
        }

        public virtual void Exit()
        {
            onExit?.Invoke();
        }

        public virtual void Step() //called every frame (so reference it in update)
        {

        }
    }
}
