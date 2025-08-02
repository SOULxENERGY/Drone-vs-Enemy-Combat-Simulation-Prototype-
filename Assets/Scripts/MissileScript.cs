using System.Collections.Generic;
using UnityEngine;

public class MissileScript : MonoBehaviour
{
    [SerializeField] private float destroyDelay = 2f; // Time after hitting the ground before destruction
    private bool hasHit = false;
    private ParticleSystem explosion;
    public MissileExplosionZoneObjectDetection missileExplosionZoneObjectDetection;
    private void Start()
    {
        explosion = GameObject.Find("Vfx Explosion ").GetComponent<ParticleSystem>();
    }

    private void OnCollisionEnter(Collision collision)
    {
         List<Transform> alldetectedObjects= missileExplosionZoneObjectDetection.allDetectedDamageableObjects;
        foreach(Transform obj in  alldetectedObjects)
        {
           
            obj.GetComponent<HealthManagement>()?.Damage(100f);
        }
        explosion.transform.position = collision.GetContact(0).point;

        transform.forward = collision.GetContact(0).normal;
        explosion.Play();
        explosion.transform.GetComponent<AudioSource>()?.Play();

            hasHit = true;
            Destroy(gameObject, destroyDelay); // Destroy after delay
        
    }
}
