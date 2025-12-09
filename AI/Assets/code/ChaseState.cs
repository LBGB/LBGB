using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BetterFSM
public class ChaseState : StateBase
{
    public float stopChasingRange = 12f;
    public float chaseSpeed = 25f;

    public override StateType GetStateType { get { return StateType.Chase; } }

    public override StateType OnStartUpdate()
    {
        if (_myAgent == null)
        {
            return GetStateType;
        }

        if (Vector3.Distance(_myAgent.transform.position, _myAgent.transform.position) <= startChaseRange)
        {
            return StateType.Idle;
        }
        Vector3 direction = _myAgent.transform.position - _myAgent.transform.position;
        direction.Normalize();

        _myAgent.transform.position += direction * chaseSpeed * Time.deltaTime;
        return GetStateType;


    }
}