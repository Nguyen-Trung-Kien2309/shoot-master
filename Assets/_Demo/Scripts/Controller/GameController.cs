using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController Instance { get; private set; }
    public BaseUnit player;
    public Map map;
    private RaycastHit2D[] tempHit = new RaycastHit2D[1];
    [Header("TEST")] public bool enableTest;

    public int mapId;
    public int mapLevel;
    public LayerMask terrainLayerMask;
    private List<BaseUnit> tmpListEnemies = new List<BaseUnit>(0);

    private void Awake()
    {
        if (Instance == null)

            Instance = this;
        else
            DestroyImmediate(gameObject);


        //map.InitializeWorld();


        CreateMap(GameDataManager.map.mapId, GameDataManager.map.mapLevel);
        CreatePlayer(GameDataManager.hero.heroId, GameDataManager.hero.heroLevel);
        CreatePlayerWeapon(GameDataManager.gun.gunId, GameDataManager.gun.gunLevel);
        foreach (KeyValuePair<int, int> skill in GameDataManager.heroSkill)
        {
            SkillName skillName = (SkillName)skill.Key;
            int skillStack = skill.Value;
            player.SetSkill(skillName, skillStack);
        }

        player.ApplySkill();
        BaseUnit.globalFreezze = true;

    }
    private void Start()
    {
        EventDispatcher.Instance.PostEvent(EventID.CountStartGame);

        EventDispatcher.Instance.RegisterListener(EventID.StageFinish, OnStageFinish);


    }

    public void CreateMap(int id, int level)
    {
        var mapPrefab = Resources.Load<Map>(string.Format(StaticValue.FORMAT_PATH_MAP, id, id, level));
        map = Instantiate(mapPrefab);
        map.InitializeWorld();
        map.SetupCameraLimit();
    }
    public void CreatePlayer(int id, int level)
    {
        var playerPrefab = Resources.Load<BaseUnit>(string.Format(StaticValue.FORMAT_PATH_HERO, id));
        player = Instantiate(playerPrefab, map.playerSpawnPoint.position, Quaternion.identity);
        player.id = id;
        player.level = level;
        player.gameObject.SetActive(true);
        CameraFollow.Instance.target = player.transform;


    }

    public void CreatePlayerWeapon(int id, int level)
    {
        var gunPrefab = Resources.Load<BaseGun>(string.Format(StaticValue.FORMAT_PATH_GUN, id));

        player.gun = Instantiate(gunPrefab, player.gunSlot);
        player.gun.id = id;
        player.gun.level = level;
        player.gun.owner = player;
        player.gun.gameObject.SetActive(true);
    }

    public BaseUnit GetNearestEnemy(Vector2 fromPosition, bool ignoreTerrain = true)
    {
        BaseUnit nearest = null;
        float nearestDistance = 100000f;

        for (int i = 0; i < map.enemies.Count; i++)
        {
            if (map.enemies[i] == null || map.enemies[i].isDead || !map.enemies[i].isVisible)
                continue;

            if (!ignoreTerrain)
            {
                RaycastHit2D hit = Physics2D.Linecast(fromPosition, map.enemies[i].centerPoint.position, terrainLayerMask);
                if (hit.collider != null)
                    continue;
            }

            float distance = Vector2.Distance(map.enemies[i].centerPoint.position, fromPosition);

            if (distance <= player.stats.attackRange && distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = map.enemies[i];
            }
        }

        return nearest;
    }
    public List<BaseUnit> GetEnemiesInRange(Vector2 fromPosition, float range, bool ignoreTerrain = true)
    {
        tmpListEnemies.Clear();

        for (int i = 0; i < map.enemies.Count; i++)
        {
            if (map.enemies[i] == null || map.enemies[i].isDead || !map.enemies[i].isVisible)
                continue;

            if (!ignoreTerrain)
            {
                RaycastHit2D hit = Physics2D.Linecast(fromPosition, map.enemies[i].centerPoint.position, terrainLayerMask);
                if (hit.collider != null)
                    continue;
            }

            float distance = Vector2.Distance(map.enemies[i].centerPoint.position, fromPosition);

            if (distance <= range)
            {
                tmpListEnemies.Add(map.enemies[i]);
            }
        }

        return tmpListEnemies;
    }

    public BaseUnit GetEnemyByInstanceId(int instanceId)
    {
        BaseUnit enemy = null;

        for (int i = 0; i < map.enemies.Count; i++)
        {
            if (map.enemies[i] != null && map.enemies[i].instanceId == instanceId)
            {
                enemy = map.enemies[i];
                break;
            }
        }

        return enemy;
    }

    public void CleanEnemyList()
    {
        for (int i = map.enemies.Count - 1; i >= 0; i--)
        {
            if (map.enemies[i] == null)
                map.enemies.RemoveAt(i);
        }
    }
    public void OpenGateToNextMap()
    {
        map.finishGate.SetActive(true);
    }
    private void OnStageFinish(Component sender, object param)

    {
        GameDataManager.hero.heroExp += map.exp;
        int newHeroLevel = Mathf.FloorToInt(GameDataManager.hero.heroExp / 100f);
        Debug.Log($"Hero Exp: {GameDataManager.hero.heroExp} - Level: {newHeroLevel}");
        if (newHeroLevel > GameDataManager.hero.heroLevel)
        {
            player.RecoverHP(player.stats.maxHp * player.stats.hpRecoverLevelUp);
            GameDataManager.hero.heroLevel = newHeroLevel;
            UIController.Instance.ShowPanelSkill();
        }
        else
        {
            OpenGateToNextMap();
        }
        // HERO HP
        if (player.skillGroup.StageFinishRecoveryUp != null)
        {
            player.skillGroup.StageFinishRecoveryUp.Trigger();
            Debug.Log(string.Format("Hero Recover HP: {0}", player.stats.maxHp * player.stats.hpRecoverLevelUp));
        }
        else
        {
            float lossHp = player.stats.maxHp - player.stats.hp;
            player.RecoverHP(lossHp * 0.05f + 5f);
            Debug.Log(string.Format("Hero Recover HP: {0}", lossHp * 0.05f + 5f));
        }

        GameDataManager.hero.currentHp = player.stats.hp;
        Debug.Log(string.Format("Hero HP: {0}, Max HP: {1}", GameDataManager.hero.currentHp, player.stats.maxHp));

        GameDataManager.map.mapLevel++;

        if (GameDataManager.map.mapLevel > StaticValue.MAP_LEVEL_MAX)
        {
            GameDataManager.map.mapLevel = 0;
            GameDataManager.map.mapId++;

            if (GameDataManager.map.mapId > StaticValue.MAP_ID_MAX)
                GameDataManager.map.mapId = StaticValue.MAP_ID_MAX;
        }
    }



}