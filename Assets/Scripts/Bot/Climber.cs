using UnityEngine;

public class Climber
{
    private const float OffsetOriginLowerRay = 0.3f;
    private const float StepHeight = 0.3f;
    private const float StepForceUp = 0.2f;
    private const float StepForceDown = -0.2f;
    private const float RayDistance = OffsetOriginLowerRay;

    public Vector3 GetStepOffset(Vector3 currentPosition, Vector3 moveDirection)
    {
        Vector3 lowerRayOrigin = currentPosition + Vector3.down * OffsetOriginLowerRay;

        if (Physics.Raycast(lowerRayOrigin, moveDirection, RayDistance))
        {
            Vector3 upperRayOrigin = currentPosition + Vector3.up * StepHeight;

            if (!Physics.Raycast(upperRayOrigin, moveDirection, RayDistance))
            {
                return Vector3.up * StepForceUp;
            }
        }
        else
        {
            Vector3 downRayOrigin = currentPosition + Vector3.down * (OffsetOriginLowerRay + 0.1f);
            Vector3 downDirection = (moveDirection + Vector3.down).normalized;

            if (!Physics.Raycast(downRayOrigin, moveDirection, RayDistance) &&
                Physics.Raycast(downRayOrigin, Vector3.down, RayDistance + 0.2f))
            {
                return Vector3.up * StepForceDown;
            }
        }

        return Vector3.zero;
    }
}