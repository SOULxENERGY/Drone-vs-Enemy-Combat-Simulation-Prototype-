using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
public class DroneShootingState : FsmBaseState<Drone>
{
    [SerializeField] private Transform missilePrefab;
    [SerializeField] private Transform missilePrefabSpawnPositionTransform;
    [SerializeField] private float missileForce = 500f;
    [SerializeField] private float shootDelay = 0.5f; // Delay between two shots

    private bool canShoot = true;

    public override void EnterState(Drone context)
    {
        // Subscribe to shoot input
        this.context = context;
        context.PlayerInput.actions["Jump"].performed += Shoot;
    }

    private async void Shoot(InputAction.CallbackContext ctx)
    {
        if (!canShoot) return;

        canShoot = false;

        // Instantiate missile
        Transform missile = UnityEngine.Object.Instantiate(missilePrefab);
        missile.transform.position = missilePrefabSpawnPositionTransform.position;
        missile.transform.rotation = missilePrefabSpawnPositionTransform.rotation;
        missile.transform.localScale = missilePrefabSpawnPositionTransform.lossyScale;


        // Add force to missile rigidbody
        if (missile.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.linearVelocity = context.DroneRigidBody.linearVelocity;
            rb.AddForce(context.transform.forward * missileForce, ForceMode.Impulse);
        }

        // Wait for delay before next shot
        await Task.Delay((int)(shootDelay * 1000));
        canShoot = true;
    }

    public override void FixedUpdateState(float fixedDeltaTime, Drone context)
    {
        // No fixed update logic needed for shooting
    }

    public override void LeaveState(Drone context)
    {
        // Unsubscribe input when leaving state
        context.PlayerInput.actions["Jump"].performed -= Shoot;
    }

    public override void UpdateState(float deltaTime, Drone context)
    {
        // No update logic needed for now
    }
}
