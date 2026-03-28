using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMover : MonoBehaviour
{
    [SerializeField] private float _speed;

    private CharacterController _playerController;
    private PlayerInput _inputHandler;
    private PlayerPhysics _physicsHandler;

    private void Awake()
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
        moveInput *= _speed * Time.fixedDeltaTime;
        _playerController.Move(moveInput + _physicsHandler.GetDownVelocity());
    }
}