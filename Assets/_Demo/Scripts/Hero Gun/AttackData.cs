using System;

[Serializable]
public struct AttackData
{
    public string src;
    public float damage;
    public bool isCritical;

    public void SetStats(UnitStats stats)
    {
        damage = stats.attack;
    }

    public void Reset()
    {
        damage = 0f;
        isCritical = false;
    }
}