using UnityEngine;

public class Climber
{
    private const float OffsetOriginLowerRay = 0.4f;
    private const float StepHeight = 0.3f;
    private const float StepForce = 0.3f;
    private const float RayDistance = 0.3f;

    public Vector3 GetStepOffset(Vector3 currentPosition, Vector3 moveDirection)
    {
        Vector3 originLowerRay = currentPosition + Vector3.down * OffsetOriginLowerRay;

        Debug.DrawLine(originLowerRay, originLowerRay + moveDirection * RayDistance, Color.yellow);

        if (Physics.Raycast(originLowerRay, moveDirection, RayDistance))
        {
            Vector3 originUpperRay = currentPosition + Vector3.up * StepHeight;

            if (Physics.Raycast(originUpperRay, moveDirection, RayDistance) == false)
            {
                return Vector3.up * StepForce * Time.deltaTime;
            }
        }
        else
        {

        }
        /*
        else if (Physics.Raycast(originLowerRay, Vector3.down, RayDistance) == false)
        {
            Debug.Log("вниз нет");

            if (Physics.Raycast(originLowerRay, moveDirection, RayDistance) == false)
            {
                Debug.Log("вперед нет");

                return Vector3.down * StepForce + moveDirection;
            }
        }*/

        return Vector3.zero;
    }
}