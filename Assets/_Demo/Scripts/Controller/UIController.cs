using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIController : Singleton<UIController>
{

    public GameObject panelStartGame;
    public GameObject panelStatus;
    public GameObject panelSkill;
    public GameObject panelRevive;
    public TextMeshProUGUI countDownStartGame;
    public TextMeshProUGUI countReviveCountDown;

    private void Awake()
    {
        EventDispatcher.Instance.RegisterListener(EventID.CountStartGame, OnCountStartGame);
        EventDispatcher.Instance.RegisterListener(EventID.SkillChosen, OnSkillChosen);
        EventDispatcher.Instance.RegisterListener(EventID.HeroDied, OnHeroDied);

    }
    public void ButtonReviveByGem()
    {
        Revive();
    }

    public void ButtonReviveByAds()
    {
        Revive();
    }



    private void Revive()
    {
        StopAllCoroutines();
        panelRevive.SetActive(false);
        GameController.Instance.player.Revive();

        StartCoroutine(CountDownStartGame());
    }
    private void OnCountStartGame(Component sender, object param)
    {
        panelStatus.SetActive(true);
        StartCoroutine(CountDownStartGame());

    }
    private void OnSkillChosen(Component sender, object param)
    {
        panelSkill.SetActive(false);
        panelStatus.SetActive(true);
        GameController.Instance.OpenGateToNextMap();
    }
    private IEnumerator CountDownRevive()
    {
        int i = 5;
        while (i > 0)
        {
            countReviveCountDown.text = i.ToString();
            yield return Yielder.Get(1f);
            i--;
        }
        panelRevive.SetActive(false);
        SceneManager.LoadScene("Menu");
    }
    private void OnHeroDied(Component sender, object param)
    {
        panelStatus.SetActive(false);
        panelSkill.SetActive(false);
        panelRevive.SetActive(true);
        StartCoroutine(CountDownRevive());
        BaseUnit.globalFreezze = true;

    }
    public void ShowPanelSkill()
    {
        panelStatus.SetActive(false);
        panelSkill.SetActive(true);
    }
    private IEnumerator CountDownStartGame()
    {
        int i = 3;

        if (!GameController.Instance.map.isWhishingMap)
        {
            while (i > 0)
            {
                countDownStartGame.text = i.ToString();
                yield return Yielder.Get(1f);
                i--;
            }
        }

        panelStartGame.SetActive(false);
        panelStatus.SetActive(true);
        BaseUnit.globalFreezze = false;
    }
}
