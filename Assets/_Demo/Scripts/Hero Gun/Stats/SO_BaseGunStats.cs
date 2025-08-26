using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;

#endif

public class SO_BaseGunStats : ScriptableObject
{
    public int shotPerAttack = 1;
    public int bulletPerShot; // Number of bullet pet shoot
    public float delayEachBullet;
    public float bulletSpeed;
    public float critical;
    public float damage;
    public float fireRate; // Number of firing per second
    public float bulletSpreadAngle;
}