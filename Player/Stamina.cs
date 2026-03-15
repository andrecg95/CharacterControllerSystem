using System;
using UnityEngine;

public class Stamina : MonoBehaviour
{
    [SerializeField] float m_Max;
    [Tooltip("Stamina per second")] 
    [SerializeField] float m_RecoveryRate;

    float _current;
    float _time;

    public float Current => _current;
    public float Max => m_Max;


    void Start()
    {
        _current = m_Max;
        _time = Time.time;
    }

    void Update()
    {
        if(_current < m_Max && Time.time - _time >= 1f)
        {
            _time = Time.time;
            Recover(m_RecoveryRate);
        }
    }

    public void Recover(float amount)
    {
        _current = Mathf.Min(_current + amount, m_Max);
    }

    public bool Consume(float amount)
    {
        float value = _current - amount;

        if (value < 0)
            return false;

        _current = Mathf.Max(0, value);

        return true;
    }
}

