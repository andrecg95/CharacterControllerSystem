using UnityEngine;

namespace PlayerStates
{
    public class Swimming : State
    {
        public const float HOLD_TIME = 0.2f;

        protected MovementController _movementController;
        protected ClimbingController _climbingController;
        protected SwimmingController _swimmingController;
        protected CharacterStatus _characterStatus;
        protected Stamina _stamina;
        protected Animator _animator;

        protected float _swimPressTime;


        public Swimming(StateMachine stateMachine) : base(stateMachine)
        {
            _movementController = stateMachine.GetComponent<MovementController>();
            _climbingController = stateMachine.GetComponent<ClimbingController>();
            _swimmingController = stateMachine.GetComponent<SwimmingController>();
            _characterStatus = stateMachine.GetComponent<CharacterStatus>();
            _stamina = stateMachine.GetComponent<Stamina>();
            _animator = stateMachine.GetComponentInChildren<Animator>();
        }

        public override void Enter()
        {
            _movementController.enabled = false;
            _swimmingController.enabled = true;

            _swimmingController.Impulse(new Vector3(0, _movementController.Velocity.y, 0));

            _animator.SetBool("swim", true);
            _animator.SetBool("move", false);
        }

        public override void Exit()
        {
            _movementController.enabled = true;
            _swimmingController.enabled = false;

            _animator.SetBool("swim", false);
        }

        public override void OnTriggerEnter(Collider other)
        {
            
        }

        public override void OnTriggerStay(Collider other)
        {

        }

        public override void OnControllerColliderHit(ControllerColliderHit hit)
        {
            
        }

        public override void Update()
        {
            float axisY = Input.GetAxisRaw("Vertical");
            float axisX = Input.GetAxisRaw("Horizontal");

            if (Input.GetButtonDown("Jump") && _stamina.Current >= _characterStatus.JumpStamina)
            {
                _stamina.Consume(_characterStatus.JumpStamina);
                _stateMachine.SetCurrentState<Falling>();
                _movementController.ResetVelocity();
                _movementController.Jump();
            }
            else if (_swimmingController.HasGround())
            {
                _stateMachine.SetCurrentState<Idle>();
            }

            if (Input.GetButtonDown("Swim"))
                _swimPressTime = Time.time;

            if(Input.GetButtonDown("Dive"))
                _stateMachine.SetCurrentState<SwimmingDive>();

            if (axisY == 0 && axisX == 0)
            {
                _swimmingController.Brake();
                _animator.SetBool("move", false);
                return;
            }

            if (Input.GetButton("Swim") && Time.time - _swimPressTime > HOLD_TIME)
                _stateMachine.SetCurrentState<SwimmingPaddle>();
            else if (Input.GetButtonUp("Swim") && Time.time - _swimPressTime <= HOLD_TIME)
                _stateMachine.SetCurrentState<SwimBreastStroke>();
            else
            {
                _swimmingController.Swim(new Vector3(axisX, 0, axisY), _characterStatus.SwimSpeed);
                _animator.SetBool("move", true);
            }
        }
    }
}