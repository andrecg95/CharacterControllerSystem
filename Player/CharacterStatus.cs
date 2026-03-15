using System.Collections.Generic;
using UnityEngine;

public class CharacterStatus : MonoBehaviour
{
    List<StatusEffect> _effects;

    [Header("Physical Properties")]
    public float Mass = 1f;
    public float JumpForce = 1f;
    public float Speed = 5f;
    public float ClimbSpeed = 4f;
    public float SwimSpeed = 2;
    public float SwimPaddleSpeed = 3;
    public float SwimBreastStrokeSpeed = 50f;
    public float SlopeLimit = 45f;
    public float SwingForce = 50f;

    public float GroundFriction = 100f;
    public float AirFriction = 200f;
    public float VineFriction = 5;
    public float SandFriction = 100f;
    public float WaterFriction = 100f;

    public float GroundAcceleration = 20f;
    public float AirAcceleration = 5f;
    public float WaterAcceleration = 20f;

    [Header("Stamina Consumption")]
    public float RunStamina = 10f;
    public float JumpStamina = 10f;
    public float ClimbStamina = 10f;
    public float ClimbIdleStamina = 10f;
    public float StompingStamina = 20f;


    void Start()
    {
        _effects = new List<StatusEffect>();   
    }

    public void AddEffect(StatusEffect effect)
    {
        _effects.Add(effect);
        effect.OnApply(this);
    }

    public void RemoveEffect(StatusEffect effect)
    {
        if(_effects.Remove(effect))
            effect.OnRemove(this);
    }

    /*public float walkingSpeed = 5f;
    public float flyingSpeed = 10f;
    public float climbingSpeed = 5f;
    public float hangingSpeed = 3f;
    public float swingSpeed = 50f;
    public float pushPullStrength = 50f;
    public float mass = 1f;

    [Tooltip("The initial force that overrides the momentum on stomp")]
    public float stompInitialForce = 10f;
    [Tooltip("Added force to player's gravity while in a stomp")]
    public float stompMaintainForce = 2f;
    [Tooltip("Midair movement slowdown factor. Can be increased to give player more leway when stomping from higher up")]
    public float stompSlowdownFactor = 0.5f;


    [Tooltip("Ground detection raycast when on ground")]
    public float groundRaycastDistance = 0.02f;
    [Tooltip("Ground detection raycast when on a platform")]
    public float platformRaycastDistance = 0.5f;
    [Tooltip("A continuous force applied when on ground. Makes walking down slopes smoother")]
    public float stickToGroundVelocity = 1f;*/


}

