using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Agent : MonoBehaviour
{
    public Transform target;
    public state curstate;

    private void Update()
    {
        curstate?.DoAction(this);

    }

    private void ChanageState(state newstate)
    {
        if(newstate == null || newstate == curstate)
        {
            return;
        }

        curstate = newstate;
    }
}
