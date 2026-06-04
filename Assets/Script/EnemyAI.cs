using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [Header("移動設定")]
    public float wanderRadius = 10f;        // ★ 広範囲 Wander
    public float turnWaitDuration = 0.3f;   // ★ 方向転換の待ち時間
    public float chaseSpeed = 4f;           // ★ Inspector で速度調整
    public float wanderSpeed = 2f;

    [Header("ターゲット")]
    public Transform target;
    //public PlayerStatusMG status;

    private NavMeshAgent agent;
    private Vector3 wanderPoint;

    private float turnWaitTimer = 0f;

    private enum State { Wander, Chase }
    private State state = State.Wander;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = true;

        SetNewWanderPoint();
    }

    private void Update()
    {
        if (!agent.isOnNavMesh) return;

        // 状態切り替え
/*        if (status.GetFlag(3))
        {
            state = State.Chase;
            agent.speed = chaseSpeed;
        }
        else
        {*/
            if (state == State.Chase)
            {
                state = State.Wander;
                SetNewWanderPoint();
            }
            agent.speed = wanderSpeed;
        //}

        if (state == State.Wander)
            Wander();
        else
            Chase();
    }

    void Wander()
    {
        // 目的地に近づいたら次の wanderPoint を設定
        if (!agent.pathPending && agent.remainingDistance < 1f)
        {
            SetNewWanderPoint();
            turnWaitTimer = 0f; // ★ 方向転換の待ち時間リセット
        }

        // ★ 方向転換の待ち時間
        if (turnWaitTimer < turnWaitDuration)
        {
            turnWaitTimer += Time.deltaTime;
            agent.isStopped = true;
            return;
        }

        agent.isStopped = false;
    }

    void Chase()
    {
        agent.SetDestination(target.position);
    }

    void SetNewWanderPoint()
    {
        Vector3 randomDir = Random.insideUnitSphere * wanderRadius;
        randomDir += transform.position;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomDir, out hit, wanderRadius, NavMesh.AllAreas))
        {
            wanderPoint = hit.position;
            agent.SetDestination(wanderPoint);
        }
    }
}
