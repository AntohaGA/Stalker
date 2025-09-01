using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BotStalker : MonoBehaviour
{
    [SerializeField] private Transform _playerTransform;
    [SerializeField] private float _followSpeed;
    [SerializeField] private float _stoppingDistance;

    private Rigidbody _rigidbody;
    private Climber _climber;
    private bool _isGrounded;
    private float _gravityForce = 10f;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _climber = new Climber();
    }

    private void FixedUpdate()
    {
        FollowPlayer();
        _isGrounded = IsGrounded();
    }

    private void FollowPlayer()
    {
        Vector3 direction = _playerTransform.position - transform.position;

        if (direction.magnitude > _stoppingDistance && _isGrounded)
        {
            Vector3 moveDirection = direction.normalized;
            Vector3 stepOffset = _climber.GetStepOffset(transform.position, moveDirection);

            if (Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, out RaycastHit hitInfo, 1f))
            {
                Vector3 groundNormal = hitInfo.normal;
                Vector3 projectedMoveDir = Vector3.ProjectOnPlane(moveDirection, groundNormal).normalized;

                Vector3 moveVector = projectedMoveDir * _followSpeed * Time.fixedDeltaTime + stepOffset;

                _rigidbody.MovePosition(_rigidbody.position + moveVector);

                Debug.DrawLine(_rigidbody.position, _rigidbody.position + moveVector * 10, Color.red);
            }
        }
        else
        {
            _rigidbody.linearVelocity = Vector3.down * _gravityForce;
        }
    }

    private bool IsGrounded()
    {
        float rayDistance = 1f;

        return Physics.Raycast(transform.position, Vector3.down, rayDistance);
    }
}