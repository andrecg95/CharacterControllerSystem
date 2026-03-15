using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(CharacterStatus))]
public class ClimbingController : MonoBehaviour
{
    CharacterController _characterController;
    CharacterStatus _characterStatus;

    RaycastHit _midHit, _climbLedgeHit;
    bool _midContact, _headContact, _climbLedgeContact, _groundContact;
    float _rayCastDistance;
    Vector3 _velocity;

    public bool IsEdgeDetected => !_headContact && _climbLedgeContact;
    public bool IsClimbing => _midContact;


    void Start()
    {
        _characterController = GetComponent<CharacterController>();
        _characterStatus = GetComponent<CharacterStatus>();

        _rayCastDistance = _characterController.radius + 0.3f;
    }

    public bool Move(Vector3 direction)
    {
        UpdateRays();

        if (!_midContact || (_groundContact && direction.y < 0))
            return false;

        // keep player on the wall
        Vector3 offset = _midHit.point - transform.position - transform.forward * _characterController.radius;
        offset[1] = 0;
        transform.position += offset;

        Vector3 translation = _characterStatus.ClimbSpeed * Time.deltaTime * transform.TransformDirection(direction);

        _characterController.Move(translation);
        transform.forward = -_midHit.normal;

        return true;
    }

    public void Jump(Vector3 direction)
    {
        _velocity = direction * _characterStatus.JumpForce;
    }

    public void UpdateRays()
    {
        Vector3 midPoint = transform.position + Vector3.up * (_characterController.height / 2);
        Vector3 headPoint = new Vector3(transform.position.x, midPoint.y + _characterController.height / 2, transform.position.z);
        Vector3 climbUpPoint = headPoint + _characterController.radius * 2 * transform.forward;

        _midContact = Physics.Raycast(midPoint, transform.forward, out _midHit, _rayCastDistance);
        _headContact = Physics.Raycast(headPoint, transform.forward, out _, _rayCastDistance);
        _climbLedgeContact = Physics.Raycast(climbUpPoint, -transform.up, out _climbLedgeHit, _rayCastDistance);
        _groundContact = Physics.Raycast(transform.position, -transform.up, out _, 0.1f);

        Debug.DrawLine(midPoint, midPoint + transform.forward, Color.black, 0.1f);
        Debug.DrawLine(headPoint, headPoint + transform.forward, Color.black, 0.1f);
        Debug.DrawLine(climbUpPoint, climbUpPoint + -transform.up, Color.black, 0.1f);
    }

    public void ClimbLedge()
    {
        if (_climbLedgeContact)
        {
            _characterController.enabled = false;
            transform.position = _climbLedgeHit.point;
            _characterController.enabled = true;
        }
    }

    public Vector3 UpdateVelocity()
    {
        UpdateRays();

        _characterController.Move(_velocity * Time.deltaTime);
        _velocity -= _characterStatus.VineFriction * Time.deltaTime * _velocity.normalized;

        return _velocity;
    }

    public async void GrabLedge()
    {
        await Task.Yield();
        float distance = _climbLedgeHit.distance - 0.05f;
        _characterController.Move(distance * -Vector3.up);
    }
}
