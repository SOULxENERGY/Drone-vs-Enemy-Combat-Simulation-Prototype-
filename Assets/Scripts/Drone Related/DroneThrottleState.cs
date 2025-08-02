using System;
using UnityEngine;

[System.Serializable]
public class DroneThrottleState : FsmBaseState<Drone>
{
    public override void EnterState(Drone context)
    {
        this.context = context;
        context.transform.rotation = Quaternion.identity;
    }

    public override void FixedUpdateState(float fixedDeltaTime, Drone context)
    {
        foreach (Rotor rotor in context.AllRotors)
        {
            if (context.AscendCommand)
                rotor.currentSpeed = Mathf.Min(rotor.currentSpeed + context.RotorAccleration * fixedDeltaTime, context.MaxRotorSpeed);
            else if (context.DescendCommand)
                rotor.currentSpeed = Mathf.Max(rotor.currentSpeed - context.RotorAccleration * fixedDeltaTime, 10);
            else
            {
                
                    Vector3 lvelo = context.DroneRigidBody.linearVelocity;
                    if (lvelo.y > 0.05)
                    {
                    
                        rotor.currentSpeed = Mathf.Max(rotor.currentSpeed - context.RotorAccleration  * fixedDeltaTime, 10);
                    }
                    else if (lvelo.y < -0.05)
                    {
                       
                        rotor.currentSpeed = Mathf.Min(rotor.currentSpeed + context.RotorAccleration  * fixedDeltaTime, context.MaxRotorSpeed);
                    }
               
                
                   
                
               
            }
                




            float thrustMagnitude = context.RotorThrustConst * rotor.currentSpeed;
            Vector3 thrustForce = context.transform.up * thrustMagnitude;


            Vector3 roundedPosition = rotor.position.position;
            roundedPosition.x = (float)Math.Round(roundedPosition.x, 3);
            roundedPosition.y = (float)Math.Round(roundedPosition.y, 3);
            roundedPosition.z = (float)Math.Round(roundedPosition.z, 3);

            context.DroneRigidBody.AddForceAtPosition(thrustForce, roundedPosition, ForceMode.Force);
        }
    }

    public override void LeaveState(Drone context)
    {
       
    }

    public override void UpdateState(float deltaTime, Drone context)
    {
        foreach (Rotor rotor in context.AllRotors)
        {

            float speed = rotor.currentSpeed;
            Transform visual = rotor.visual;
            visual.Rotate(new Vector3(0, 0, speed * deltaTime*2));
        }

        context.transform.GetComponent<AudioSource>().volume = context.AllRotors[0].currentSpeed/context.MaxRotorSpeed;
    }
}
