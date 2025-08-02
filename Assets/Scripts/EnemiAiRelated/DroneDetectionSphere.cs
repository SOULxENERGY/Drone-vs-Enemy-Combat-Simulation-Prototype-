using UnityEngine;

public class DroneDetectionSphere : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private bool isDroneDetected = false;
    public bool IsDroneDetected => isDroneDetected;

    private Transform detectedDrone = null;
    public Transform DetectedDrone => detectedDrone;

    public static DroneDetectionSphere singleton;

    private void Awake()
    {
        singleton = this;
    }
    
    private void OnTriggerEnter(Collider other)
    {
        isDroneDetected = true;
        detectedDrone = other.transform;
    }

    private void OnTriggerExit(Collider other)
    {
        isDroneDetected = false;
        detectedDrone = null;
    }
}
