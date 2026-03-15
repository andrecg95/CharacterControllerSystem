using UnityEngine;

public class SandEffectArea : MonoBehaviour
{
    StatusEffect effect;


    void Start()
    {
        effect = new SandEffect(); 
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out CharacterStatus status))
            status.AddEffect(effect);
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out CharacterStatus status))
            status.RemoveEffect(effect);
    }
}
