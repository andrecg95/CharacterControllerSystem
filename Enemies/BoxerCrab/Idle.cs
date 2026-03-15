using UnityEngine;

namespace BoxerCrabStates
{
    public class Idle : State
    {
        protected EnemyMovementController _movementController;
        protected EnemyStatus _enemyStatus;
        protected BoxerCrab _enemy;

        RaycastHit[] _detectedPlayers;


        public Idle(StateMachine stateMachine) : base(stateMachine)
        {
            _movementController = stateMachine.GetComponent<EnemyMovementController>();
            _enemyStatus = stateMachine.GetComponent<EnemyStatus>();
            _enemy = stateMachine.GetComponent<BoxerCrab>();

            _detectedPlayers = new RaycastHit[1];
        }

        public override void Enter()
        {
            _movementController.Brake();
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

        }

        public override void Update()
        {
            if (Physics.SphereCastNonAlloc(_movementController.transform.position, _enemyStatus.ViewRange, Vector3.up, _detectedPlayers, 0, LayerMask.GetMask("Player")) == 1)
            {
                _enemy.Target = _detectedPlayers[0].transform;
                _stateMachine.SetCurrentState<Chasing>();
            }
        }

    }
}
