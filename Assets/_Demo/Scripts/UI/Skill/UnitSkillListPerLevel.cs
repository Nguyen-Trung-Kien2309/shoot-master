using System;
using System.Collections.Generic;

[Serializable]
public class UnitSkillListPerLevel
{
    public string mapName;
    public int level;
    public List<SkillName> skills;
}