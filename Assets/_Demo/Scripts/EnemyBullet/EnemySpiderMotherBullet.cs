using System;
using UnityEngine;

public class EnemySpiderMotherBullet : BaseEnemyBullet
{
    public int numberSplitBullet = 8;
    public BaseEnemyBullet splitBulletPrefab;

    private static bool initialized;

    private void Awake()
    {
        if (!initialized)
        {
            initialized = true;
            PoolController.Instance.RegisterEnemyBulletPool(splitBulletPrefab);
        }
    }

    protected override void Move()
    {
        base.Move();

        if (Vector2.Distance(transform.position, target.position) < 2f)
        {
            Deactive();
        }
    }

    public override void Deactive()
    {
        float degree = 360f / numberSplitBullet;

        for (int i = 0; i < numberSplitBullet; i++)
        {
            var bullet = CreateBullet(splitBulletPrefab);
            bullet.SetSpawnHitEffect(GetType().Name);
            bullet.Active(transform.position, Quaternion.Euler(0f, 0f, i * degree), moveSpeed * 2f);
        }

        base.Deactive();
    }
}