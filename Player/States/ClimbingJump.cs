using UnityEngine;

namespace PlayerStates
{
    public class ClimbingJump : State
    {
        protected MovementController _movementController;
        protected CharacterController _characterController;
        protected CharacterStatus _characterStatus;
        protected ClimbingController _climbingController;
        protected Animator _animator;


        public ClimbingJump(StateMachine stateMachine) : base(stateMachine)
        {
            _movementController = stateMachine.GetComponent<MovementController>();
            _climbingController = stateMachine.GetComponent<ClimbingController>();
            _animator = stateMachine.GetComponentInChildren<Animator>();
        }

        public override void Enter()
        {
            _animator.SetTrigger("jump");
            _movementController.enabled = false;
        }

        public override void Exit()
        {
            _movementController.enabled = true;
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
            Vector3 velocity = _climbingController.UpdateVelocity();

            if(_climbingController.IsEdgeDetected)
                _stateMachine.SetCurrentState<ClimbingUp>();

            else if(velocity.magnitude <= 0.1f)
                _stateMachine.SetCurrentState<Climbing>();
            
            else if(!_climbingController.IsClimbing)
                _stateMachine.SetCurrentState<Falling>();
        }
    }
}