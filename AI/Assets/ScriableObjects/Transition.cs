using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Transition : ScriptableObject
{
    public state truestate;
    public state falsestae;
    public question questionToAsk;

    public state CheckforTransition(Agent agent)
    {
        return questionToAsk.AskQuestion(agent) == true ? truestate : falsestae; 
    }
}
