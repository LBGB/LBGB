using System.Collections;
using UnityEngine;

public class SimpleFSM : MonoBehaviour
{
    public Transform target;
    public float chaseRange = 5;
    public float chaseSpeed = 5;
    public States curStates;
    IEnumerator Start()
    {
        while (true)
        {
            switch (curStates)
            {
                case States.Init:
                    curStates = States.Idle;
                    break;
                    case States.Idle:
                    Idle();
                    break;
                case States.Chase:
                    Chase();
                     break;
            }

           yield return null;
        }
        
    }
    
 private void Idle()
    {
        if(Vector3.Distance(target.position, target.position) <= chaseRange)
        {
            curStates = States.Chase;
        }
    }

    private void Chase()
    {
        Vector3 direction = target.position - target.position;
        direction.Normalize();
        transform.position += direction * Time.deltaTime;
        if (Vector3.Distance(target.position, target.position) < chaseRange)
        {
            curStates = States.Idle;
        }
    }

    public enum States
    {
        Init,
        Idle,
        Chase
    }
}
