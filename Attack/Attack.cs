using UnityEngine;

namespace AttackSystem
{
    class Attack
    {
        AttackEffect _attackEffect;
        RaycastHit[] _targets;


        public Attack(AttackEffect attackEffect = null)
        {
            _attackEffect = attackEffect;
            _targets = new RaycastHit[1];
        }

        public void Execute(float damage, float radius, Vector3 position)
        {
            int hitCount = Physics.SphereCastNonAlloc(position, radius, Vector3.down, _targets, 0, LayerMask.GetMask("Attackable"));

            if(hitCount > 0)
            {
                _targets[0].transform.GetComponent<Attackable>().OnAttack(damage);
            }
        }
    }
}
