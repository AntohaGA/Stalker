using System;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Rigidbody))]
public class BotStalker : MonoBehaviour
{
    private const float Gravity = -1f;

    [SerializeField] private Transform _playerTransform;
    [SerializeField] private float _followSpeed;
    [SerializeField] private float _stoppingDistance;

    private Rigidbody _rigidbody;
    private Climber _climber;
    private bool _isGrounded;
    private float _gravityForce = Gravity;
    private const float MaxFallSpeed = -5.5f;
    Vector3 _direction;

    enum station
    {
        stop,
        fall,
        move,
        climbeUp
    }

    private station _station;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _climber = new Climber();
    }

    private void FixedUpdate()
    {
        Debug.Log(_station);
        _direction = _playerTransform.position - transform.position;
        _isGrounded = IsGrounded();
        SetStationBot();
        FollowPlayer();
    }

    private void FollowPlayer()
    {
        /* Vector3 direction = _playerTransform.position - transform.position;

         if (direction.magnitude > _stoppingDistance)
         {
             Vector3 moveDirection = direction.normalized;

             if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hitInfo, 1f))
             {
                 Vector3 stepOffset = _climber.GetStepOffset(transform.position, hitInfo.normal);

                 if (stepOffset != Vector3.zero)
                 {
                     _gravityForce = 0;
                     _rigidbody.MovePosition(_rigidbody.position + stepOffset);
                 }
             }
         }*/

        if (_station == station.fall)
        {
            _rigidbody.MovePosition(_rigidbody.position + GetDownVelocity());
        }

        else if (_station == station.move)
        {
            Vector3 moveDirection = _direction.normalized;
            Physics.Raycast(transform.position, Vector3.down, out RaycastHit hitInfo, 1f);
            Vector3 projectedMoveDir = Vector3.ProjectOnPlane(moveDirection, hitInfo.normal).normalized * Time.fixedDeltaTime;
            Vector3 moveVector = projectedMoveDir * _followSpeed;
            _rigidbody.MovePosition(_rigidbody.position + moveVector);
        }

        else if (_station == station.climbeUp)
        {

        }
    }

    private bool IsGrounded()
    {
        float rayDistance = 0.55f;
        float radiusCastSphere = 0.3f;

        return Physics.SphereCast(transform.position, radiusCastSphere, Vector3.down, out RaycastHit hitInfo, rayDistance);
    }

    public Vector3 GetDownVelocity()
    {
        float downVelocity = 0f;

        if (_isGrounded && _rigidbody.linearVelocity.y < 0)
        {
            downVelocity = _gravityForce;
        }
        else
        {
            downVelocity = Mathf.Min(_rigidbody.linearVelocity.y + _gravityForce * Time.fixedDeltaTime, 0f);
        }

        Vector3 downVelocityVector = new Vector3(0, downVelocity, 0);

        Debug.Log(downVelocityVector);

        return downVelocityVector;
    }

    private void SetStationBot()
    {
        float OffsetOriginLowerRay = 0.4f;
        float StepHeight = 0.3f;
        float RayDistance = 0.3f;

        Vector3 moveDirection = _direction.normalized;
        Vector3 horizontalDirection = new Vector3(moveDirection.x, 0f, moveDirection.z).normalized;
        Vector3 originLowerRay = _rigidbody.transform.position + Vector3.down * OffsetOriginLowerRay;
        Vector3 originUpperRay = _rigidbody.transform.position + Vector3.up * StepHeight;

        if (_isGrounded == false)
        {
            _station = station.fall;
        }
        else
        {
            if (_direction.magnitude > _stoppingDistance)
            {
                Debug.DrawLine(originLowerRay, originLowerRay + horizontalDirection * RayDistance, Color.red);

                if (Physics.Raycast(originLowerRay, horizontalDirection, out RaycastHit groundHit, RayDistance))
                {
                    float groundAngle = Vector3.Angle(groundHit.normal, Vector3.up);
                    Debug.Log(groundAngle);

                    if(groundAngle > 5)
                    {
                        _gravityForce = 0;
                    }
                    else
                    {
                        _gravityForce = Gravity;
                    }

                    if (groundAngle < 40f)
                    {
                        _station = station.move;
                    }
                    else

                    if (Physics.Raycast(originUpperRay, horizontalDirection, RayDistance) == false)
                    {
                        _station = station.climbeUp;
                    }
                }
                else
                {
                    _station = station.move;
                }
            }

            else
            {
                _station = station.stop;
            }
        }
    }
    private void OnDrawGizmos()
    {
        //  Gizmos.DrawSphere(transform.position - new Vector3(0, 0.3f, 0), 0.3f);
    }
}