using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "AI/State")]
public class state : ScriptableObject
{
    public StateAction[] actions;
    public Transition[] transitions;

    public void DoAction(Agent agent)
    {
        foreach (var action in actions)
        {
            action.DoAction(agent);
        }
    }

    public state CheckForTransition(Agent agent)
    {
        foreach ( Transition transition in transitions)
        {
            state newState = transition.CheckforTransition(agent);

            if(newState != null && newState != this) 
        {
            return newState;}
        }
        return null;
    }


}
