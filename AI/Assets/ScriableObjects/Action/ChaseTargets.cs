using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChaseTargets : StateAction
{
   
public override void DoAction(Agent agent)
    {
        Vector3 direction = agent.transform.position - agent.transform.position;
        direction.Normalize();
    }
}
