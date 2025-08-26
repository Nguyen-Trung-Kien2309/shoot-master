using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseEnemyBullet : MonoBehaviour
{
    [HideInInspector] public bool useByBulletHell;

    public Transform graphic;
    public AttackData attackData;

    public static float lifeTime = 5f;
    public static float moveSpeedScale = 1f;

    protected float moveSpeed;
    protected bool activated;
    protected float timerLifeTime;

    protected static Transform target;

    protected virtual void OnEnable()
    {
        if (useByBulletHell)
        {
            Vector3 v = graphic.eulerAngles;
            v.z = 90f;
            graphic.eulerAngles = v;
        }

        target = GameController.Instance.player.transform;
    }

    protected virtual void Update()
    {
        Move();
        TrackingDeactive();
    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        var hitObj = other.transform.root.gameObject;
        int hitId = hitObj.GetInstanceID();

        if (useByBulletHell == false && activated == false)
            return;

        if (hitObj.CompareTag(StaticValue.TAG_PLAYER))
        {
            if (GameController.Instance.player.isVisible == false)
                return;

            EventDispatcher.Instance.PostEvent(EventID.HitByTheEnemy);
            GameController.Instance.player.TakeDamage(attackData);

            Vector2 f = Vector2.one * 2f;
            f.x *= transform.right.x;
            GameController.Instance.player.KnockBack(f);
            SpawnHitEffect();
            Deactive();
        }
        else
        {
            SpawnHitEffect();
            Deactive();
        }
    }

    protected virtual void Move()
    {
        if (!useByBulletHell)
            transform.Translate(Vector3.right * (moveSpeed * Time.deltaTime));
    }

    public virtual void Deactive()
    {
        timerLifeTime = 0f;
        gameObject.SetActive(false);

        if (!useByBulletHell)
        {
            activated = false;
            attackData.Reset();
            PoolController.Instance.StoreEnemyBullet(GetType().Name, this);
        }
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

    public virtual void Active(Vector2 position, Vector2 lookDir, float speed)
    {
        moveSpeed = speed * moveSpeedScale;
        transform.position = position;
        transform.right = lookDir;
        gameObject.SetActive(true);
        activated = true;
    }

    public virtual void Active(Vector2 position, Quaternion rotation, float speed)
    {
        moveSpeed = speed * moveSpeedScale;
        transform.position = position;
        transform.rotation = rotation;
        gameObject.SetActive(true);
        activated = true;
    }

    public virtual void Active(Transform startPoint, Transform endPoint, float speed)
    {
        moveSpeed = speed * moveSpeedScale;
        transform.position = startPoint.position;
        transform.right = (endPoint.position - startPoint.position).normalized;
        gameObject.SetActive(true);
        activated = true;
    }

    public virtual void SpawnHitEffect()
    {
        EffectController.Instance.PlayEffect(GetType().Name, transform.position);
    }

    public virtual void SetSpawnHitEffect(string efx)
    {
    }

    protected virtual BaseEnemyBullet CreateBullet(BaseEnemyBullet bulletPrefab)
    {
        BaseEnemyBullet bullet = PoolController.Instance.GetEnemyBullet(bulletPrefab.GetType().Name);

        if (bullet == null)
        {
            bullet = Instantiate(bulletPrefab, transform.position, transform.rotation, null);
        }

        bullet.attackData = attackData;
        return bullet;
    }
}