using System;
using UnityEngine;

public abstract class EffectStrategy : AbilityNodeBase
{
    [Input(connectionType = ConnectionType.Override, typeConstraint = TypeConstraint.Strict)] public byte enter;
    public abstract void StartEffect(AbilityData abilityData, Action onFinshed);
}