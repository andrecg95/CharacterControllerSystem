using UnityEngine;

namespace PlayerStates
{
    public class Running : Grounded
    {
        protected float _speedMult = 2;
        protected RaycastHit _wallHit;
        protected int _plataformMask = 1 << 7;


        public Running(StateMachine stateMachine) : base(stateMachine)
        {

        }
        
        public override void Enter()
        {
            _characterStatus.Speed *= _speedMult;
            _animator.SetBool("speedup", true);
        }

        public override void Exit()
        {
            _characterStatus.Speed /= _speedMult;
            _animator.SetBool("speedup", false);
        }

        public override void Update()
        {
            base.Update();

            float axisY = Input.GetAxisRaw("Vertical");
            float axisX = Input.GetAxisRaw("Horizontal");

            if (axisY == 0 && axisX == 0)
                _stateMachine.SetCurrentState<Idle>();

            bool hasStamina = _stamina.Consume(_characterStatus.RunStamina * Time.deltaTime);

            if (!Input.GetButton("Run") || !hasStamina)
                _stateMachine.SetCurrentState<Walking>();

            Vector3 direction = new Vector3(axisX, 0, axisY);

            if (DetectWalls())
                _stateMachine.SetCurrentState<WallRunning>();
            else
                _movementController.MoveAndRotate(direction);
        }

        protected bool DetectWalls()
        {
            Vector3 origin = _characterController.transform.position + _characterController.center;
            float maxDist = _characterController.radius + 0.2f;

            bool hit = Physics.Raycast(origin, _characterController.transform.right, out _wallHit, maxDist, _plataformMask);

            if (!hit)
                hit = Physics.Raycast(origin, -_characterController.transform.right, out _wallHit, maxDist, _plataformMask);

            return hit;
        }
    }
}