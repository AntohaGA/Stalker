using UnityEngine;

public class PlayerPhysics
{
    private const float DownForce = -3f;
    private const float Gravity = -9.81f;

    private CharacterController characterController;
    private float _downVelocity;

    public PlayerPhysics(CharacterController controller)
    {
        characterController = controller;
    }

    public float GetDownVelocity()
    {
        _downVelocity += Gravity * Time.deltaTime;

        if (characterController.isGrounded && _downVelocity < 0)
        {
            _downVelocity = DownForce;
        }

        return _downVelocity;
    }
}
