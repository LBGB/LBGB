using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Al"
public class TargetInRanage : question
{
    public float ranage = 2f;

    public override bool AskQuestion(Agent agent)
    {
        return Vector3.Distance(agent.transform.position, agent.target.position) <= ranage;
    }
}
