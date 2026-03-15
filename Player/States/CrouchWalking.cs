using UnityEngine;

namespace PlayerStates
{
    public class CrouchWalking : Grounded
    {
        float _speedFactor = 2;


        public CrouchWalking(StateMachine stateMachine) : base(stateMachine)
        {
            
        }

        public override void Enter()
        {
            _characterStatus.Speed /= _speedFactor;
            _animator.SetBool("crouch", true);
        }

        public override void Exit()
        {
            _characterStatus.Speed *= _speedFactor;
        }

        public override void Update()
        {
            base.Update();

            float axisY = Input.GetAxisRaw("Vertical");
            float axisX = Input.GetAxisRaw("Horizontal");

            if (axisY == 0 && axisX == 0)
            {
                _stateMachine.SetCurrentState<Crouching>();
                _animator.SetBool("move", false);
            }

            if (!Input.GetButton("Crouch"))
            {
                _stateMachine.SetCurrentState<Walking>();
                _animator.SetBool("crouch", false);
            }

            Vector3 direction = new Vector3(axisX, 0, axisY);
            _movementController.MoveAndRotate(direction);
        }
    }
}