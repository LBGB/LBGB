using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AbilityController : MonoBehaviour
{
    [SerializeField] private AbilityDefinition _loadedAbility;

    // Start is called before the first frame update
    void Start()
    {
        UseAbility();
    }

    private void UseAbility()
    {
        _loadedAbility?.UseAbility(this);
    }
}
