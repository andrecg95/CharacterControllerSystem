using UnityEngine;

namespace PlayerStates
{
    public class Crouching : Grounded
    {
        public Crouching(StateMachine stateMachine) : base(stateMachine)
        {

        }

        public override void Enter()
        {
            base.Enter();

            _movementController.Brake();

            _animator.SetBool("crouch", true);
        }

        public override void Update()
        {
            base.Update();

            float axisY = Input.GetAxisRaw("Vertical");
            float axisX = Input.GetAxisRaw("Horizontal");

            if (axisY != 0 || axisX != 0)
            {
                _stateMachine.SetCurrentState<CrouchWalking>();
                _animator.SetBool("move", true);
            }

            if (!Input.GetButton("Crouch"))
            {
                _stateMachine.SetCurrentState<Idle>();
                _animator.SetBool("crouch", false);
            }
        }
    }
}