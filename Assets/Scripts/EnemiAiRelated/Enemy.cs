using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agent;
    public NavMeshAgent NavAgent => agent;

    private FSM<Enemy> fsmEngine = new FSM<Enemy>();
    public FSM<Enemy> FsmEngine => fsmEngine;

    public EnemyPatrolState enemyPatrolState = new EnemyPatrolState();
    public EnemyShootingState enemyShootingState = new EnemyShootingState();
    public Animator enemyAnimator;

    void Start()
    {
        FsmEngine.ChangeState(enemyPatrolState,this);
    }

    // Update is called once per frame
    void Update()
    {
        FsmEngine.Update(Time.deltaTime, this);
    }

    private void FixedUpdate()
    {
        FsmEngine.FixedUpdate(Time.fixedDeltaTime,this);
    }
}
