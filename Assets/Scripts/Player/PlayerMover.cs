using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMover : MonoBehaviour
{
    [SerializeField] private float _speed = 6.0f;

    private CharacterController _playerController;
    private PlayerInput _inputHandler;
    private PlayerPhysics _physicsHandler;

    void Start()
    {
        _playerController = GetComponent<CharacterController>();
        _inputHandler = new PlayerInput();
        _physicsHandler = new PlayerPhysics(_playerController);
    }

    private void Update()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        Vector3 moveInput = _inputHandler.GetMoveInput();
        moveInput *= _speed * Time.deltaTime;
        _playerController.Move(moveInput + _physicsHandler.GetDownVelocity() * Time.deltaTime * Vector3.up);
    }
}
