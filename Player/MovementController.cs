using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(CharacterStatus))]
public class MovementController : MonoBehaviour
{
    static readonly Vector3 GRAVITY = new Vector3(0, -9.8f, 0);

    const float MAX_VERTICAL_VELOCITY = 20;
    const float ANGULAR_SPEED = 0.05f;

    [SerializeField] Transform m_MoveRelativeAxis;

    CharacterController _characterController;
    CharacterStatus _characterStatus;

    Vector3 _velocity;
    Vector3 _moveForce;
    float _slopeAngle;
    RaycastHit _groundHit;

    public Vector3 Velocity => _velocity;
    public bool IsGrounded => _characterController.isGrounded;
    public float SlopeAngle => _slopeAngle;


    void Start()
    {
        _characterController = GetComponent<CharacterController>();
        _characterStatus = GetComponent<CharacterStatus>();

        if (m_MoveRelativeAxis == null)
            m_MoveRelativeAxis = transform;
    }

    void Update()
    {
        if (Physics.Raycast(transform.position, Vector3.down, out _groundHit, _characterController.height / 2 + 0.3f))
            _slopeAngle = Vector3.Angle(Vector3.up, _groundHit.normal);

        UpdateMovement();
    }

    void UpdateMovement()
    {
        Vector3 Fg, Fa, Fn;
            
        Vector3 velXZ = new Vector3(_velocity.x, 0, _velocity.z);

        if (IsGrounded)
        {
            Fg = Vector3.zero;
            Fn = -Fg.y * Mathf.Cos(Mathf.Deg2Rad * _slopeAngle) * _groundHit.normal;
            Fa = _characterStatus.GroundFriction * -velXZ;

            if (_slopeAngle < _characterStatus.SlopeLimit && _velocity.y < 0)
                _velocity[1] = 0f;
        }
        else
        {
            Fg = _characterStatus.Mass * GRAVITY;
            Fn = Vector3.zero;
            Fa = _characterStatus.AirFriction * -velXZ;
        }

        Fa = Fa.normalized * Mathf.Min(velXZ.magnitude, Fa.magnitude);

        // when collide with something above, the actor must fall immediately. The velocity must be 0
        //if ((_characterController.collisionFlags & CollisionFlags.Above) != 0 && _velocity.y > 0f)
        //    _velocity[1] = 0f;

        _velocity += (Fg + Fa + _moveForce) * Time.deltaTime;

        // clamp horizontal/verical velocity
        Vector2 clampedXZ = Vector2.ClampMagnitude(new Vector2(_velocity.x, _velocity.z), _characterStatus.Speed);
        float clampedY = Mathf.Clamp(_velocity.y, -MAX_VERTICAL_VELOCITY, MAX_VERTICAL_VELOCITY);
        _velocity.Set(clampedXZ.x, clampedY, clampedXZ.y);

        // sticks the player to the ground
        Vector3 offset = IsGrounded && _velocity.y <= 0 ? 0.01f * Vector3.down : Vector3.zero;
        Vector3 translation = _velocity * Time.deltaTime;
        _characterController.Move(translation + offset);

        //var sp = transform.position + _characterController.center;
        //Debug.DrawLine(sp, sp + _moveForce, Color.black, 2f);

        Vector3 startPoint = transform.position + (Vector3.up * 2);
        Debug.DrawLine(startPoint, startPoint + _velocity.normalized, Color.red, 0.1f);
        Debug.DrawLine(startPoint, startPoint + _moveForce.normalized, Color.blue, 0.1f);
        Debug.DrawLine(startPoint, startPoint + Fa.normalized, Color.green, 0.1f);

        _moveForce.Set(0, 0, 0);
    }


    public void Jump()
    {
        _velocity += new Vector3(0, _characterStatus.JumpForce, 0);
    }

    public void Impulse(Vector3 force)
    {
        _velocity += force;
    }

    Vector3 GetRelativeAxis(Vector3 axis)
    {
        Vector3 eulerOrientation = m_MoveRelativeAxis.transform.eulerAngles;
        eulerOrientation.Scale(Vector3.up);

        Vector3 dirXZ = Quaternion.Euler(eulerOrientation) * axis.normalized;

        return dirXZ;
    }

    public void MoveAndRotate(Vector3 axis)
    {
        if (axis.magnitude == 0)
            return;

        Vector3 dirXZ = GetRelativeAxis(axis);

        _moveForce += (IsGrounded ? _characterStatus.GroundAcceleration : _characterStatus.AirAcceleration) * dirXZ;

        // change velocity to the direction of move
        Vector3 velXZ = dirXZ * Mathf.Sqrt(Mathf.Pow(_velocity.x, 2) + Mathf.Pow(_velocity.z, 2)) + _moveForce;
        _velocity.Set(velXZ.x, _velocity.y, velXZ.z);

        // rotate the actor to the movement direction (XZ)
        RotateCharacter(dirXZ);
    }

    public void RotateCharacter(Vector3 direction)
    {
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

    public void Slide(Vector3 axis)
    { 
        Vector3 slopeDirection = Vector3.Cross(_groundHit.normal, Vector3.Cross(_groundHit.normal, Vector3.up));

        if (axis.magnitude != 0)
        {
            Vector3 dirXZ = GetRelativeAxis(axis);

            Quaternion rotation = Quaternion.FromToRotation(new Vector3(slopeDirection.x, 0, slopeDirection.z), new Vector3(dirXZ.x, 0, dirXZ.z));

            Quaternion rot = Quaternion.Euler(new Vector3(0, rotation.eulerAngles.y > 180 ? -45 : 45, 0));
            slopeDirection = rot * slopeDirection;
        }
        
        _moveForce += slopeDirection * 20f;
    }

    public void WallRun(Vector3 wallDir)
    {
        _velocity = _velocity.magnitude * wallDir;

        _moveForce += _characterStatus.GroundAcceleration * wallDir;

        RotateCharacter(wallDir);
    }

    public void ResetVelocity()
    {
        _velocity.Set(0, 0, 0);
    }
}
