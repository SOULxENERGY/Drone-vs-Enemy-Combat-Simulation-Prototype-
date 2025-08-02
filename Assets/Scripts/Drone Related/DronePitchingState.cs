using UnityEngine;

[System.Serializable]
public class DronePitchingState:FsmBaseState<Drone>
{

    [SerializeField] private float maxPitchingAngle = 10f;
    [SerializeField] private float pitchingSpeed = 3f;
    private float HorizontalInput = 0;
    private float currentPitchAngle = 0;
    public override void EnterState(Drone context)
    {

    }

    public override void FixedUpdateState(float fixedDeltaTime, Drone context)
    {
        if (Mathf.Abs(HorizontalInput) > 0.005)
        {
            float delta = -pitchingSpeed * HorizontalInput * fixedDeltaTime;
            currentPitchAngle = Vector3.SignedAngle(context.transform.right, Vector3.ProjectOnPlane(context.transform.right, Vector3.up), context.transform.forward);
            if (Mathf.Abs(currentPitchAngle) < maxPitchingAngle)
            {

                context.transform.Rotate(context.transform.forward, delta, Space.World);
            }
            else
            {

                if (Mathf.Sign(delta) * Mathf.Sign(currentPitchAngle) > 0)
                {
                    context.transform.Rotate(context.transform.forward, delta, Space.World);
                }
            }
        }
        else
        {
            currentPitchAngle = Vector3.SignedAngle(context.transform.right, Vector3.ProjectOnPlane(context.transform.right, Vector3.up), context.transform.forward);
           Quaternion targetStabilizationRot = Quaternion.Euler(context.transform.eulerAngles.x, context.transform.eulerAngles.y, currentPitchAngle);
            context.transform.rotation = Quaternion.Slerp(context.transform.rotation, targetStabilizationRot, fixedDeltaTime );
        }
         
       
        
        
    }

    public override void LeaveState(Drone context)
    {

    }

    public override void UpdateState(float deltaTime, Drone context)
    {
       HorizontalInput = context.PlayerInput.actions["Move"].ReadValue<Vector2>().x;
    }
}
