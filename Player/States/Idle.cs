using UnityEngine;

namespace PlayerStates
{
    public class Idle : Grounded
    {
        public Idle(StateMachine stateMachine) : base(stateMachine)
        {
            
        }

        public override void Enter()
        {
            base.Enter();

            _movementController.Brake();
            _animator.SetBool("move", false);
        }

        public override void Update()
        {
            base.Update();

            float axisY = Input.GetAxisRaw("Vertical");
            float axisX = Input.GetAxisRaw("Horizontal");

            if (axisY != 0 || axisX != 0)
                _stateMachine.SetCurrentState<Walking>();

            if(Input.GetButton("Crouch"))
                _stateMachine.SetCurrentState<Crouching>();

            if (_movementController.SlopeAngle > _characterStatus.SlopeLimit)
                _stateMachine.SetCurrentState<Sliding>();
        }
    }
}