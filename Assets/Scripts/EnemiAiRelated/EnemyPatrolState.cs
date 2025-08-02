using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class EnemyPatrolState : FsmBaseState<Enemy>
{
    [SerializeField] private List<Transform> waypoints;
    [SerializeField] private float waypointReachThreshold = 0.5f;

    private int currentWaypointIndex = 0;

    public override void EnterState(Enemy context)
    {
        if (waypoints == null || waypoints.Count == 0)
        {
            Debug.LogWarning("No waypoints assigned for EnemyPatrolState.");
            return;
        }

        currentWaypointIndex = 0;
        context.NavAgent.isStopped = false;
        context.NavAgent.SetDestination(waypoints[currentWaypointIndex].position);
    }

    public override void UpdateState(float deltaTime, Enemy context)
    {
        if (context.NavAgent.velocity.magnitude > 0.005)
        {
            
            if (!context.enemyAnimator.GetBool("run"))
            {
                context.enemyAnimator.SetBool("run", true);
            }
            
        }
        if (waypoints == null || waypoints.Count == 0) return;

        // Check if enemy reached the waypoint
        if (!context.NavAgent.pathPending && context.NavAgent.remainingDistance <= waypointReachThreshold)
        {
            GoToNextWaypoint(context);
        }

        if (DroneDetectionSphere.singleton.IsDroneDetected)
        {
            context.FsmEngine.ChangeState(context.enemyShootingState,context);
        }


    }

    private void GoToNextWaypoint(Enemy context)
    {
        currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Count;
        context.NavAgent.SetDestination(waypoints[currentWaypointIndex].position);
    }

    public override void FixedUpdateState(float fixedDeltaTime, Enemy context)
    {
        // Not required for patrol movement (NavMesh handles movement)
    }

    public override void LeaveState(Enemy context)
    {
        context.NavAgent.isStopped = true;
    }
}
