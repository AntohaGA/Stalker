using UnityEngine;

public class Climber
{
    private const float OffsetOriginLowerRay = 0.3f;
    private const float StepHeight = 0.3f;
    private const float StepForce = 3f;
    private const float RayDistance = OffsetOriginLowerRay;

    public Vector3 GetStepOffset(Vector3 currentPosition, Vector3 moveDirection)
    {
        if (Physics.Raycast(currentPosition + Vector3.down * OffsetOriginLowerRay, moveDirection, RayDistance))
        {
            Vector3 upperRay = currentPosition + Vector3.up * StepHeight;

            if (Physics.Raycast(upperRay, moveDirection, RayDistance) == false)
            {
                return Vector3.up * StepForce;
            }
        }

        return Vector3.zero;
    }
}