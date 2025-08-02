using UnityEngine;
[System.Serializable]
public class DroneYawingState:FsmBaseState<Drone>

{

   
    [SerializeField] private float yawSpeed = 3f;
    private float mouseDeltaX = 0;
    public override void EnterState(Drone context)
    {

    }

    public override void FixedUpdateState(float fixedDeltaTime, Drone context)
    {

        // Apply delta rotation
       // Quaternion deltaYaw = Quaternion.AngleAxis(mouseDeltaX * yawSpeed, context.transform.up);

        // Multiply it with the current rotation
        context.transform.Rotate(context.transform.up, mouseDeltaX * yawSpeed,Space.World);

        // Reset delta
        mouseDeltaX = 0;
    }

    public override void LeaveState(Drone context)
    {

    }

    public override void UpdateState(float deltaTime, Drone context)
    {
       mouseDeltaX += context.PlayerInput.actions["Look"].ReadValue<Vector2>().x;
        
    }
}
