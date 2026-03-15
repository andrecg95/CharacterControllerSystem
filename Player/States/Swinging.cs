using UnityEngine;

namespace PlayerStates
{
    public class Swinging : State
    {
        protected MovementController _movementController;
        protected CharacterController _characterController;
        protected CharacterStatus _characterStatus;
        protected ClimbingController _climbingController;
        protected Stamina _stamina;
        protected Animator _animator;

        Rigidbody _vine;


        public Swinging(StateMachine stateMachine) : base(stateMachine)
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
            _movementController.enabled = false;

            _animator.SetBool("swing", true);
        }

        public override void Exit()
        {
            _movementController.enabled = true;

            _animator.SetBool("swing", false);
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

            Vector3 dir = new Vector3(axisX, 0, axisY);

            _vine?.AddForce(_characterStatus.SwingForce * Time.deltaTime * _characterController.transform.TransformDirection(dir));

            Vector3 stickToVine = _vine.position - _characterController.transform.position;
            _characterController.Move(stickToVine);

            if (Input.GetButtonDown("Jump"))
            {
                _stamina.Consume(_characterStatus.JumpStamina);

                _movementController.Impulse(_vine.velocity);
                _stateMachine.SetCurrentState<Falling>();
            }
        }

        public void SetVine(Rigidbody swingObject)
        {
            _vine = swingObject;
        }
    }
}