using UnityEngine;

namespace PlayerStates
{
    public class Walking : Grounded
    {

        public Walking(StateMachine stateMachine) : base(stateMachine)
        {

        }

        public override void OnControllerColliderHit(ControllerColliderHit hit)
        {
            base.OnControllerColliderHit(hit);

            bool inFront = Vector3.Dot(hit.controller.transform.forward, hit.normal) < -0.1f;

            if (Input.GetButtonDown("Grab") && hit.gameObject.CompareTag("Draggable") && inFront)
            {
                _stateMachine.GetState<Dragging>().SetTargetObject(hit.gameObject.GetComponent<Rigidbody>());
                _stateMachine.SetCurrentState<Dragging>();
            }
        }

        public override void Enter()
        {
            _animator.SetBool("move", true);
        }

        public override void Update()
        {
            base.Update();

            float axisY = Input.GetAxisRaw("Vertical");
            float axisX = Input.GetAxisRaw("Horizontal");

            if (axisY == 0 && axisX == 0)
                _stateMachine.SetCurrentState<Idle>();

            if (Input.GetButton("Run"))
                _stateMachine.SetCurrentState<Running>();

            if (Input.GetButton("Crouch"))
                _stateMachine.SetCurrentState<CrouchWalking>();

            if (_movementController.SlopeAngle <= _characterStatus.SlopeLimit)
                _movementController.MoveAndRotate(new Vector3(axisX, 0, axisY));
            else if (_characterController.velocity.y > 0.01f)
                _movementController.Slide(Vector3.zero);
            else
                _stateMachine.SetCurrentState<Sliding>();
        }
    }
}