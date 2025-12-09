using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BetterFSM
{
    public class idleState : StateBase
    {
        public override StateType GetStateType { get { return StateType.Idle; } }

        public override StateType OnStartUpdate()
        {
            if(_myAgent == null)
            {
                return GetStateType;
            }

            if(Vector3.Distance(_myAgent.transform.position, _myAgent.transform.position) <= startChaseRange)
            {
                return StateType.Chase;
            }
            return GetStateType;
            
        }

       

    }
}