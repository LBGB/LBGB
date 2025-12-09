using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AbilityData
{
    private AbilityController _user;
    private Vector3 _targetPosition;
    private IEnumerable<GameObject> _targets;

    public AbilityController GetUser { get { return _user; } }
    public Vector3 TargetPosition { get { return _targetPosition; } set { _targetPosition = value; } }
    public IEnumerable<GameObject> Targets { get { return _targets; } set { _targets = value; } }

    public AbilityData(AbilityController user)
    {
        _user = user;
    }

    public void StartCoroutine(IEnumerator coroutine)
    {
        _user?.StartCoroutine(coroutine);
    }
}
