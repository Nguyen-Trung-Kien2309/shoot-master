using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Map : MonoBehaviour
{
    public bool isWhishingMap;
    public float exp;

    [Header("OBJECT")]
    public Transform playerSpawnPoint;

    public GameObject finishGate;

    [Header("ENEMY")]
    public int totalEnemyCount;

    public List<BaseUnit> enemies;

    private Transform[] appearPoints;
    [Header("CAMERA LIMITS")]
    public Transform top;
    public Transform right;
    public Transform bottom;
    public Transform left;

    public void SetupCameraLimit()
    {
        CameraFollow.Instance.SetCameraLimits(top, right, bottom, left);
    }

    public void InitializeWorld()
    {

        var spawner = GetComponentsInChildren<Spawner>();

        for (int i = 0; i < spawner.Length; i++)
        {
            spawner[i].Initialize();
            spawner[i].Spawn();
            totalEnemyCount += spawner[i].GetTotalEnemyCount();
        }

        EventDispatcher.Instance.RegisterListener(EventID.EnemyDied, OnEnemyDied);
    }

    public Transform GetAppearPoint()
    {
        if (appearPoints.Length <= 0)
            return null;

        return appearPoints[Random.Range(0, appearPoints.Length)];
    }

    private void OnEnemyDied(Component sender, object param)
    {
        totalEnemyCount--;

        if (totalEnemyCount <= 0)
        {

            EventDispatcher.Instance.PostEvent(EventID.StageFinish);
        }
    }
}