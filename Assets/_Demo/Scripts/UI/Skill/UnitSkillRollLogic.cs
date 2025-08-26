using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

public class UnitSkillRollLogic : MonoBehaviour
{


    public UnitSkillListPerLevel[] skillPerLevel;

    public List<SkillName> GetSkillForRollAtLevel(int level)
    {
        List<SkillName> skills = skillPerLevel[0].skills;

        for (int i = 0; i < skillPerLevel.Length; i++)
        {
            if (skillPerLevel[i].level == level)
            {
                skills = skillPerLevel[i].skills;
                break;
            }
        }

        return new List<SkillName>(skills);
    }

}