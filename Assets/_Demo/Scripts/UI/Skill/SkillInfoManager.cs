using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

public class SkillInfoManager : MonoBehaviour
{
    public SkillInfo[] skillInfo;

    public SkillInfo GetSkillInfo(SkillName skillName)
    {
        SkillInfo inf = skillInfo[0];

        for (int i = 0; i < skillInfo.Length; i++)
        {
            if (skillInfo[i].skillEnum == skillName)
            {
                inf = skillInfo[i];
                break;
            }
        }

        return inf;
    }
}