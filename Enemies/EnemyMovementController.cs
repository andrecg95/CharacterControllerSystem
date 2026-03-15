using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class EnemyMovementController : MonoBehaviour
{
    static readonly Vector3 GRAVITY = new Vector3(0, -9.8f, 0);
    const float MAX_VERTICAL_VELOCITY = 20;
    const float ANGULAR_SPEED = 0.05f;

    [SerializeField] float m_Mass;
    [SerializeField] float m_Speed;
    [SerializeField] float m_Acceleration;

    CharacterController _characterController;

    Vector3 _velocity;
    Vector3 _moveForce;

    public bool IsGrounded => _characterController.isGrounded;


    void Start()
    {
        _characterController = GetComponent<CharacterController>();
    }

    void Update()
    {
        UpdateMovement();
    }

    void UpdateMovement()
    {
        Vector3 Fg;

        if (IsGrounded)
        {
            Fg = Vector3.zero;

            if (_velocity.y < 0)
                _velocity[1] = 0f;
        }
        else
        {
            Fg = m_Mass * GRAVITY;
        }

        _velocity += (Fg + _moveForce) * Time.deltaTime;

        // clamp horizontal/verical velocity
        Vector2 clampedXZ = Vector2.ClampMagnitude(new Vector2(_velocity.x, _velocity.z), m_Speed);
        float clampedY = Mathf.Clamp(_velocity.y, -MAX_VERTICAL_VELOCITY, MAX_VERTICAL_VELOCITY);
        _velocity.Set(clampedXZ.x, clampedY, clampedXZ.y);

        // sticks the enemy to the ground
        Vector3 offset = IsGrounded && _velocity.y <= 0 ? 0.01f * Vector3.down : Vector3.zero;
        Vector3 translation = _velocity * Time.deltaTime;
        _characterController.Move(translation + offset);

        _moveForce.Set(0, 0, 0);
    }

    public void MoveAndRotate(Vector3 direction)
    {
        if (direction.magnitude == 0)
            return;

        _moveForce += m_Acceleration * direction;

        Vector3 velXZ = _moveForce * Mathf.Sqrt(Mathf.Pow(_velocity.x, 2) + Mathf.Pow(_velocity.z, 2)) + _moveForce;
        _velocity.Set(velXZ.x, _velocity.y, velXZ.z);

        Vector3 angle = Quaternion.FromToRotation(transform.forward, direction).eulerAngles;
        angle[0] = angle[2] = 0;
        angle[1] = angle.y > 180 ? angle.y - 360 : angle.y;
        angle *= ANGULAR_SPEED;

        transform.forward = Quaternion.Euler(angle) * transform.forward;
    }

    public void Brake()
    {
        _velocity = new Vector3(0, _velocity.y, 0);
    }
}
