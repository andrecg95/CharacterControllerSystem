using UnityEngine;

public abstract class State
{
    protected StateMachine _stateMachine;


    public State(StateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }

    public abstract void Enter();

    public abstract void Update();

    public abstract void Exit();

    public abstract void OnTriggerEnter(Collider other);

    public abstract void OnTriggerStay(Collider other);

    public abstract void OnControllerColliderHit(ControllerColliderHit hit);
}
