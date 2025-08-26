public class EnemyAlligatorBossBullet : BaseEnemyBullet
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
            PoolController.Instance.StoreEnemyBullet(GetType().Name, this);
        }
    }
}