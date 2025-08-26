using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class UISkill : MonoBehaviour
{
    [Header("NAME")]
    public Text[] skillName;

    [Header("DESCRIPTION")]
    public Text[] skillDesc;

    [Header("ICON")]
    public Image[] skillIcon;

    public Button[] skillButtonIcon;

    public GameObject[] skillRoll;

    [Header("INFO")]
    public SkillInfoManager skillInfoManager;

    [Header("SKILL DATA")]
    public UnitSkillRollLogic skillRollLogic;

    protected bool isRolling;
    protected SkillName chosenSkill1, chosenSkill2, chosenSkill3;

    void OnEnable()
    {
        StarRoll();
    }
    public void StarRoll()
    {
        if (isRolling)
            return;

        StartCoroutine(RollSkill());
    }

    protected virtual IEnumerator RollSkill()
    {
        isRolling = true;

        List<SkillName> skillAtLevel = skillRollLogic.GetSkillForRollAtLevel(GameDataManager.hero.heroLevel);

        var heroSkill = GameController.Instance.player.skillGroup.GetListSkill();

        for (int i = 0; i < heroSkill.Count; i++)
        {
            if (heroSkill[i] != null && heroSkill[i].stack >= heroSkill[i].maxStack)
            {
                for (int j = skillAtLevel.Count - 1; j >= 0; j--)
                {
                    if (skillAtLevel[j] == heroSkill[i].skillName)
                    {
                        skillAtLevel.RemoveAt(j);
                    }
                }
            }
        }

        for (int i = 0; i < skillRoll.Length; i++)
        {
            skillIcon[i].gameObject.SetActive(false);
            skillButtonIcon[i].interactable = false;
            skillName[i].text = "?";
            skillDesc[i].text = "?";
            skillRoll[i].SetActive(true);
        }

        yield return Yielder.Get(0.5f);

        for (int i = 0; i < skillRoll.Length; i++)
        {
            int randomIndex = Random.Range(0, skillAtLevel.Count);
            SkillName skill = skillAtLevel[randomIndex];

            if (i == 0)
                chosenSkill1 = skill;
            else if (i == 1)
                chosenSkill2 = skill;
            else
                chosenSkill3 = skill;

            skillRoll[i].SetActive(false);

            var skillInfo = skillInfoManager.GetSkillInfo(skill);
            skillName[i].text = skillInfo.skillName;
            skillDesc[i].text = skillInfo.skillDesc;
            skillIcon[i].sprite = skillInfo.skillIcon;

            skillButtonIcon[i].interactable = true;
            skillIcon[i].gameObject.SetActive(true);

            skillAtLevel.RemoveAt(randomIndex);

            yield return Yielder.Get(0.5f);
        }

        isRolling = false;
    }

    public void ChooseSkill(int slot)
    {
        Debug.Log($"ChooseSkill called with slot: {slot}");

        SkillName chosen = chosenSkill1;

        if (slot == 2) chosen = chosenSkill2;
        else if (slot == 3) chosen = chosenSkill3;

        Debug.Log($"Chosen Skill: {chosen}");

        var addedSkill = GameController.Instance.player.AddSkill(chosen);

        if (addedSkill != null)
        {
            Debug.Log($"Skill added: {addedSkill.skillName} stack: {addedSkill.stack}");
            GameDataManager.heroSkill[(int)addedSkill.skillName] = addedSkill.stack;
        }

        EventDispatcher.Instance.PostEvent(EventID.SkillChosen);
    }

}