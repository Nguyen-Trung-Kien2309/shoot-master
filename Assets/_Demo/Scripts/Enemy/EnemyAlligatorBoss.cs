using System.Collections;
using Spine;
using Spine.Unity;
using UnityEngine;

public class EnemyAlligatorBoss : EnemyGround
{
    [Header("SHOOT")] public bool shootByBulletHell;

    public BaseEnemyBullet bulletPrefab;
    public ParticleSystem bulletImpactPrefab;
    public Transform shootPoint;
    public UbhShotCtrl shotCtrl;
    public UbhHomingShot baseShot;
    public int numberBulletPershot;

    [SpineAnimation] public string animWalk, animAttackMulti, animAttackMelee;
    public GameObject meleeAttackTrigger;
    public AttackData meleeAttackData;

    private bool isAttackingMelee;
    private float lastMeleeHitObj;

    protected override void Start()
    {
        base.Start();
        EffectController.Instance.RegisterBulletEffect(bulletPrefab.GetType().Name, bulletImpactPrefab);

        bulletPrefab.useByBulletHell = shootByBulletHell;

        if (shootByBulletHell)
        {
            bulletPrefab.attackData.SetStats(stats);
            baseShot.m_bulletPrefab = bulletPrefab.gameObject;
            baseShot.m_bulletSpeed = stats.bulletSpeed;
            baseShot.m_bulletNum = numberBulletPershot;
            baseShot.m_targetTransform = target;
        }
        else
        {
            PoolController.Instance.RegisterEnemyBulletPool(bulletPrefab);
        }
    }

    protected override void Update()
    {
        if (isFreezze || globalFreezze)
            return;

        CheckTargetInAttackRange();

        if (targetInAttackRange)
        {
            if ((isAttacking || targetInMeleeAttackRange) && !isAttackingMelee)
                facingSign = Mathf.Sign(target.position.x - transform.position.x);

            if (canShoot || targetInMeleeAttackRange)
                Attack();
        }

        UpdateDirection(facingSign < 0f);
    }

    protected override void FixedUpdate()
    {
        if (isFreezze || globalFreezze)
            return;

        if (!isAttacking)
        {
            if (targetInMeleeAttackRange)
            {
                if (!isAttackingMelee)
                {
                    // StopMoving(true, false);
                    PlayAnimation(animStand, true);
                }
            }
            else
            {
                Move();
            }
        }
    }

    protected void OnTriggerEnter2D(Collider2D other)
    {
        if (Time.time - lastMeleeHitObj <= 1.5f)
            return;

        var hitObj = other.transform.root.gameObject;

        if (hitObj.CompareTag(StaticValue.TAG_PLAYER))
        {
            lastMeleeHitObj = Time.time;
            meleeAttackTrigger.SetActive(false);

            if (GameController.Instance.player.isVisible == false)
                return;

            EventDispatcher.Instance.PostEvent(EventID.HitByTheEnemy);
            GameController.Instance.player.TakeDamage(meleeAttackData);

            Vector2 f = Vector2.one * 2f;
            f.x *= transform.right.x;
            GameController.Instance.player.KnockBack(f);
        }
    }

    public override void Attack()
    {
        if (Time.time - lastAttackTime >= stats.fireRate)
        {
            lastAttackTime = Time.time;
            isAttacking = true;

            if (targetInMeleeAttackRange)
            {
                int rd = Random.Range(0, 10);

                if (rd <= 4)
                    AttackMelee();
                else
                    PlayAnimation(animAttackMulti, false);
            }
            else
            {
                PlayAnimation(animAttackMulti, false);

                // if (Random.Range(0, 10) <= 4)
                //     PlayAnimation(animAttack, false);
                // else
                //     PlayAnimation(animAttackMulti, false);
            }
        }
    }

    public override void AttackMelee()
    {
        isAttackingMelee = true;
        meleeAttackTrigger.SetActive(true);
        rigid.AddForce(Vector2.right * (10f * facingSign), ForceMode2D.Impulse);
        PlayAnimation(animAttackMelee, false);
    }

    public override void Dead()
    {
        base.Dead();
        PlayAnimation(animDead, false, true);
    }

    protected override void OnAnimationComplete(TrackEntry trackentry)
    {
        if (trackentry.Animation.Name == animAttack || trackentry.Animation.Name == animAttackMulti || trackentry.Animation.Name == animAttackMelee)
        {
            isAttacking = false;
            isAttackingMelee = false;
            meleeAttackTrigger.SetActive(false);

            if (!isDead)
                PlayAnimation(animStand, true);
        }
    }

    protected override void OnAnimationEvent(TrackEntry trackentry, Spine.Event e)
    {
        if (e.Data.Name == animEventAttack)
        {
            if (trackentry.Animation.Name == animAttack)
            {
                isAttacking = false;
            }

            if (!shootByBulletHell)
            {
                BaseEnemyBullet bullet = CreateBullet(bulletPrefab);
                bullet.Active(shootPoint.position, (target.position - shootPoint.position).normalized, stats.bulletSpeed);
            }
            else
            {
                shotCtrl.StartShotRoutine();
            }
        }
        else if (e.Data.Name == animEventDie)
        {
            Destroy(gameObject);
        }
    }

    protected override IEnumerator CheckObstacle()
    {
        while (!isDead)
        {
            yield return Yielder.Get(0.2f);

            bool obs = Physics2D.LinecastNonAlloc(centerPoint.position, centerPoint.position + Vector3.right * facingSign, hits, layerMaskCheckObstacle) > 0;

            if (obs)
            {
                var v = rigid.linearVelocity;
                v.x = 0f;
                rigid.linearVelocity = v;
                facingSign *= -1f;

                if (isAttackingMelee)
                {
                    isAttacking = false;
                    isAttackingMelee = false;
                    PlayAnimation(animStand, true);
                }
            }
        }
    }
}