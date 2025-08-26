using System.Collections;
using UnityEngine;

public class NormalGun : BaseGun
{
    private int shootCount = 0;

    public override void Shoot()
    {

        if (!isInitialized)
            return;

        shootCount++;

        if (shootCount == 4)
        {

            shootCount = 0;
        }

        if (stats.shotPerAttack <= 1)
            DoTheShoot(0);
        else
            StartCoroutine(MultipleShot());

        muzzleFlash.Play();


    }

    private IEnumerator MultipleShot()
    {
        int shotCount = 0;

        while (shotCount < stats.shotPerAttack)
        {
            DoTheShoot(shotCount);
            shotCount++;
            lastShootTime = Time.time;
            yield return Yielder.Get(stats.delayEachBullet);
        }
    }

    private void DoTheShoot(int bulletIndex)
    {
        if (spreadBullet == 0 && parallelBullet == 0)
        {
            SpawnSingleBullet(bulletIndex);
        }


    }

    private void SpawnSingleBullet(int bulletIndex)
    {
        lastShootTime = Time.time;
        BaseBullet bullet = CreateBulletWithSkill();
        bullet.Active(shootPoint.position, shootPoint.rotation, stats.bulletSpeed);
    }



}