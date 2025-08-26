public class EnemyCrowBullet : BaseEnemyBullet
{
    public override void Deactive()
    {
        SpawnHitEffect();
        timerLifeTime = 0f;
        gameObject.SetActive(false);

        if (!useByBulletHell)
        {
            activated = false;
            attackData.Reset();
            // IG_PoolController.Instance.enemyBulletPool[GetType().Name].Store(this);
        }
    }
}