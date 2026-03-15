
namespace AttackSystem
{
    interface Attackable
    {
        public void OnAttack(float damage);

        public void OnEffect(AttackEffect effect);
    }
}
