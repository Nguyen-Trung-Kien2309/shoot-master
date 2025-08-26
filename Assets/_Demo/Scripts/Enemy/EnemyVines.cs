using Spine;
using UnityEngine;
using Event = Spine.Event;

public class EnemyVines : EnemyGround
{
    [Header("SHOOT")] public bool shootByBulletHell;

    public LineRenderer laser;
    public ParticleSystem shootMuzzleFlash;
    public BaseEnemyBullet bulletPrefab;
    public ParticleSystem bulletImpactPrefab;
    public Transform shootPoint;

    public UbhShotCtrl shotCtrl;
    public UbhSinWaveBulletNwayLockOnShot baseShot;
    public int numberBulletPershot;

    private bool activeLaser;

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
            activeLaser = true;
            PlayAnimation(animAttack, false);
        }
    }

    public override void Dead()
    {
        base.Dead();
        laser.gameObject.SetActive(false);
        PlayAnimation(animDead, false, true);
    }

    public override void Move(float inputValue = 0)
    {
    }

    protected override void OnAnimationEvent(TrackEntry trackentry, Spine.Event e)
    {
        if (e.Data.Name == animEventAttack)
        {
            activeLaser = false;
            shootMuzzleFlash.Play(true);
            laser.gameObject.SetActive(false);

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

    public override void AimToTarget()
    {
        if (activeLaser)
        {
            laser.SetPosition(0, laser.transform.position);
            laser.SetPosition(1, target.position);

            if (!laser.gameObject.activeInHierarchy)
                laser.gameObject.SetActive(true);
        }
        else if (laser.gameObject.activeInHierarchy)
        {
            laser.gameObject.SetActive(false);
        }
    }
}