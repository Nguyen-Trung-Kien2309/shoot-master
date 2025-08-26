using UnityEngine;

public abstract class BaseGun : MonoBehaviour
{
    [Header("PREFAB OBJ")]
    public BaseBullet bulletPrefab;

    public ParticleSystem bulletImpactPrefab;
    public SO_BaseGunStats baseStats;

    public float shakeForce;
    public BaseUnit owner;
    public Transform shootPoint;
    public SpriteRenderer spriteRenderer;
    public ParticleSystem muzzleFlash;
    public GunStats stats;
    public int id;
    public int level;
    public int spreadBullet;

    public int parallelBullet;

    protected bool isInitialized;
    protected float lastShootTime;

    public bool isCanShoot => Time.time - lastShootTime > stats.fireRate;

    protected void Awake()
    {
        Initialize();
    }

    public virtual void Initialize()
    {
        PoolController.Instance.RegisterBulletPool(bulletPrefab);
        stats.SetBaseStats(baseStats);
        stats.Reset();
        isInitialized = true;
    }

    public abstract void Shoot();

    public BaseBullet CreateBulletWithSkill()
    {
        BaseBullet bullet = CreateBullet();
        return bullet;
    }

    public BaseBullet CreateBullet()
    {
        BaseBullet bullet = PoolController.Instance.bulletPool[bulletPrefab.GetType().Name].New();

        if (bullet == null)
        {
            bullet = Instantiate(bulletPrefab, shootPoint.position, shootPoint.rotation, null);
        }
        bullet.attackData.SetStats(owner.stats);
        bullet.attackData.isCritical = owner.CalculateCritical();

        return bullet;
    }
}