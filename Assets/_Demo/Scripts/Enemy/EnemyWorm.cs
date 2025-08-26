using System.Collections;
using Spine;
using Spine.Unity;
using UnityEngine;
using Event = Spine.Event;

public class EnemyWorm : EnemyGround
{
    [Header("SHOOT")]
    public bool shootByBulletHell;

    public BaseEnemyBullet bulletPrefab;
    public ParticleSystem bulletImpactPrefab;
    public Transform shootPoint;

    public UbhShotCtrl shotCtrl;
    public UbhSinWaveBulletNwayLockOnShot baseShot;
    public int numberBulletPershot;

    [Header("WORM")]
    public float appearTime = 2f;

    public float disappearTime = 4f;

    [SpineEvent]
    public string animEventAppear, animEventDisappear;

    [SpineAnimation]
    public string animAppear, animDisappear;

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

        StartCoroutine(MoveUnderGround());
    }

    protected override void Update()
    {
        if (isFreezze || globalFreezze)
            return;

        facingSign = Mathf.Sign(target.position.x - transform.position.x);

        if (targetInAttackRange && isVisible)
        {
            if (canShoot || targetInMeleeAttackRange)
                Attack();

            if (rigid.simulated == false)
                rigid.simulated = true;
        }

        CheckTargetInAttackRange();
        UpdateDirection(facingSign < 0f);
    }

    protected override void FixedUpdate()
    {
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

    public override void Move(float inputValue = 0)
    {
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
        else if (e.Data.Name == animEventAppear)
        {
            rigid.simulated = true;
            PlayAnimation(animStand, true);
        }
        else if (e.Data.Name == animEventDisappear)
        {
            // isVisible = false;
        }
    }

    private IEnumerator MoveUnderGround()
    {
        while (!isDead)
        {
            var appearPoint = GameController.Instance.map.GetAppearPoint();

            if (appearPoint != null)
                transform.position = appearPoint.position;

            isVisible = true;
            StopMoving(true, true);
            PlayAnimation(animAppear, false);

            yield return Yielder.Get(appearTime);

            isVisible = false;
            rigid.simulated = false;
            hpBar.Hide();
            PlayAnimation(animDisappear, false);

            yield return Yielder.Get(disappearTime);

            // if (!targetInAttackRange)
            // {
            //     var appearPoint = IG_GameController.Instance.map.GetAppearPoint();
            //
            //     if (appearPoint != null)
            //         transform.position = appearPoint.position;
            //
            //     isVisible = true;
            //     StopMoving(true, true);
            //     PlayAnimation(animAppear, false);
            //
            //     yield return Yielder.Get(appearTime);
            //
            //     isVisible = false;
            //     rigid.simulated = false;
            //     hpBar.Hide();
            //     PlayAnimation(animDisappear, false);
            //
            //     yield return Yielder.Get(disappearTime);
            // }
            // else
            // {
            //     yield return null;
            // }
        }
    }
}