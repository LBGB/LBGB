
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace BetterFSM
{
    public Transform target;
    public class Agent : MonoBehaviour
    {
        private StateBase _curState;

        private Dictionary<StateType, StateBase> _states = new Dictionary<StateType, StateBase>();

        private void Start()
        {
            StateBase[] allStates = GetComponents<StateBase>();
            foreach (var state in allStates)
            {
                if (_states.ContainsKey(state.GetStateType) == false)
                {
                    _states.Add(state.GetStateType, state);
                    state.InitState(this);
                }
            }
        }          
       private void Update()
       {

       }
                
          
