using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Spine.Unity;
using UnityEngine;

public abstract class BaseUnit : MonoBehaviour
{
    public static bool globalFreezze;

    [Header("STATS")][SerializeField] public UnitStats stats;

    [Header("ANIMATION")] public SkeletonAnimation skeletonAnimation;

    public Transform aimPivot;

    [SpineAnimation] public string animStand, animMove, animMoveBack, animJump, animAttack, animStopMove, animDead, animTakeDamage, animRevive;

    [Header("BASE UNIT PROPERTIES")]
    public int id;
    public int level;
    public bool isCanJump = true;
    public bool isFreezze;
    public bool isDead;
    public bool isVisible = true;

    public Rigidbody2D rigid;
    public Transform centerPoint;
    public Transform target;
    public Transform groundCheck;
    public Transform gunSlot;
    public BaseGun gun;
    public LayerMask layerMaskCheckObstacle;
    protected Tween stopJumpTweener;
    [Header("UI")] public UnitHpBar hpBar;
    public int currentJumpStep;
    public UnitSkillGroup skillGroup;

    protected float lastKnockBackTime;
    public int instanceId => gameObject.GetInstanceID();
    public bool CanTargetable => isDead == false && isVisible;

    protected virtual void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        Initialize();

    }

    public virtual void Jump()
    {

        if (!isCanJump) return;
        if (currentJumpStep >= stats.jumpStep) return;

        Vector2 v = rigid.linearVelocity;
        v.y = 0;
        rigid.linearVelocity = v;
        rigid.angularVelocity = 0f;

        rigid.AddForce(Vector2.up * stats.jumpForce, ForceMode2D.Impulse);

        currentJumpStep++;

        isCanJump = currentJumpStep < stats.jumpStep;
    }



    public virtual void Idle()
    {
        StopJumping();
        StopMoving(true, false);
    }

    public virtual void UpdateDirection(bool faceingRight)
    {
        skeletonAnimation.Skeleton.ScaleX = faceingRight ? 1f : -1f;
    }

    public virtual void StopJumping()
    {
        currentJumpStep = 0;
        isCanJump = true;
    }

    public virtual void StopMoving(bool horizontal, bool vertical)
    {
        if (Mathf.Abs(rigid.linearVelocity.x) > 0f || rigid.linearVelocity.y > 0f)
        {
            Vector2 v = rigid.linearVelocity;

            if (horizontal)
            {
                v.x = 0f;
                rigid.linearVelocity = v;
            }

            if (vertical)
            {
                stopJumpTweener = DOTween.To(
                    () => v.y,
                    y =>
                    {
                        v.y = y;
                        rigid.linearVelocity = v;
                    },
                    0f,
                    rigid.linearVelocity.y / 36f
                );
            }

            rigid.angularVelocity = 0f;
        }
    }

    public virtual void PlayAnimation(string anim, bool loop, bool replay = false, int trackIndex = 0)
    {
        if (replay)
        {
            skeletonAnimation.AnimationState.SetAnimation(trackIndex, anim, loop);
        }
        else if (skeletonAnimation.AnimationState.GetCurrent(trackIndex) == null || !skeletonAnimation.AnimationState.GetCurrent(trackIndex).Animation.Name.Equals(anim))
        {
            skeletonAnimation.AnimationState.SetAnimation(trackIndex, anim, loop);
        }
    }
    public virtual void KnockBack(Vector2 force)
    {
        if (Time.time - lastKnockBackTime > 1f)
        {
            lastKnockBackTime = Time.time;
            rigid.AddForce(force, ForceMode2D.Impulse);
        }
    }
    public virtual void Dead()
    {
        isDead = true;
        StopMoving(true, false);

        if (hpBar != null)
            hpBar.Hide();
    }
    public virtual void Revive()
    {
        isDead = false;
        RecoverHP(stats.maxHp * 0.7f);
        PlayAnimation(animStand, true);
        CalculateStats(false);
        enabled = true;
    }
    public virtual void Move(float inputValue = 0f)
    {

    }
    public virtual bool CalculateCritical()
    {
        return false;
    }
    public virtual void Initialize()
    {
    }
    public virtual void Attack()
    {
    }
    public virtual void FindTarget()
    {
    }
    public virtual void AimToTarget()
    {
    }
    public virtual void TakeDamage(AttackData atkDat)
    {
    }
    public virtual void AttackMelee()
    {
    }
    public virtual void RecoverHP(float hp)
    {
    }
    public virtual UnitSkill AddSkill(SkillName name)
    {
        return null;
    }

    public virtual UnitSkill SetSkill(SkillName name, int stack)
    {
        return null;
    }
    public virtual void ApplySkill()
    {
    }
    public virtual void CalculateStats(bool resetHp)
    {
    }
}