using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RelicEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    GameManager GM;

    [SerializeField]
    Animator anim;
    [SerializeField]
    TextMeshProUGUI timeText;
    [SerializeField]
    GameObject infoPanel;
    [SerializeField]
    TextMeshProUGUI infoText;
    [SerializeField]
    Button button;

    public Data.RelicIndex myIndex;
    public Image relicImage, shadowImage;

    void Awake()
    {
        GM = GameManager.instance;
        button.onClick.AddListener(() => ClickPiggyBank());
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (myIndex == Data.RelicIndex.SilverMine) RefreshEffectInfo(GM.listControl.GetTwoStarNum());
        else if (myIndex == Data.RelicIndex.GoldenMine) RefreshEffectInfo(GM.listControl.GetThreeStarNum());

        infoPanel.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        infoPanel.SetActive(false);
    }

    public void ClickPiggyBank()
    {
        GM.playerData.RelicPiggyBankDestroy();
    }

    // [ContextMenu("PlayAnim")]
    // void PlayAnim()
    // {
    //     StartCoroutine(LoopRelic(5));
    // }

    public void InitiateRelicEffect(Data.RelicIndex relicIndex)
    {
        myIndex = relicIndex;
        if (myIndex == Data.RelicIndex.PiggyBank) button.interactable = true;
        else button.interactable = false;

        relicImage.sprite = GM.relicDropsSpawner.sprites[(int)relicIndex];
        shadowImage.sprite = GM.relicDropsSpawner.sprites[(int)relicIndex];

        var relicData = GM.data.relicDatas[(int)relicIndex];
        var grade = relicData.grade;
        relicImage.material = GM.relicDropsSpawner.gradeMaterials[(int)grade];
        shadowImage.material = GM.relicDropsSpawner.gradeMaterials[(int)grade];

        infoText.text = relicData.effectInfo;
    }

    public void RefreshEffectGold(int value)
    {
        timeText.text = $"{value}G";
    }

    public void RefreshEffectPercent(float f, int m = 0)
    {
        int nearestInt = Mathf.RoundToInt(f * 100);
        timeText.text = $"{nearestInt}%";
        RefreshEffectInfo(m);
    }

    public void RefreshEffectString(string str, int m = 0)
    {
        timeText.text = str;
        RefreshEffectInfo(m);
    }

    public void RefreshEffectInfo(int m = 0)
    {
        var relicData = GM.data.relicDatas[(int)myIndex];
        infoText.text = relicData.GetEffectInfo(m);
    }

    // public void RefreshEffectInfo(string str, int m = 0)
    // {
    //     var relicData = GM.data.relicDatas[(int)myIndex];
    //     string temp = relicData.GetEffectInfo(m);
    //     infoText.text = temp.Replace("{str}", str);
    // }

    public void Activate()
    {
        anim.SetTrigger("Activate");
    }

    public int loopCount = 0;
    public IEnumerator LoopRelic(int delay, int loopLimit = -1)
    {
        RelicManager RM = GM.relicManager;
        int sec = delay;
        loopCount = 0;

        while (true)
        {
            if (sec == 0)
            {
                anim.SetTrigger("Activate");

                if (myIndex == Data.RelicIndex.ExcavatingRelics)
                {
                    RM.ExcavatingRelic();
                    RefreshEffectInfo(loopLimit - loopCount - 1);
                }

                if (++loopCount == loopLimit) break;
            }
            else if (sec < 0) sec = delay - 1;

            timeText.text = sec.ToString();

            yield return Util.wait1sec;
            sec--;
        }

        GM.relicEffectManager.RemoveRelicEffect(this);
    }

    public IEnumerator LoopPiggyBank(int delay)
    {
        int sec = delay;

        while (true)
        {
            if (sec == 0)
            {
                anim.SetTrigger("Activate");
            }
            else if (sec < 0) sec = delay - 1;

            yield return Util.wait1sec;
            sec--;
        }
    }

    public IEnumerator TimeLimitRelic(int limit)
    {
        int sec = limit;
        anim.SetTrigger("Activate");

        while (gameObject.activeSelf)
        {
            timeText.text = sec.ToString();
            if (sec == 0) break;

            yield return Util.wait1sec;
            sec--;
        }

        if (myIndex == GM.relicManager.bloodRageIndex) GM.relicManager.FinishBloodRage();
        gameObject.SetActive(false);
    }
}
