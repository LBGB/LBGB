using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XNode;
using System;

public class AbilityRootNode : AbilityNodeBase
{
    [Output(connectionType = ConnectionType.Override, typeConstraint = TypeConstraint.Strict)] public bool targeting;
    [Output(dynamicPortList = true, connectionType = ConnectionType.Override, typeConstraint = TypeConstraint.Strict)] public int filter;
    [Output(dynamicPortList = true, connectionType = ConnectionType.Override, typeConstraint = TypeConstraint.Strict)] public byte effect;

    private TargetingStrategy _targetingStrategy;

    public void UseAbility(AbilityController ac)
    {
        if(_targetingStrategy == null)
        {
            _targetingStrategy = GetPort("targeting").Connection.node as TargetingStrategy;
        }

        AbilityData abilityData = new AbilityData(ac);
        _targetingStrategy?.StartTargeting(abilityData, () =>
        {
            InitAbility(abilityData);
        });
    }

    private void InitAbility(AbilityData abilityData)
    {
        foreach (NodePort port in Outputs)
        {
            if(port.Connection == null || port.Connection.node == null || port.Connection.node is FilterStrategy == false)
            {
                continue;
            }

            abilityData.Targets = (port.Connection.node as FilterStrategy).Filter(abilityData.Targets);
        }

        foreach (NodePort port in Outputs)
        {
            if (port.Connection == null || port.Connection.node == null || port.Connection.node is EffectStrategy == false)
            {
                continue;
            }

            EffectStrategy curEffect = port.Connection.node as EffectStrategy;
            curEffect.StartEffect(abilityData, EffectFinished);
        }
    }

    private void EffectFinished()
    {
        
    }
}

public abstract class AbilityNodeBase : Node { }