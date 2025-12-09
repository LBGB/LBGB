using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class question : ScriptableObject
{
    public abstract bool AskQuestion(Agent agent);
}
