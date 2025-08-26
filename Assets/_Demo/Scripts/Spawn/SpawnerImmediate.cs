using UnityEngine;

public class SpawnerImmediate : Spawner
{
    [HideInInspector]
    public SpawnPoint[] spawnPoints;

    private void Start()
    {

    }

    public override void Initialize()
    {
        spawnPoints = GetComponentsInChildren<SpawnPoint>();
        totalEnemy = spawnPoints.Length;
    }

    public override void Spawn()
    {
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            spawnPoints[i].CreateObject();
        }
    }
}
