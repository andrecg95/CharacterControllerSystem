using UnityEngine;

namespace BoxerCrabStates
{
    public class Attacking : State
    {
        protected EnemyMovementController _movementController;
        protected EnemyStatus _enemyStatus;
        protected BoxerCrab _enemy;


        public Attacking(StateMachine stateMachine) : base(stateMachine)
        {
            _movementController = stateMachine.GetComponent<EnemyMovementController>();
            _enemyStatus = stateMachine.GetComponent<EnemyStatus>();
            _enemy = stateMachine.GetComponent<BoxerCrab>();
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
            float distance = Vector3.Distance(_enemy.Target.position, _enemy.transform.position);

            if (distance >= _enemyStatus.GiveUpRange)
                _stateMachine.SetCurrentState<Idle>();
        }
    }
}
