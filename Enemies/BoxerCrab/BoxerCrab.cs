using BoxerCrabStates;
using UnityEngine;

public class BoxerCrab : MonoBehaviour
{
    StateMachine _stateMachine;

    public Transform Target { get; set; }


    void Start()
    {
        _stateMachine = GetComponent<StateMachine>();

        var defaultState = new Idle(_stateMachine);
        _stateMachine.AddState(defaultState);
        _stateMachine.AddState(new Chasing(_stateMachine));
        _stateMachine.AddState(new Attacking(_stateMachine));

        _stateMachine.SetCurrentState(defaultState);
    }

    void Update()
    {
        
    }
}
