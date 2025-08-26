using Spine;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
using Event = UnityEngine.Event;

public class EnemyBat : EnemyFly
{
    [Header("SHOOT")]
    public bool shootByBulletHell;

    public BaseEnemyBullet bulletPrefab;
    public Transform shootPoint;

    public UbhShotCtrl shotCtrl;
    public UbhNwayLockOnShot baseShot;
    public int numberBulletPershot;

    protected override void Start()
    {
        base.Start();

        bulletPrefab.useByBulletHell = shootByBulletHell;

        if (shootByBulletHell)
        {
            bulletPrefab.attackData.SetStats(stats);
            baseShot.m_bulletPrefab = bulletPrefab.gameObject;
            baseShot.m_bulletSpeed = stats.bulletSpeed;
            baseShot.m_bulletNum = numberBulletPershot;
            baseShot.m_wayNum = numberBulletPershot;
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
            isAttacking = true;
            PlayAnimation(animAttack, false);
        }
    }

    public override void Dead()
    {
        base.Dead();
        Destroy(gameObject);
    }

    protected override void OnAnimationEvent(TrackEntry trackentry, Spine.Event e)
    {
        if (e.Data.Name == animEventAttack)
        {
            isAttacking = false;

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
    }
}