using System;
using Spine;
using UnityEngine;
using Event = Spine.Event;

public class EnemySpider : EnemyGround
{
    private bool isGoingToDie;
    private AttackData atkDat;

    protected override void Start()
    {
        base.Start();

        atkDat.Reset();
        atkDat.SetStats(this.stats);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isGoingToDie)
            return;

        if (other.CompareTag(StaticValue.TAG_PLAYER))
        {
            isGoingToDie = true;
            isDead = true;
            enabled = false;
            PlayAnimation(animDead, false);
        }
    }

    public override void Dead()
    {
        isDead = true;
        enabled = false;
        StopAllCoroutines();
        ReallyDead();
    }

    public override void AttackMelee()
    {
        EventDispatcher.Instance.PostEvent(EventID.HitByTheEnemy);
        GameController.Instance.player.TakeDamage(atkDat);
    }

    protected override void OnAnimationEvent(TrackEntry trackentry, Event e)
    {
        if (e.Data.Name == animEventDie)
        {
            AttackMelee();
            ReallyDead();
        }
    }

    private void ReallyDead()
    {
        EventDispatcher.Instance.PostEvent(EventID.EnemyDied, instanceId);
        Destroy(gameObject);
    }
}