using UnityEngine;

namespace PlayerStates
{
    public class Falling : State
    {
        protected MovementController _movementController;
        protected ClimbingController _climbingController;
        protected SwimmingController _swimmingController;
        protected Animator _animator;


        public Falling(StateMachine stateMachine) : base(stateMachine)
        {
            _movementController = stateMachine.GetComponent<MovementController>();
            _climbingController = stateMachine.GetComponent<ClimbingController>();
            _swimmingController = stateMachine.GetComponent<SwimmingController>();
            _animator = stateMachine.GetComponentInChildren<Animator>();
        }

        public override void Enter()
        {
            _animator.SetBool("ground", false);
            _animator.SetTrigger("exit");
        }

        public override void Exit()
        {

        }

        public override void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("SwingingVines"))
            {
                _stateMachine.SetCurrentState<Swinging>();
                _stateMachine.GetState<Swinging>().SetVine(other.GetComponent<Rigidbody>());
            }
        }

        public override void OnTriggerStay(Collider other)
        {
            
        }

        public override void OnControllerColliderHit(ControllerColliderHit hit)
        {
            bool inFront = Vector3.Dot(hit.controller.transform.forward, hit.normal) < -0.1f;

            if (!inFront)
                return;

            if (hit.gameObject.CompareTag("Vines"))
                _stateMachine.SetCurrentState<Climbing>();

            else if (_climbingController.IsEdgeDetected)
                _stateMachine.SetCurrentState<ClimbingLedge>();
        }

        public override void Update()
        {
            _climbingController.UpdateRays();

            if (_movementController.IsGrounded)
                _stateMachine.SetCurrentState<Idle>();
            else if (_swimmingController.InWater)
                _stateMachine.SetCurrentState<Swimming>();
            else if (Input.GetButton("Crouch"))
                _stateMachine.SetCurrentState<Stomping>();

            float axisY = Input.GetAxisRaw("Vertical");
            float axisX = Input.GetAxisRaw("Horizontal");

            Vector3 direction = new Vector3(axisX, 0, axisY);
            _movementController.MoveAndRotate(direction);
        }
    }
}