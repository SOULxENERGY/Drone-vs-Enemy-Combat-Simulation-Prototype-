using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class Drone : MonoBehaviour
{

    public enum Rotors
    {
        FrontRotorLeft,
        FrontRotorRight,
        BackRotorLeft,
        BackRotorRight

    }

    [SerializeField] private PlayerInput playerInput;
    public PlayerInput PlayerInput => playerInput;
 
    [SerializeField] private Rigidbody droneRigidbody;
    public Rigidbody DroneRigidBody => droneRigidbody;
    [SerializeField] private List<Rotor> allRotors = new List<Rotor>();
    public List<Rotor> AllRotors => allRotors;
    [SerializeField] private float rotorAccleration = 226.3f;
    public float RotorAccleration => rotorAccleration;
    [SerializeField] private float maxRotorSpeed = 665.6f;
    public float MaxRotorSpeed => maxRotorSpeed;
    
    private bool ascendCommand = false;
    public bool AscendCommand => ascendCommand;

    private bool descendCommand = false;

    public bool DescendCommand => descendCommand;
    
    [SerializeField] private float rotorThrustConst = 0.005f;
    public float RotorThrustConst => rotorThrustConst;

    private FSM<Drone> fsmEngine = new FSM<Drone>();
    public FSM<Drone> FsmEngine => fsmEngine;
   [SerializeField] private DroneThrottleState droneThrottleState = new DroneThrottleState();
    public DroneThrottleState DroneThrottleState => droneThrottleState;

   [SerializeField] private DroneRollingState droneRollingState = new DroneRollingState();
    public DroneRollingState DroneRollingState => droneRollingState;

    [SerializeField] private DronePitchingState dronePitchingState = new DronePitchingState();
    public DronePitchingState DronePitchingState => dronePitchingState;

    [SerializeField] private DroneYawingState droneYawingState = new DroneYawingState();
    public DroneYawingState DroneYawingState => droneYawingState;

    [SerializeField] private DroneShootingState droneShootingState = new DroneShootingState();
    public DroneShootingState DroneShootingState => droneShootingState;

  

















    void Start()
    {
    
        VariableInitializationAndErrorDetectionProcess();
        FsmEngine.MultiStateEnabled = true;

        FsmEngine.AddState(DroneThrottleState,this);

        FsmEngine.AddState(DroneYawingState, this);
        FsmEngine.AddState(DroneRollingState, this);
        FsmEngine.AddState(DronePitchingState, this);
        FsmEngine.AddState(DroneShootingState, this);
       

        
    }

    private void Update()
    {
        FsmEngine.Update(Time.deltaTime,this);
       

        HandleAscendDescendInput();

        

      



    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        FsmEngine.FixedUpdate(Time.fixedDeltaTime, this);

       
       

        


    }

    private void HandleAscendDescendInput()
    {
        InputActionPhase ascendingPhase = playerInput.actions["Ascend"].phase;
        if (ascendingPhase == InputActionPhase.Performed)
        {
            ascendCommand = true;
        }
        else
        {
            ascendCommand = false;
        }

        InputActionPhase descendingPhase = playerInput.actions["Descend"].phase;
        if (descendingPhase == InputActionPhase.Performed)
        {
            descendCommand = true;
        }
        else
        {
            descendCommand = false;
        }
    }

  

    private void VariableInitializationAndErrorDetectionProcess()
    {
        if (!GetComponent<Rigidbody>())
        {
            Debug.LogError("rigidbody not assigned from inspector");
        }


        if (allRotors.Count < 4)
        {
            Debug.LogError("all rotors not assigned");
        }else if (allRotors.Count > 4)
        {
            Debug.LogError(" more than 4 rotors , impossible");
        }
        else
        {
            foreach(Rotor rotor in allRotors)
            {
                if (rotor.position == null)
                {
                    Debug.LogError("rotor position not assigned");
                }

                if(rotor.visual == null)
                {
                    Debug.LogError("rotor visual not assigned");
                }
            }
        }
    }

    
}

[System.Serializable]
public class Rotor
{

    public Drone.Rotors rotorId;
    public Transform position;
    public Transform visual;
    public float currentSpeed=0f;

}