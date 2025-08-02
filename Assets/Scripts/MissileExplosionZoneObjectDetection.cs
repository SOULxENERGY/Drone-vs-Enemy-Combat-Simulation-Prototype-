using System.Collections.Generic;
using UnityEngine;

public class MissileExplosionZoneObjectDetection : MonoBehaviour
{
    public List<Transform> allDetectedDamageableObjects = new List<Transform>();

    private void OnTriggerEnter(Collider other)
    {
        if(other.transform.tag=="Enemy" || other.transform.tag == "Target")
        {
            allDetectedDamageableObjects.Add(other.transform);
        }
        
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.transform.tag == "Enemy" || other.transform.tag == "Target")
        {
            if (allDetectedDamageableObjects.Contains(other.transform))
            {
                allDetectedDamageableObjects.Remove(other.transform);
            }
        }
        
    }
}
