using UnityEngine;

namespace PlayerStates
{
    public class ClimbingUp : State
    {
        protected MovementController _movementController;
        protected CharacterController _characterController;
        protected CharacterStatus _characterStatus;
        protected ClimbingController _climbingController;


        public ClimbingUp(StateMachine stateMachine) : base(stateMachine)
        {
            _movementController = stateMachine.GetComponent<MovementController>();
            _climbingController = stateMachine.GetComponent<ClimbingController>();
        }

        public override void Enter()
        {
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
            // TODO: wait for animation to finish, then climbLedge
            _climbingController.ClimbLedge();

            _stateMachine.SetCurrentState<Idle>();
        }
    }
}