using System;
using System.Collections.Generic;
using UnityEngine;

public class TargetSelf : TargetingStrategy
{
    public override void StartTargeting(AbilityData abilityData, Action onFinish)
    {
        abilityData.Targets = ReturnUser(abilityData);
        onFinish();
    }

    private IEnumerable<GameObject> ReturnUser(AbilityData abilityData)
    {
        yield return abilityData.GetUser.gameObject;
    }
}