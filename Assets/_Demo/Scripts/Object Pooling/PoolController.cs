using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoolController : Singleton<PoolController>
{
    public Dictionary<string, ObjectPooling<BaseBullet>> bulletPool = new Dictionary<string, ObjectPooling<BaseBullet>>();
    private Dictionary<string, ObjectPooling<BaseEnemyBullet>> enemyBulletPool = new Dictionary<string, ObjectPooling<BaseEnemyBullet>>();

    public void RegisterBulletPool(BaseBullet bullet)
    {
        if (bullet == null)
            return;

        ObjectPooling<BaseBullet> pool = new ObjectPooling<BaseBullet>();
        bulletPool[bullet.GetType().Name] = pool;
    }

    public void RegisterEnemyBulletPool(BaseEnemyBullet bullet)
    {
        if (bullet == null)
            return;

        ObjectPooling<BaseEnemyBullet> pool = new ObjectPooling<BaseEnemyBullet>();
        enemyBulletPool[bullet.GetType().Name] = pool;
    }

    // public void StoreEnemyBullet(string bulletName, BaseEnemyBullet bullet)
    // {
    //     if (!enemyBulletPool.ContainsKey(bulletName))
    //     {
    //         ObjectPooling<BaseEnemyBullet> pool = new ObjectPooling<BaseEnemyBullet>();
    //         enemyBulletPool[bulletName] = pool;
    //     }
    //
    //     enemyBulletPool[bulletName].Store(bullet);
    // }

    public void StoreEnemyBullet(string bulletName, BaseEnemyBullet bullet)
    {
        string bName = bullet.GetType().Name;

        if (!enemyBulletPool.ContainsKey(bName))
        {
            ObjectPooling<BaseEnemyBullet> pool = new ObjectPooling<BaseEnemyBullet>();
            enemyBulletPool[bName] = pool;
        }

        enemyBulletPool[bName].Store(bullet);
    }

    public BaseEnemyBullet GetEnemyBullet(string bulletName)
    {
        if (enemyBulletPool.ContainsKey(bulletName))
        {
            return enemyBulletPool[bulletName].New();
        }
        else
        {
            return null;
        }
    }
}