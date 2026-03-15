using UnityEngine;

namespace PlayerStates
{
    public class Dragging : Grounded
    {
        float _speedFactor = 2f;
        bool _firstFrame;

        Rigidbody _targetObject;
        Vector3 _pointOffset;


        public Dragging(StateMachine stateMachine) : base(stateMachine)
        {
            
        }

        public override void Enter()
        {
            _characterStatus.Speed /= _speedFactor;

            _movementController.Brake();

            _firstFrame = true;

            Vector3 midPoint = _characterController.transform.position + Vector3.up * (_characterController.height / 2);
            if (Physics.Raycast(midPoint, _characterController.transform.forward, out RaycastHit midHit, 1f))
            {
                //_characterController.transform.position = new Vector3(midHit.point.x, _characterController.transform.position.y, midHit.point.z) + midHit.normal * (_characterController.radius +0.1f);
                _pointOffset = new Vector3(midHit.point.x, _characterController.transform.position.y, midHit.point.z) + (midHit.normal*0.26f) - _targetObject.transform.position;
            }

            _animator.SetBool("drag", true);
        }

        public override void Exit()
        {
            _characterStatus.Speed *= _speedFactor;

            _animator.SetBool("drag", false);
        }

        public override void OnControllerColliderHit(ControllerColliderHit hit)
        {
            
        }

        public override void Update()
        {
            base.Update();

            float axisY = Input.GetAxisRaw("Vertical");

            Vector3 midPoint = _characterController.transform.position + Vector3.up * (_characterController.height / 2);
            bool contact = Physics.Raycast(midPoint, _characterController.transform.forward, out RaycastHit midHit, 1f);

            if (!contact || (Input.GetButtonDown("Grab") && !_firstFrame))
            {
                _stateMachine.SetCurrentState<Idle>();
                return;
            }

            Vector3 offset = _targetObject.transform.position + _pointOffset - _characterController.transform.position;
            _characterController.Move(offset + 0.01f * Vector3.down);

            _characterController.transform.forward = -midHit.normal;

            Vector3 force = _characterController.transform.TransformDirection(new Vector3(0, 0, axisY));
            _targetObject.AddForce(force);

            _firstFrame = false;
        }

        public void SetTargetObject(Rigidbody target)
        {
            _targetObject = target;
            _pointOffset = _characterController.transform.position - target.transform.position;
        }
    }
}