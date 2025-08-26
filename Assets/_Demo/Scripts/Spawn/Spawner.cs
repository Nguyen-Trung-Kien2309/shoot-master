using UnityEngine;

public class Spawner : MonoBehaviour
{
    protected int totalEnemy;

    public virtual void Initialize()
    {
    }

    public virtual void Spawn()
    {
    }
    public virtual int GetTotalEnemyCount()
    {
        return totalEnemy;
    }
}
