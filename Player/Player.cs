using PlayerStates;
using UnityEngine;

[RequireComponent(typeof(StateMachine))]
public class Player : MonoBehaviour
{
    StateMachine _stateMachine;


    void Start()
    {
        _stateMachine = GetComponent<StateMachine>();

        var defaultState = new Idle(_stateMachine);
        _stateMachine.AddState(defaultState);
        _stateMachine.AddState(new Walking(_stateMachine));
        _stateMachine.AddState(new Falling(_stateMachine));
        _stateMachine.AddState(new Running(_stateMachine));
        _stateMachine.AddState(new Crouching(_stateMachine));
        _stateMachine.AddState(new CrouchWalking(_stateMachine));
        _stateMachine.AddState(new Sliding(_stateMachine));
        _stateMachine.AddState(new WallRunning(_stateMachine));
        _stateMachine.AddState(new Climbing(_stateMachine));
        _stateMachine.AddState(new ClimbingUp(_stateMachine));
        _stateMachine.AddState(new ClimbingJump(_stateMachine));
        _stateMachine.AddState(new ClimbingLedge(_stateMachine));
        _stateMachine.AddState(new Swinging(_stateMachine));
        _stateMachine.AddState(new Dragging(_stateMachine));
        _stateMachine.AddState(new Stomping(_stateMachine));
        _stateMachine.AddState(new Swimming(_stateMachine));
        _stateMachine.AddState(new SwimmingPaddle(_stateMachine));
        _stateMachine.AddState(new SwimBreastStroke(_stateMachine));
        _stateMachine.AddState(new SwimmingDive(_stateMachine));

        _stateMachine.SetCurrentState(defaultState);
    }

    void Update()
    {
        
    }
}
