using UnityEngine;

namespace PlayerStates
{
    public class SwimBreastStroke : Swimming
    {
        const float ACTION_DURATION = 1.5f;

        float _time;


        public SwimBreastStroke(StateMachine stateMachine) : base(stateMachine)
        {

        }

        public override void Enter()
        {
            base.Enter();

            Swim();

            _animator.SetBool("move", true);
        }

        public override void Update()
        {
            if (_swimmingController.HasGround())
                _stateMachine.SetCurrentState<Idle>();

            if (Time.time - _time < ACTION_DURATION)
                return;

            if (Input.GetButtonDown("Swim"))
                _swimPressTime = Time.time;
            else if(Input.GetButtonUp("Swim") && Time.time - _swimPressTime <= HOLD_TIME)
                Swim();
            else if(Time.time - _swimPressTime > HOLD_TIME)
                _stateMachine.SetCurrentState<Swimming>();
        }

        public void Swim()
        {
            float axisY = Input.GetAxisRaw("Vertical");
            float axisX = Input.GetAxisRaw("Horizontal");

            _swimmingController.BreastStroke(new Vector3(axisX, 0, axisY));

            _time = Time.time;
        }
    }
}