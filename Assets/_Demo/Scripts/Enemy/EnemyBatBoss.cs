using Spine;
using UnityEngine;
using Event = Spine.Event;

public class EnemyBatBoss : EnemyFly
{
    [Header("SHOOT")]
    public bool shootByBulletHell;

    public BaseEnemyBullet bulletPrefab;
    public ParticleSystem bulletImpactPrefab;
    public Transform shootPoint;

    public UbhShotCtrl shotCtrl;
    public UbhRandomLockOnShot baseShot;
    public int numberBulletPershot;

    [Header("EXT")]
    public ParticleSystem chargeFx;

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
            baseShot.m_randomSpeedMin = stats.bulletSpeed;
            baseShot.m_randomSpeedMax = stats.bulletSpeed;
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
            isAttacking = true;
            lastAttackTime = Time.time;
            chargeFx.Play();
            PlayAnimation(animAttack, false, true, 1);
        }
    }

    public override void Dead()
    {
        base.Dead();
        PlayAnimation(animDead, false);
    }

    protected override void OnAnimationEvent(TrackEntry trackentry, Event e)
    {
        if (e.Data.Name == animEventAttack)
        {
            isAttacking = false;
            lastAttackTime = Time.time;
            chargeFx.Stop();
            chargeFx.Clear();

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
            EffectController.Instance.PlayEffect("batExplosionLargePrefab", centerPoint.position);
            Destroy(gameObject);
        }
    }

    protected override void OnAnimationComplete(TrackEntry trackentry)
    {
    }
}