using System;
using UnityEngine;



namespace FSM {
    [Serializable]
    public class Transition
    {
        public Func<bool> condition;
        public State nextState;

        public Transition(Func<bool> Condition, State NextState)
        {
            this.condition = Condition;
            this.nextState = NextState;
        }
    }
}
