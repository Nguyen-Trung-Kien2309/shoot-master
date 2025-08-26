using UnityEngine;

public class EnemySpiderMotherBulletSmall : BaseEnemyBullet
{
    [HideInInspector] public string hitEffectName;

    public override void SpawnHitEffect()
    {
        EffectController.Instance.PlayEffect(hitEffectName, transform.position);
    }

    public override void SetSpawnHitEffect(string efx)
    {
        hitEffectName = efx;
    }
}
