using UnityEngine;

namespace PlayerStates
{
    public class SwimmingDive : Swimming
    {
        CharacterController _character;

        public SwimmingDive(StateMachine stateMachine) : base(stateMachine)
        {
            _character = _movementController.GetComponent<CharacterController>();
        }

        public override void Enter()
        {
            base.Enter();

            _swimmingController.IsDiving = true;

            _swimmingController.Impulse(new Vector3(0, -10, 0));

            _animator.SetBool("move", true);
        }

        public override void Exit()
        {
            base.Exit();

            _swimmingController.IsDiving = false;
        }

        public override void Update()
        {
            float axisY = Input.GetAxisRaw("Vertical");
            float axisX = Input.GetAxisRaw("Horizontal");

            _swimmingController.Dive(new Vector3(axisX, 0, axisY));

            float surfaceDist = Mathf.Abs(_character.transform.position.y + _character.height / 2 - _swimmingController.WaterSuraceY);

            if (_swimmingController.Velocity.y > 0 && surfaceDist < 0.3f)
                _stateMachine.SetCurrentState<Swimming>();
        }
    }
}
