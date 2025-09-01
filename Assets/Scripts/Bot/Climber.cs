using UnityEngine;

public class Climber
{
    private const float OffsetOriginLowerRay = 0.3f;
    private const float StepHeight = 0.3f;
    private const float StepForce = 0.5f;
    private const float RayDistance = 0.5f;

    public Vector3 GetStepOffset(Vector3 currentPosition, Vector3 moveDirection)
    {
        Vector3 originLowerRay = currentPosition + Vector3.down * OffsetOriginLowerRay;

        if (Physics.Raycast(originLowerRay, moveDirection, RayDistance))
        {
            Vector3 originUpperRay = currentPosition + Vector3.up * StepHeight;

            if (Physics.Raycast(originUpperRay, moveDirection, RayDistance) == false)
            {
                return Vector3.up * StepForce;
            }
        }
        else
        {
          /*  Vector3 downDirection = (moveDirection + Vector3.down).normalized;

            if (Physics.Raycast(originLowerRay, moveDirection, RayDistance) == false &&
                                                                    Physics.Raycast(originLowerRay, Vector3.down, RayDistance))
            {
             //   return Vector3.down * StepForce;
            }*/
        }

        return Vector3.zero;
    }
}