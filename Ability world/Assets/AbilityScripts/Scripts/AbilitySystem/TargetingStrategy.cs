using UnityEngine;
using System;

public abstract class TargetingStrategy : AbilityNodeBase 
{
    [Input(connectionType = ConnectionType.Override)] public bool enter;

    public abstract void StartTargeting(AbilityData abilityData, Action onFinish);
}