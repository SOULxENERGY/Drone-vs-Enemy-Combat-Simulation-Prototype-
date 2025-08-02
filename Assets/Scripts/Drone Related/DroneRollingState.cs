using UnityEngine;
using System;


[System.Serializable]
public class DroneRollingState : FsmBaseState<Drone>
{

    [SerializeField] private float maxRollingAngle = 10f;
    [SerializeField] private float rollSpeed = 3f;
    private float verticalInput = 0;
    private float currentRollingAngle = 0f;
    private bool enteredStabilizationphase = false;
    private Quaternion targetStabilizationRot;
    public override void EnterState(Drone context)
    {
        
    }

    public override void FixedUpdateState(float fixedDeltaTime, Drone context)
    {
        if (Mathf.Abs(verticalInput) > 0.005)
        {
            enteredStabilizationphase = false;
            float delta = rollSpeed * verticalInput * fixedDeltaTime;
            currentRollingAngle = Vector3.SignedAngle(context.transform.forward, Vector3.ProjectOnPlane(context.transform.forward, Vector3.up), context.transform.right);

            // Debug.Log(Vector3.Angle(context.transform.forward, Vector3.ProjectOnPlane(context.transform.forward,Vector3.up)));
            if (MathF.Abs(currentRollingAngle) < maxRollingAngle)
            {
                context.transform.Rotate(context.transform.right, delta, Space.World);
            }
            else
            {
                if (MathF.Sign(delta) * Mathf.Sign(currentRollingAngle) > 0)
                {
                    context.transform.Rotate(context.transform.right, delta, Space.World);
                }
            }
        }
        else
        {
            
            currentRollingAngle = Vector3.SignedAngle(context.transform.forward, Vector3.ProjectOnPlane(context.transform.forward, Vector3.up), context.transform.right);
            if (!enteredStabilizationphase)
            {
                enteredStabilizationphase = true;
                
            }
            targetStabilizationRot = Quaternion.Euler(currentRollingAngle, context.transform.eulerAngles.y, context.transform.eulerAngles.z);

            context.transform.rotation = Quaternion.Slerp(context.transform.rotation, targetStabilizationRot,fixedDeltaTime);

        }
        
       
        
    }

    public override void LeaveState(Drone context)
    {
        
    }

    public override void UpdateState(float deltaTime, Drone context)
    {
        verticalInput = context.PlayerInput.actions["Move"].ReadValue<Vector2>().y;
    }
}
