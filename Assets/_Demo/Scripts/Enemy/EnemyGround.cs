using System.Collections;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class EnemyGround : BaseEnemy
{
    protected float lastJump;
    protected RaycastHit2D[] hits = new RaycastHit2D[1];

    protected override void Start()
    {
        base.Start();
        StartCoroutine(CheckObstacle());
    }

    protected override void Update()
    {
        if (isFreezze || globalFreezze)
            return;

        base.Update();

        if (targetInAttackRange)
        {
            facingSign = Mathf.Sign(target.position.x - transform.position.x);

            if (canShoot || targetInMeleeAttackRange)
                Attack();
        }

        AimToTarget();
        UpdateDirection(facingSign < 0f);
    }

    protected virtual void FixedUpdate()
    {
        if (isFreezze || globalFreezze)
            return;

        if (targetInAttackRange)
        {
            if (!canShoot && distanceToTarget > meleeAttackRange)
            {
                Move();
            }
        }
        else
        {
            Move();
        }
    }

    public override void Move(float inputValue = 0)
    {
        PlayAnimation(animMove, true);

        if (Mathf.Abs(rigid.linearVelocity.x) > stats.moveSpeed)
        {
            var v = rigid.linearVelocity;
            v.x = Mathf.Sign(v.x) * stats.moveSpeed;
            rigid.linearVelocity = v;
        }
        else
        {
            rigid.AddForce(Vector2.right * facingSign * stats.moveForce, ForceMode2D.Impulse);
        }
    }
    protected virtual IEnumerator CheckObstacle()
    {
        while (!isDead)
        {
            yield return Yielder.Get(0.2f);

            bool obs = Physics2D.Linecast(centerPoint.position, centerPoint.position + Vector3.right * facingSign, layerMaskCheckObstacle).collider != null;

            if (obs)
            {
                var v = rigid.linearVelocity;
                v.x = 0f;
                rigid.linearVelocity = v;
                facingSign *= -1f;
            }
        }
    }
}
