using UnityEngine;

namespace BoxerCrabStates
{
    public class Chasing : State
    {
        protected EnemyMovementController _movementController;
        protected EnemyStatus _enemyStatus;
        protected BoxerCrab _enemy;


        public Chasing(StateMachine stateMachine) : base(stateMachine)
        {
            _movementController = stateMachine.GetComponent<EnemyMovementController>();
            _enemyStatus = stateMachine.GetComponent<EnemyStatus>();
            _enemy = stateMachine.GetComponent<BoxerCrab>();
        }

        public override void Enter()
        {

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
            _movementController.MoveAndRotate(_enemy.Target.position - _enemy.transform.position);

            float distance = Vector3.Distance(_enemy.Target.position, _enemy.transform.position);

            if (distance <= _enemyStatus.AttackRange)
                _stateMachine.SetCurrentState<Attacking>();
            else if(distance > _enemyStatus.GiveUpRange)
                _stateMachine.SetCurrentState<Idle>();
        }
    }
}
