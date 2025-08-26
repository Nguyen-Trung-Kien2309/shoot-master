using System;
using UnityEngine;

[Serializable]
public class GunStats
{
    [SerializeField]
    private SO_BaseGunStats baseStats;

    public int shotPerAttack = 1;
    public int bulletPerShot; // Number of bullet pet shoot
    public float delayEachBullet;
    public float bulletSpeed;
    public float critical;
    public float damage;
    public float fireRate; // Number of firing per second
    public float bulletSpreadAngle;

    public SO_BaseGunStats BaseStats => baseStats;
    
    public void SetBaseStats(SO_BaseGunStats loadedBaseStats)
    {
        baseStats = loadedBaseStats;
    }

    public void Reset()
    {
        shotPerAttack = baseStats.shotPerAttack;
        damage = baseStats.damage;
        bulletSpeed = baseStats.bulletSpeed;
        fireRate = baseStats.fireRate;
        bulletPerShot = baseStats.bulletPerShot;
        delayEachBullet = baseStats.delayEachBullet;
        critical = baseStats.critical;
        bulletSpreadAngle = baseStats.bulletSpreadAngle;
    }
}