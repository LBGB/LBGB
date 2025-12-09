using System;
using System.Collections.Generic;
using UnityEngine;

public class TargetsInRadius : TargetingStrategy
{
    public float radius;
    public LayerMask layerMask;

    public override void StartTargeting(AbilityData abilityData, Action onFinish)
    {
        abilityData.Targets = FindTargetsInRadius(abilityData);
        onFinish();
    }

    private IEnumerable<GameObject> FindTargetsInRadius(AbilityData abilityData)
    {
        Collider[] foundObjects = Physics.OverlapSphere(abilityData.GetUser.transform.position, radius, layerMask);

        foreach (Collider collider in foundObjects)
        {
            yield return collider.gameObject;
        }
    }
}