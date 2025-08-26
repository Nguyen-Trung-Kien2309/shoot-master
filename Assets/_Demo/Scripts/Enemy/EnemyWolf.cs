using Spine;
using UnityEngine;
using Event = Spine.Event;

public class EnemyWolf : EnemyGround
{
    private AttackData atkDat;

    protected override void Start()
    {
        base.Start();

        atkDat.Reset();
        atkDat.SetStats(this.stats);
    }

    public override void Attack()
    {
        if (Time.time - lastAttackTime >= stats.fireRate)
        {
            lastAttackTime = Time.time;
            PlayAnimation(animAttack, false, true);
        }
    }

    public override void AttackMelee()
    {
        EventDispatcher.Instance.PostEvent(EventID.HitByTheEnemy);
        GameController.Instance.player.TakeDamage(atkDat);
    }

    public override void Dead()
    {
        base.Dead();
        PlayAnimation(animDead, false, true);
    }

    protected override void OnAnimationEvent(TrackEntry trackentry, Event e)
    {
        if (e.Data.Name == animEventAttack)
        {
            lastAttackTime = Time.time;

            if (targetInMeleeAttackRange)
            {
                AttackMelee();
            }
        }
        else if (e.Data.Name == animEventDie)
        {
            Destroy(gameObject);
        }
    }
}