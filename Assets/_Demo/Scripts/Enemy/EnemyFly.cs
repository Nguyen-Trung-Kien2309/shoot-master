using Pathfinding;
using System.Collections;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class EnemyFly : BaseEnemy
{
    public bool randomMoveBehaviour;
    public AIMoveBehaviour moveBehaviour = AIMoveBehaviour.PartrolRandom;

    private Seeker seeker;
    private Path path;
    private int currentWayPoint;
    private float nextWayPointDistance = 0.2f;

    protected override void Start()
    {
        base.Start();

        seeker = GetComponent<Seeker>();

        if (randomMoveBehaviour)
            moveBehaviour = Random.Range(0, 10) < 5 ? AIMoveBehaviour.Chasing : AIMoveBehaviour.PartrolRandom;

        if (moveBehaviour == AIMoveBehaviour.Chasing)
        {
            if (seeker != null && target != null)
                StartCoroutine(SeekToTarget());
        }
        else
        {
            CreateRandomPath();
        }
    }

    protected override void Update()
    {
        if (isFreezze || globalFreezze)
            return;

        base.Update();

        if (targetInAttackRange)
        {
            facingSign = Mathf.Sign(target.position.x - transform.position.x);
            Attack();
        }

        if (!isAttacking)
        {
            Move();
        }

        UpdateDirection(facingSign < 0f);
    }

    public override void Move(float inputValue = 0)
    {
        PlayAnimation(animMove, true);

        if (path == null)
            return;

        if (currentWayPoint >= path.vectorPath.Count)
        {
            if (moveBehaviour == AIMoveBehaviour.PartrolRandom)
                CreateRandomPath();

            return;
        }

        Vector3 dir = (path.vectorPath[currentWayPoint] - transform.position).normalized;
        transform.Translate(dir * stats.moveSpeed * Time.deltaTime);

        float sup = path.vectorPath[currentWayPoint].x - transform.position.x;

        if (Mathf.Abs(sup) > 0.002f)
        {
            facingSign = Mathf.Sign(sup);
        }

        float distance = Vector2.Distance(transform.position, path.vectorPath[currentWayPoint]);

        if (distance < nextWayPointDistance)
            currentWayPoint++;
    }

    private void OnPathComplete(Path p)
    {
        if (!p.error)
        {
            path = p;
            currentWayPoint = 0;
        }
    }

    private void CreateRandomPath()
    {
        currentWayPoint = 0;
        RandomPath rdPath = RandomPath.Construct(transform.position, 10);
        seeker.StartPath(rdPath, OnPathComplete);
    }

    private IEnumerator SeekToTarget()
    {
        while (!isDead)
        {
            seeker.StartPath(transform.position, target.position, OnPathComplete);
            yield return Yielder.Get(0.5f);
        }
    }
}