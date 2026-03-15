using UnityEngine;

namespace PlayerStates
{
    public class ClimbingLedge : State
    {
        protected MovementController _movementController;
        protected CharacterController _characterController;
        protected CharacterStatus _characterStatus;
        protected ClimbingController _climbingController;
        protected Stamina _stamina;
        protected Animator _animator;

        float _lastAxisY;


        public ClimbingLedge(StateMachine stateMachine) : base(stateMachine)
        {
            _movementController = stateMachine.GetComponent<MovementController>();
            _characterController = stateMachine.GetComponent<CharacterController>();
            _characterStatus = stateMachine.GetComponent<CharacterStatus>();
            _climbingController = stateMachine.GetComponent<ClimbingController>();
            _stamina = stateMachine.GetComponent<Stamina>();
            _animator = stateMachine.GetComponentInChildren<Animator>();
        }

        public override void Enter()
        {
            _movementController.ResetVelocity();
            _movementController.enabled = false;

            _climbingController.GrabLedge();

            _animator.SetBool("hang", true);
        }

        public override void Exit()
        {
            _movementController.enabled = true;
            _animator.SetBool("hang", false);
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

            Vector3 dir = new Vector3(axisX, 0, 0);
            bool onWall = _climbingController.Move(dir);

            float staminaConsumption = dir.magnitude != 0 ? _characterStatus.ClimbStamina : _characterStatus.ClimbIdleStamina;
            bool hasStamina = _stamina.Consume(staminaConsumption * Time.deltaTime);

            if (!onWall || !hasStamina)
                _stateMachine.SetCurrentState<Falling>();

            else if (axisY > 0 && _lastAxisY == 0)
                _stateMachine.SetCurrentState<ClimbingUp>();

            else if (Input.GetButton("Crouch"))
                _stateMachine.SetCurrentState<Stomping>();

            else if (Input.GetButtonDown("Jump"))
            {
                _stamina.Consume(_characterStatus.JumpStamina);
                _stateMachine.SetCurrentState<Idle>();
                Vector3 jumpDir = Quaternion.AngleAxis(45, _movementController.transform.right) * -_movementController.transform.forward;
                _movementController.Impulse(jumpDir * _characterStatus.JumpForce);
            }

            _lastAxisY = axisY;
        }
    }
}