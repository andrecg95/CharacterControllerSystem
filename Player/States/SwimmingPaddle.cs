using UnityEngine;

namespace PlayerStates
{
    public class SwimmingPaddle : Swimming
    {
        public SwimmingPaddle(StateMachine stateMachine) : base(stateMachine)
        {

        }

        public override void Enter()
        {
            base.Enter();

            _animator.SetBool("move", true);
        }

        public override void Update()
        {
            float axisY = Input.GetAxisRaw("Vertical");
            float axisX = Input.GetAxisRaw("Horizontal");

            if (_swimmingController.HasGround())
                _stateMachine.SetCurrentState<Idle>();
            else if (Input.GetButton("Swim"))
                _swimmingController.Swim(new Vector3(axisX, 0, axisY), _characterStatus.SwimPaddleSpeed);
            else
                _stateMachine.SetCurrentState<Swimming>();
        }
    }
}