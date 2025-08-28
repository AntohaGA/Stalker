using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BotStalker : MonoBehaviour
{
    [SerializeField] private Transform _playerTransform;
    [SerializeField] private float _followSpeed;
    [SerializeField] private float _stoppingDistance;

    private Rigidbody _rigidbody;
    private Climber _climber;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _climber = new Climber();
    }

    private void Update()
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

            // Получаем нормаль поверхности под ботом
            Ray ray = new Ray(transform.position, Vector3.down);

            if (Physics.Raycast(ray, out RaycastHit hitInfo, 1f))
            {
                Vector3 groundNormal = hitInfo.normal;

                // Проецируем движение на плоскость поверхности, чтобы учитывать наклон
                Vector3 projectedMoveDir = Vector3.ProjectOnPlane(moveDirection, groundNormal).normalized;

                Vector3 moveVector = (projectedMoveDir + stepOffset).normalized * _followSpeed * Time.deltaTime;
                _rigidbody.MovePosition(_rigidbody.position + moveVector);

                Debug.DrawLine(_rigidbody.position, _rigidbody.position + moveVector * 5, Color.red);
            }
            else
            {
                // Если поверхность не найдена, двигаемся просто вперед
                Vector3 moveVector = (moveDirection + stepOffset).normalized * _followSpeed * Time.deltaTime;
                _rigidbody.MovePosition(_rigidbody.position + moveVector);

                Debug.DrawLine(_rigidbody.position, _rigidbody.position + moveVector * 5, Color.yellow);
            }
        }
        else
        {
            _rigidbody.linearVelocity = Vector3.zero;
        }
    }
}