using UnityEngine;

namespace PlayerStates
{
    public class Grounded : State
    {
        protected MovementController _movementController;
        protected CharacterController _characterController;
        protected CharacterStatus _characterStatus;
        protected ClimbingController _climbingController;
        protected Animator _animator;
        protected Stamina _stamina;


        public Grounded(StateMachine stateMachine) : base(stateMachine)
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
            _animator.SetBool("ground", true);
        }

        public override void Exit()
        {
            
        }

        public override void OnTriggerEnter(Collider other)
        {
            
        }

        public override void OnTriggerStay(Collider other)
        {

        }

        public override void OnControllerColliderHit(ControllerColliderHit hit)
        {
            bool inFront = Vector3.Dot(hit.controller.transform.forward, hit.normal) < -0.1f;

            if (hit.gameObject.CompareTag("Vines") && inFront)
                _stateMachine.SetCurrentState<Climbing>();
        }

        public override void Update()
        {
            if (!_movementController.IsGrounded)
                _stateMachine.SetCurrentState<Falling>();

            if (Input.GetButtonDown("Jump") && _movementController.SlopeAngle <= _characterStatus.SlopeLimit && _stamina.Current >= _characterStatus.JumpStamina) 
            {
                _animator.SetTrigger("jump");
                _stamina.Consume(_characterStatus.JumpStamina);
                _movementController.Jump();
            }
        }
    }
}