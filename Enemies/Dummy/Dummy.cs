using AttackSystem;
using System.Collections;
using TMPro;
using UnityEngine;

public class Dummy : MonoBehaviour, Attackable
{
    const float TextDuration = 3;

    [SerializeField]
    TextMeshProUGUI m_Text;

    Coroutine _countDown;


    void Start()
    {

    }

    void Update()
    {

    }

    public void OnAttack(float damage)
    {
        SetText(damage.ToString("F2"));
    }

    public void OnEffect(AttackEffect effect)
    {
        SetText(effect.GetType().Name);
    }

    void SetText(string text)
    {
        m_Text.text = text;

        if (_countDown != null)
            StopCoroutine(_countDown);

        _countDown = StartCoroutine(CountDownText());
    }

    IEnumerator CountDownText()
    {
        yield return new WaitForSeconds(TextDuration);

        m_Text.text = string.Empty;
    }
}
