using UnityEngine;
using System;
using System.Threading.Tasks;

[System.Serializable]
public class EnemyShootingState : FsmBaseState<Enemy>
{
    private bool isShooting = false;
    [SerializeField] private float shootDelay = 1.0f; // seconds between shots
    [SerializeField] private Transform bulletPrefab;
    [SerializeField] private Transform bulletSpawnPos;

    public override void EnterState(Enemy context)
    {
        this.context = context;
        context.NavAgent.isStopped = true;
        context.enemyAnimator.SetBool("run", false);
    }

    public override void FixedUpdateState(float fixedDeltaTime, Enemy context)
    {
    }

    public override void LeaveState(Enemy context)
    {
        isShooting = false; // stop shooting when leaving state
    }

    public override void UpdateState(float deltaTime, Enemy context)
    {

        
        if (!DroneDetectionSphere.singleton.IsDroneDetected)
        {
            context.FsmEngine.ChangeState(context.enemyPatrolState, context);
            return;
        }

        Vector3 detectedDronePos = DroneDetectionSphere.singleton.DetectedDrone.position;
        Vector3 lookDirection = (new Vector3(detectedDronePos.x, context.transform.position.y, detectedDronePos.z) - context.transform.position).normalized;

        if (lookDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
            context.transform.rotation = Quaternion.Slerp(context.transform.rotation, targetRotation, deltaTime * 5f); // 5f = rotation speed
        }



        if (!isShooting)
        {
            ShootAsync();
        }
    }

    private async void ShootAsync()
    {
        isShooting = true;
        context.enemyAnimator.Play("Shoot");
        DroneDetectionSphere.singleton.DetectedDrone?.GetComponent<HealthManagement>()?.Damage(10f);
        GameObject newBullet = GameObject.Instantiate(bulletPrefab.gameObject);
        newBullet.transform.position = bulletSpawnPos.position;
        newBullet.transform.rotation = bulletSpawnPos.rotation;
        newBullet.GetComponent<BulletScript>().target = DroneDetectionSphere.singleton.DetectedDrone.transform;


        context.GetComponent<AudioSource>()?.Play();

        // Delay before next shot
        await Task.Delay(TimeSpan.FromSeconds(shootDelay));

        isShooting = false;
    }
}
