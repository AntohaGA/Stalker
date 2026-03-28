using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class NewPlayer : MonoBehaviour
{
    [SerializeField] private float _speed = 10f;

    private Rigidbody _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        float dirX = Input.GetAxis("Horizontal");
        float dirZ = Input.GetAxis("Vertical");
        _rigidbody.linearVelocity = new Vector3(dirX, 0, dirZ) * _speed *Time.fixedDeltaTime;
    }
}
