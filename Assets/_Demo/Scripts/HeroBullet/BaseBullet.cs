using Pathfinding.ClipperLib;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public abstract class BaseBullet : MonoBehaviour
{
    public static float moveSpeed;
    public float lifeTime = 3f;
    protected float timerLifeTime = 0f;
    public AttackData attackData;

    public int autoTargetCount;
    public int piercingCount;
    public int bouncingCount;
    public int tBulletCount;
    public bool explosionOnDeath;

    protected float originalDamage;
    protected bool activated;
    protected int lastHitTarget = Int32.MinValue;
    protected List<int> hittedTargets = new List<int>(0);

    void Update()
    {
        Move();
        TrackingDeactive();
    }
    public virtual void Move()
    {
        transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);
    }
    public virtual void Active(Vector2 position, Quaternion rotation, float speed)
    {
        activated = true;
        moveSpeed = speed;
        transform.position = position;
        transform.rotation = rotation;
        gameObject.SetActive(true);
    }
    public virtual void Deactive()
    {
        activated = false;
        gameObject.SetActive(false);

        PoolController.Instance.bulletPool[GetType().Name].Store(this);
    }

    protected virtual void TrackingDeactive()
    {
        timerLifeTime += Time.deltaTime;

        if (timerLifeTime >= lifeTime)
        {
            timerLifeTime = 0f;
            Deactive();
        }
    }
    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        var hitObj = other.transform.root.gameObject;
        int hitId = hitObj.GetInstanceID();
        Debug.Log($"Root hitObj: {hitObj.name} - Tag: {hitObj.tag} - ID: {hitId}");

        if (activated == false || lastHitTarget == hitId)
            return;
        Debug.Log($"[Before] Activated: {activated} - Last Hit Target: {lastHitTarget} - Hit ID: {hitId}");

        if (hitObj.CompareTag("Enemy"))
        {

            BaseUnit enemy = GameController.Instance.GetEnemyByInstanceId(hitId);

            if (enemy == null)
            {
                return;
            }

            if (enemy != null && enemy.isDead)
            {
                return;
            }

            EventDispatcher.Instance.PostEvent(EventID.HitTheEnemy);

            if (enemy != null)
            {
                enemy.TakeDamage(attackData);

                Vector2 f = Vector2.one * 2f;
                f.x *= transform.right.x;
                enemy.KnockBack(f);
                Debug.Log($"Hit enemy: {enemy.name} - Damage: {attackData.damage} - Critical: {attackData.isCritical}");
            }

            if (explosionOnDeath && (enemy == null || enemy.isDead))

                if (tBulletCount > 0)
                {
                    tBulletCount--;
                }

            if (autoTargetCount > 0)
            {
                autoTargetCount--;
                lastHitTarget = hitId;
                hittedTargets.Add(hitId);

                attackData.damage = originalDamage * (1f - hittedTargets.Count * 0.3f);

            }
            else if (piercingCount > 0)
            {
                piercingCount--;
            }
            else
            {
                Deactive();
            }
        }
        else if (bouncingCount <= 0)
        {
            Deactive();
        }

    }
}
