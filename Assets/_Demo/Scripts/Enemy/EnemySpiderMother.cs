using System.Collections;
using Spine;
using UnityEngine;
using Event = Spine.Event;

public class EnemySpiderMother : EnemyGround
{
    [Header("SHOOT")]
    public bool shootByBulletHell;

    public BaseEnemyBullet bulletPrefab;
    public ParticleSystem bulletImpactPrefab;
    public Transform shootPoint;

    public UbhShotCtrl shotCtrl;
    public UbhLinearLockOnShot baseShot;
    public int numberBulletPershot;

    [Header("DEAD SHIT")]
    public int spiderChild = 2;

    public BaseEnemy smallSpiderPrefab;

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
        isDead = true;
        enabled = false;

        StopAllCoroutines();
        PlayAnimation(animDead, false);
    }

    protected override void OnAnimationEvent(TrackEntry trackentry, Event e)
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
            EffectController.Instance.PlayEffect("spiderExplosionLargePrefab", centerPoint.position);
            GameController.Instance.map.totalEnemyCount += spiderChild;

            StartCoroutine(SpawnChild());
        }
    }

    private IEnumerator SpawnChild()
    {
        while (spiderChild > 0)
        {
            var smallSpider = Instantiate(smallSpiderPrefab, centerPoint.position, Quaternion.identity, null);
            smallSpider.facingSign = (spiderChild % 2 == 0) ? 1f : -1f;
            spiderChild--;
            yield return Yielder.Get(0.1f);
        }

        EventDispatcher.Instance.PostEvent(EventID.EnemyDied, instanceId);
        Destroy(gameObject);
    }
}