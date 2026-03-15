using AttackSystem;
using UnityEngine;

namespace PlayerStates
{
    public class Stomping : State
    {
        protected MovementController _movementController;
        protected CharacterStatus _characterStatus;

        float _extraMass = 10;


        public Stomping(StateMachine stateMachine) : base(stateMachine)
        {
            _movementController = stateMachine.GetComponent<MovementController>();
            _characterStatus = stateMachine.GetComponent<CharacterStatus>();
        }

        public override void Enter()
        {
            _characterStatus.Mass += _extraMass;
        }

        public override void Exit()
        {
            _characterStatus.Mass -= _extraMass;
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

            _movementController.MoveAndRotate(new Vector3(axisX, 0, axisY));

            if (_movementController.IsGrounded)
            {
                _stateMachine.SetCurrentState<Idle>();

                Attack attack = new Attack();
                attack.Execute(10, 1, _movementController.transform.position);
            }
        }
    }
}