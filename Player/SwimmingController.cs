using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(CharacterStatus))]
public class SwimmingController : MonoBehaviour
{
    const float ANGULAR_SPEED = 0.02f;

    [SerializeField] Transform m_MoveRelativeAxis;
    [SerializeField] float m_FlotingForce = 0.01f;

    CharacterController _characterController;
    CharacterStatus _characterStatus;

    Vector3 _velocity;
    float _speed;
    float _offsetY;
    bool _inWater;
    float _waterSuraceY;

    public bool InWater => _inWater;
    public bool IsDiving;
    public Vector3 Velocity => _velocity;
    public float WaterSuraceY => _waterSuraceY;
     

    void Start()
    {
        _characterController = GetComponent<CharacterController>();
        _characterStatus = GetComponent<CharacterStatus>();

        if (m_MoveRelativeAxis == null)
            m_MoveRelativeAxis = transform;

        _offsetY = _characterController.height / 2;

        _speed = _characterStatus.SwimSpeed;
    }

    void Update()
    {
        if(!IsDiving)
            FloatToSurface();

        if (_velocity.magnitude == 0)
            return;

        _velocity -= _characterStatus.WaterFriction * Time.deltaTime * _velocity.normalized;
        _velocity = Vector3.ClampMagnitude(_velocity, _speed);

        _characterController.Move(_velocity * Time.deltaTime);
    }

    public void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Water"))
        {
            _waterSuraceY = other.transform.position.y + other.transform.lossyScale.y / 2;
            _inWater = transform.position.y + _offsetY < _waterSuraceY;
        }
    }

    Vector3 GetRelativeAxis(Vector3 axis)
    {
        Vector3 eulerOrientation = m_MoveRelativeAxis.transform.eulerAngles;
        eulerOrientation.Scale(Vector3.up);

        Vector3 dirXZ = Quaternion.Euler(eulerOrientation) * axis.normalized;

        return dirXZ;
    }

    public void Swim(Vector3 axis, float speed)
    {
        if (axis.magnitude == 0)
            return;

        Vector3 dirXZ = GetRelativeAxis(axis);

        _velocity += _characterStatus.WaterAcceleration * Time.deltaTime * dirXZ;
        _speed = speed;

        RotateCharacter(dirXZ);
    }

    public void Dive(Vector3 axis)
    {
        if (axis.magnitude == 0)
            return;

        Vector3 dirXZ = m_MoveRelativeAxis.TransformDirection(axis);

        _velocity += _characterStatus.WaterAcceleration * Time.deltaTime * dirXZ;
        _speed = _characterStatus.SwimSpeed;

        RotateCharacter(dirXZ);
    }

    public void BreastStroke(Vector3 axis)
    {
        if (axis.magnitude == 0)
            return;

        Vector3 dirXZ = GetRelativeAxis(axis);

        _velocity += _characterStatus.SwimBreastStrokeSpeed * dirXZ;
        _speed = _characterStatus.SwimBreastStrokeSpeed;

        RotateCharacter(dirXZ);
    }

    public void Brake()
    {
        _velocity.Set(0, _velocity.y, 0);
    }

    public void Impulse(Vector3 force)
    {
        _velocity += force;
    }

    void RotateCharacter(Vector3 direction)
    {
        Vector3 angle = Quaternion.FromToRotation(transform.forward, direction).eulerAngles;
        angle[0] = angle[2] = 0;
        angle[1] = angle.y > 180 ? angle.y - 360 : angle.y;
        angle *= ANGULAR_SPEED;

        transform.forward = Quaternion.Euler(angle) * transform.forward;
    }

    void FloatToSurface()
    {
        if (transform.position.y + _offsetY < _waterSuraceY)
        {
            _velocity += Vector3.up * m_FlotingForce;
        }
        else
        {
            transform.position.Set(transform.position.x, _waterSuraceY - _offsetY, transform.position.z);
            _velocity.y = 0;
        }
    }

    public bool HasGround()
    {
        return Physics.Raycast(transform.position, Vector3.down, out RaycastHit groundHit, 0.1f);
    }
}
