using UnityEngine;

public class PlayerPhysics
{
    private const float MaxFallSpeed = -2f;
    private const float DownForce = -0.1f;
    private const float Gravity = -5f;

    private CharacterController characterController;
    private float _downVelocity;

    public PlayerPhysics(CharacterController controller)
    {
        characterController = controller;
    }

    public Vector3 GetDownVelocity()
    {
        if (characterController.isGrounded && _downVelocity < 0)
        {
            _downVelocity = DownForce;
        }
        else
        {
            _downVelocity += Gravity * Time.deltaTime;

            if (_downVelocity < MaxFallSpeed)
                _downVelocity = MaxFallSpeed;
        }

        return Vector3.up * _downVelocity;
    }
}