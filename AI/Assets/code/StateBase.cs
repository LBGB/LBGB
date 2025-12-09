using BetterFSM;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

  public abstract class StateBase : MonoBehaviour
{
    protected Agent _myAgent;

    public abstract StateType GetStateType { get; }

    public void InitState(Agent agent)
    {
        _myAgent = agent;
    }
    public virtual void OnStateEnter() { }
    public virtual StateType OnStartUpdate() { }
    public virtual void OnStateLateUpdate() { }
    public virtual void OnStateFixedUpdate() { }

    public virtual void On


}


public enum StateType
{
    Init,
    Idle,
    Chase
}
