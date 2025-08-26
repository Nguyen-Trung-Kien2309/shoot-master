using Spine;
using Spine.Unity;
using Unity.Services.Analytics;
using UnityEngine;
using Event = Spine.Event;

public class BaseEnemy : BaseUnit
{
    public bool canShoot;

    public float facingSign = 1f;
    public float meleeAttackRange;

    [SpineEvent] public string animEventChargeAttack, animEventAttack, animEventDie, animEventLanding;

    protected bool isAttacking;
    protected bool targetInMeleeAttackRange;
    protected bool targetInAttackRange;
    protected float distanceToTarget;
    protected float heightOffset;
    protected float lastAttackTime;


    protected virtual void Start()
    {
        target = canShoot ? GameController.Instance.player.centerPoint : GameController.Instance.player.transform;
        skeletonAnimation.AnimationState.Complete += OnAnimationComplete;
        skeletonAnimation.AnimationState.Event += OnAnimationEvent;
    }

    protected virtual void Update()
    {
        CheckTargetInAttackRange();

    }
    public override void Initialize()
    {
        GameController.Instance.map.enemies.Add(this);
    }
    public override void TakeDamage(AttackData atkDat)
    {
        if (isDead)
            return;

        if (atkDat.isCritical)
            atkDat.damage *= 1.5f;

        atkDat.damage -= stats.blockDamage;

        if (atkDat.damage <= 0)
        {
            atkDat.damage = 1f;
        }

        stats.hp -= atkDat.damage;
        EffectController.Instance.SpawnTextDamage(centerPoint.position, atkDat.damage, atkDat.isCritical ? TextDamageType.Warning : TextDamageType.Normal);
        hpBar.SetHpBarValueByPercent(stats.hp / stats.maxHp);


        if (stats.hp <= 0f)
            Dead();
    }

    public override void Dead()
    {
        base.Dead();
        isDead = true;
        enabled = false;
        EventDispatcher.Instance.PostEvent(EventID.EnemyDied, instanceId);
        StopAllCoroutines();
        //GameController.Instance.CheckAndOpenGate();
    }
    protected virtual BaseEnemyBullet CreateBullet(BaseEnemyBullet bulletPrefab)
    {
        BaseEnemyBullet bullet = PoolController.Instance.GetEnemyBullet(bulletPrefab.GetType().Name);

        if (bullet == null)
        {
            bullet = Instantiate(bulletPrefab, transform.position, transform.rotation, null);
        }

        bullet.attackData.SetStats(stats);
        Debug.Log($"Creating bullet: {bullet.name} with stats: {stats.ToString()}");
        return bullet;
    }
    protected virtual void CheckTargetInAttackRange()
    {

        if (target != null)
        {
            if (GameController.Instance.player.CanTargetable == false)
            {
                targetInAttackRange = false;
                return;
            }

            heightOffset = Mathf.Abs(target.position.y - transform.position.y);

            distanceToTarget = Vector2.Distance(centerPoint.position, target.position);

            if (canShoot)
                targetInAttackRange = distanceToTarget <= stats.attackRange;
            else
                targetInAttackRange = distanceToTarget <= stats.attackRange && heightOffset < 0.7f;

            targetInMeleeAttackRange = distanceToTarget <= meleeAttackRange && heightOffset < 0.7f;
        }
    }
    protected virtual void OnAnimationComplete(TrackEntry trackentry)
    {
        if (trackentry.Animation.Name == animAttack)
        {
            if (!isDead)
                PlayAnimation(animStand, true);
        }
    }

    protected virtual void OnAnimationEvent(TrackEntry trackentry, Event e)
    {
    }
}
