
public class SandEffect : StatusEffect
{
    public void OnApply(CharacterStatus status)
    {
        status.GroundFriction += status.SandFriction;
    }

    public void OnRemove(CharacterStatus status)
    {
        status.GroundFriction -= status.SandFriction;
    }
}
