using Spine;
using UnityEngine;

public class EnemySnake : EnemyGround
{
    [Header("SHOOT")] public bool shootByBulletHell;

    public BaseEnemyBullet bulletPrefab;
    public ParticleSystem bulletImpactPrefab;
    public Transform shootPoint;

    public UbhShotCtrl shotCtrl;
    public UbhSinWaveBulletNwayLockOnShot baseShot;
    public int numberBulletPershot;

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

    public override void Attack()
    {
        if (Time.time - lastAttackTime >= stats.fireRate)
        {
            lastAttackTime = Time.time;
            PlayAnimation(animAttack, false);
        }
    }

    public override void Dead()
    {
        base.Dead();
        PlayAnimation(animDead, false, true);
    }

    protected override void OnAnimationComplete(TrackEntry trackentry)
    {
        if (trackentry.Animation.Name == animAttack)
        {
            if (!isDead)
                PlayAnimation(animStand, true);
        }
        else if (trackentry.Animation.Name == animDead)
        {
            Destroy(gameObject);
        }
    }

    protected override void OnAnimationEvent(TrackEntry trackentry, Spine.Event e)
    {
        if (e.Data.Name == animEventAttack)
        {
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
}