using UnityEngine;

namespace PlayerStates
{
    public class WallRunning : Running
    {
        Vector3 _previousDirection;

        public WallRunning(StateMachine stateMachine) : base(stateMachine)
        {

        }

        public override void Enter()
        {
            base.Enter();

            DetectWalls();
            _previousDirection = CalculateWallDirection();
            //_movementController.WallRun(_characterStatus.GroundAcceleration * 10 * Vector3.up);
        }

        public override void Update()
        {
            float axisY = Input.GetAxisRaw("Vertical");
            float axisX = Input.GetAxisRaw("Horizontal");

            if (axisY == 0 && axisX == 0)
                _stateMachine.SetCurrentState<Idle>();

            bool hasStamina = _stamina.Consume(_characterStatus.RunStamina * Time.deltaTime);

            //Vector3 direction = new Vector3(axisX, 0, axisY);

            bool wallDetected = DetectWalls();
            Vector3 wallDir = CalculateWallDirection();

            if (DetectWalls() && Vector3.Dot(_previousDirection, wallDir) == 1 && hasStamina && Input.GetButton("Run"))
                _movementController.WallRun(CalculateWallDirection());
            else
                _stateMachine.SetCurrentState<Walking>();
        }

        Vector3 CalculateWallDirection()
        {
            Vector3 wallDir = Vector3.Cross(_wallHit.normal, Vector3.up);

            if (Vector3.Dot(wallDir, _characterController.transform.forward) < 0)
                wallDir *= -1;

            return wallDir;
        }
    }
}