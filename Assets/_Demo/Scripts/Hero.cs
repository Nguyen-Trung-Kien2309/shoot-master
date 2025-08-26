using UnityEngine;
using System.Collections;

public class Hero : BaseUnit
{
    [SerializeField] private float groundCheckRadius = 0.2f;
    private bool isGrounded;
    private bool isTargetInSight;
    private Vector2 directionToTarget;
    private Quaternion quaternionToTarget;
    private Vector3 directionToAngle;
    private Vector3 defaultAimRotation;
    public ParticleSystem reviveEffect;
    public ParticleSystem recoverHpEffect;

    private void Start()
    {
        StartCoroutine(ScanTarget());
        defaultAimRotation = aimPivot.localEulerAngles;
    }


    private void Update()
    {
        if (isFreezze || globalFreezze)
            return;
        float moveInput = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space) && isCanJump)
        {
            Jump();
            PlayAnimation(animJump, false);
        }

        if (Mathf.Abs(moveInput) > 0.1f)
        {
            Move(moveInput);
            PlayAnimation(animMove, true);
            UpdateDirection(moveInput > 0);
        }
        else if (isGrounded)
        {
            Idle();
        }
        CheckGrounded();

        AimToTarget();


    }
    public override void Move(float inputValue)
    {
        if (Mathf.Abs(rigid.linearVelocity.x) > stats.moveSpeed)
        {
            Vector2 v = rigid.linearVelocity;
            v.x = Mathf.Sign(v.x) * stats.moveSpeed;
            rigid.linearVelocity = v;
        }
        else
        {
            rigid.AddForce(Vector2.right * (inputValue * stats.moveForce), ForceMode2D.Impulse);
        }
    }

    private void CheckGrounded()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, layerMaskCheckObstacle);

        if (isGrounded)
        {
            StopJumping();
        }
    }


    public override void AimToTarget()
    {
        if (target != null)
        {
            if (isTargetInSight)
                Attack();

            directionToTarget = target.position - aimPivot.position;
            quaternionToTarget = Quaternion.FromToRotation(Vector3.right, directionToTarget);
            directionToAngle = quaternionToTarget.eulerAngles;

            if (Mathf.Sign(directionToTarget.x) > 0)
            {
                UpdateDirection(true);
            }
            else
            {
                directionToAngle.x = directionToAngle.y = 0f;
                float clamp = 180f - directionToAngle.z;
                directionToAngle.z = clamp == 180f ? 0f : clamp;
                UpdateDirection(false);
            }

            aimPivot.localEulerAngles = directionToAngle;
            isTargetInSight = true;
        }
        else
        {
            isTargetInSight = false;
            aimPivot.localEulerAngles = defaultAimRotation;
        }
    }

    public override void Attack()
    {
        if (target != null && gun != null && gun.isCanShoot)
        {
            PlayAnimation(animAttack, false, true, 1);
            gun.Shoot();
        }
    }
    public override void FindTarget()
    {
        var unitTarget = GameController.Instance.GetNearestEnemy(gun.shootPoint.position, false);

        if (unitTarget == null)
        {
            target = null;
            skeletonAnimation.AnimationState.SetEmptyAnimation(1, 0f);
        }
        else
        {
            target = unitTarget.centerPoint;
        }
    }
    public override void RecoverHP(float hp)
    {
        stats.hp += hp;

        if (stats.hp > stats.maxHp)
            stats.hp = stats.maxHp;

        recoverHpEffect.Stop(true);
        recoverHpEffect.Clear(true);
        recoverHpEffect.Play(true);

    }
    public override void Dead()
    {
        base.Dead();
        enabled = false;
        gun.gameObject.SetActive(false);
        aimPivot.eulerAngles = Vector3.zero;
        PlayAnimation(animDead, false);

        if (skillGroup.ExtraLife == null || skillGroup.ExtraLife.stack <= 0)
        {
            EventDispatcher.Instance.PostEvent(EventID.HeroDied);
        }
        else
        {
            skillGroup.ExtraLife.stack = 0;
            Revive();
        }
    }

    public override void Revive()
    {
        StartCoroutine(ReviveDelay(3f));
    }
    private IEnumerator ReviveDelay(float delay)
    {
        yield return Yielder.Get(0.5f);

        reviveEffect.Play();
        PlayAnimation(animRevive, false);

        yield return Yielder.Get(delay);

        gun.gameObject.SetActive(true);
        reviveEffect.Stop();
        base.Revive();
        ApplySkill();
        StartCoroutine(ScanTarget());
    }
    public override void TakeDamage(AttackData atkDat)
    {

        if (isDead)
            return;

        atkDat.damage -= stats.blockDamage;

        if (atkDat.damage <= 0)
        {
            EffectController.Instance.SpawnTextDamage(centerPoint.position, 0, TextDamageType.Normal);
            return;
        }

        stats.hp -= atkDat.damage;
        EffectController.Instance.SpawnTextDamage(centerPoint.position, atkDat.damage, TextDamageType.Danger);

        float hpRate = stats.hp / stats.maxHp;
        hpBar.SetHpBarValueByPercent(hpRate);

        if (stats.hp <= 0)
        {
            Dead();
        }
        else
        {
            PlayAnimation(animTakeDamage, false);
        }
    }

    private IEnumerator ScanTarget()
    {
        while (!isDead)
        {
            FindTarget();
            yield return Yielder.Get(0.25f);
        }
    }
    public override UnitSkill AddSkill(SkillName name)
    {
        return skillGroup.AddSkill(name);
    }

    public override UnitSkill SetSkill(SkillName name, int stack)
    {
        return skillGroup.SetSkill(name, stack);
    }

    public override void ApplySkill()
    {
        //CalculateStats(false);

        var skills = skillGroup.GetListSkill();

        for (int i = 0; i < skills.Count; i++)
        {
            if (skills[i] != null)
                skills[i].Apply();
        }
    }
    public override void Idle()
    {
        base.Idle();
        PlayAnimation(animStand, true);
    }
}
