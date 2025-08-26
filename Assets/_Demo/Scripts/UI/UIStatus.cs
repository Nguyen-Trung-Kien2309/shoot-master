using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIStatus : MonoBehaviour
{
    public Image heroExpBar;
    public Text heroExpPercentText;
    public Button testButton;

    private void Start()
    {
        EventDispatcher.Instance.RegisterListener(EventID.StageFinish, OnStageFinish);
        OnStageFinish(null, null);
    }
    public void ttest()
    {
        Debug.Log("Test button clicked!");
        gameObject.SetActive(false);
    }
    private void OnStageFinish(Component sender, object param)
    {
        float per = GameDataManager.hero.heroExp % 100f;
        heroExpBar.fillAmount = per / 100f;
        heroExpPercentText.text = string.Format("Level {0}", GameDataManager.hero.heroLevel);
    }
}