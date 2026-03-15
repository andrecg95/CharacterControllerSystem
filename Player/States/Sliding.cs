using UnityEngine;

namespace PlayerStates
{
    public class Sliding : Grounded
    {
        float _speedFactor = 2f;


        public Sliding(StateMachine stateMachine) : base(stateMachine)
        {

        }

        public override void Enter()
        {
            _characterStatus.Speed *= _speedFactor;

            _movementController.Brake();
        }

        public override void Exit()
        {
            _characterStatus.Speed /= _speedFactor;
        }

        public override void Update()
        {
            base.Update();
           
            float axisY = Input.GetAxisRaw("Vertical");
            float axisX = Input.GetAxisRaw("Horizontal");

            _movementController.Slide(new Vector3(axisX, 0, axisY));

            if (_movementController.SlopeAngle < _characterStatus.SlopeLimit && _movementController.Velocity.magnitude < 1f)
                _stateMachine.SetCurrentState<Idle>();
        }
    }
}