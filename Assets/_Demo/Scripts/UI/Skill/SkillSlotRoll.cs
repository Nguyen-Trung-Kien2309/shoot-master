using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class SkillSlotRoll : MonoBehaviour
{
    public UISkill skillRoot;
    public Image icon1, icon2;

    public void RandomIcon()
    {
        int random = Random.Range(0, skillRoot.skillInfoManager.skillInfo.Length - 1);

        icon1.sprite = skillRoot.skillInfoManager.skillInfo[random].skillIcon;
        icon2.sprite = skillRoot.skillInfoManager.skillInfo[random + 1].skillIcon;
    }
}