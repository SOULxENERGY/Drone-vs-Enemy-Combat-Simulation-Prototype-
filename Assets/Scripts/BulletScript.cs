using UnityEngine;

public class BulletScript : MonoBehaviour
{
   [HideInInspector] public Transform target;
    private Vector3 targetPos;
    private Vector3 currentVelo;
    private float smoothTime = 0.08f;
    private float destroyDistance = 0.1f; // Distance threshold to destroy the bullet

    void Start()
    {
        if (target != null)
        {
            targetPos = target.position;
        }
    }

    void Update()
    {
        if (target)
        {
            transform.LookAt(target.position);
            transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref currentVelo, smoothTime);

            // Check if bullet has reached the target
            if (Vector3.Distance(transform.position, targetPos) <= destroyDistance)
            {
                Destroy(gameObject);
            }
        }
        else
        {
            Debug.Log("No target");
            Destroy(gameObject); // Optional: destroy bullet if target is gone
        }
    }
}
