using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class StateMachine : MonoBehaviour
{
    List<State> _states;
    State _currentState;

    public State CurrentState => _currentState;


    void Awake()
    {
        _states = new List<State>();
    }

    void Update()
    {
        _currentState.Update();
    }

    public void SetCurrentState(State state)
    {
        if (_currentState != null)
            _currentState.Exit();

        _currentState = state;
        _currentState.Enter();
    }

    public void SetCurrentState<T>()
    {
        var states = _states.OfType<T>();
        if(states.Count() > 0)
        {
            SetCurrentState(states.First() as State);
        }
    }

    public void AddState(State state)
    {
        _states.Add(state);
    }

    public T GetState<T>()
    {
        return _states.OfType<T>().First();
    }

    void OnTriggerEnter(Collider other)
    {
        _currentState.OnTriggerEnter(other);
    }

    void OnTriggerStay(Collider other)
    {
        _currentState.OnTriggerStay(other);
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        _currentState.OnControllerColliderHit(hit);
    }
}
