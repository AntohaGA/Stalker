using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BotStalker : MonoBehaviour
{
    [SerializeField] private Transform _playerTransform;
    [SerializeField] private float _followSpeed = 3f;
    [SerializeField] private float _stoppingDistance = 3f;

    private Rigidbody _rigidbody;
    private Climber _climber;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _climber = new Climber();
    }

    private void FixedUpdate()
    {
        FollowPlayer();
    }

    private void FollowPlayer()
    {
        Vector3 direction = _playerTransform.position - transform.position;
        direction.y = 0;
        float distance = direction.magnitude;

        if (distance > _stoppingDistance)
        {
            Vector3 moveDirection = direction.normalized;
            Vector3 stepOffset = _climber.GetStepOffset(transform.position, moveDirection);
            _rigidbody.MovePosition(_rigidbody.position + (moveDirection + stepOffset) * _followSpeed * Time.fixedDeltaTime);
        }
        else
        {
            _rigidbody.linearVelocity = Vector3.zero;
        }
    }
}