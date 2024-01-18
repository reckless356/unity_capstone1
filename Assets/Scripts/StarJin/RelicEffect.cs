using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RelicEffect : MonoBehaviour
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
        button.onClick.AddListener(() => ClickRelic());
    }

    public void DisplayRelicInfo()
    {
        if (myIndex == Data.RelicIndex.SilverMine) RefreshEffectInfo(GM.listControl.GetTwoStarNum());
        else if (myIndex == Data.RelicIndex.GoldenMine) RefreshEffectInfo(GM.listControl.GetThreeStarNum());

        infoPanel.SetActive(true);
    }

    public void HideRelicInfo()
    {
        infoPanel.SetActive(false);
    }

    public void ClickRelic()
    {
        switch (myIndex)
        {
            case Data.RelicIndex.PiggyBank:
                GM.playerData.RelicPiggyBankDestroy();
                break;
            case Data.RelicIndex.UnripenedFruit:
                HarvestFruit(Data.RelicIndex.UnripenedFruit);
                break;
            case Data.RelicIndex.WellRipenedFruit:
                HarvestFruit(Data.RelicIndex.WellRipenedFruit);
                break;
        }
    }

    // [ContextMenu("PlayAnim")]
    // void PlayAnim()
    // {
    //     StartCoroutine(LoopRelic(5));
    // }

    public void InitiateRelicEffect(Data.RelicIndex relicIndex)
    {
        myIndex = relicIndex;
        if (myIndex == Data.RelicIndex.PiggyBank || myIndex == Data.RelicIndex.UnripenedFruit
        || myIndex == Data.RelicIndex.WellRipenedFruit) button.interactable = true;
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
        float percent = f * 100;
        timeText.text = percent.ToString("0.#") + "%";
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

    // 사채업자는 m 변수가 2개라서 추가 문자열이 필요
    public void RefreshEffectInfo(string str, bool isPrefix = false, int m = 0)
    {
        var relicData = GM.data.relicDatas[(int)myIndex];
        if (isPrefix)
            infoText.text = str + relicData.GetEffectInfo(m);
        else
            infoText.text = relicData.GetEffectInfo(m) + str;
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

        int demter = (int)GM.relicManager.demterGrowM;
        int demterNext;

        while (true)
        {
            if (sec == 0)
            {
                anim.SetTrigger("Activate");

                if (myIndex == Data.RelicIndex.ExcavatingFragments)
                {
                    RM.ExcavatingRelic();
                    RefreshEffectInfo(loopLimit - loopCount - 1);
                }
                else if (myIndex == Data.RelicIndex.StrangeSaplings)
                {
                    GM.relicManager.GetRelic(Data.RelicIndex.UnripenedFruit, true);
                    RefreshEffectInfo(loopLimit - loopCount - 1);
                }
                else if (myIndex == Data.RelicIndex.DemterGoddessOfEarth)
                {
                    // 씨앗을 심고 풀에서 빠진 씨앗을 다시 채워주자
                    GM.relicManager.GetRelic(Data.RelicIndex.StrangeSeeds, true);
                    GM.relicDropsSpawner.AddToPool(myIndex);
                    RefreshEffectInfo(loopCount + 1);
                }

                if (++loopCount == loopLimit) break;
            }
            else if (sec < 0) sec = delay - 1;

            timeText.text = sec.ToString();

            yield return Util.wait1sec;
            sec--;

            if (myIndex == Data.RelicIndex.StrangeSaplings)
            {
                // 작물 성장속도 변경시 남은 초 줄어들게
                demterNext = (int)GM.relicManager.demterGrowM;
                if (demter != demterNext)
                {
                    sec = sec * demter / demterNext;
                    delay = delay * demter / demterNext;
                    demter = demterNext;
                }
            }
        }

        GM.relicEffectManager.RemoveRelicEffect(this);
    }

    public IEnumerator LoopInfinite(int delay)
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

    public IEnumerator WaitingRelic(int waitSec)
    {
        int sec = waitSec;
        int demter = (int)GM.relicManager.demterGrowM;
        int demterNext;

        while (gameObject.activeSelf)
        {
            timeText.text = sec.ToString();
            if (sec == 0) break;

            yield return Util.wait1sec;
            sec--;

            if (myIndex == Data.RelicIndex.StrangeSeeds || myIndex == Data.RelicIndex.UnripenedFruit)
            {
                // 작물 성장속도 변경시 남은 초 줄어들게
                demterNext = (int)GM.relicManager.demterGrowM;
                if (demter != demterNext)
                {
                    sec = sec * demter / demterNext;
                    demter = demterNext;
                }
            }
        }

        if (myIndex == Data.RelicIndex.StrangeSeeds)
        {
            GM.relicManager.GetRelic(Data.RelicIndex.StrangeSeeds, false);
            GM.relicManager.GetRelic(Data.RelicIndex.UnripenedFruit, true);
        }
        else if (myIndex == Data.RelicIndex.UnripenedFruit)
        {
            GM.relicManager.GetRelic(Data.RelicIndex.UnripenedFruit, false);
            GM.relicManager.GetRelic(Data.RelicIndex.WellRipenedFruit, true);
        }
        GM.relicEffectManager.RemoveRelicEffect(this);
    }

    int gold, amount, bonus;
    public void MemorizeFruit(int _gold, int _amount, int _bonus)
    {
        gold = _gold;
        amount = _amount;
        bonus = _bonus;
    }

    void HarvestFruit(Data.RelicIndex relicIndex)
    {
        string str = "소환수 " + Util.IntToBonus(bonus) + $" +{amount}%";
        Color color = Color.white;

        switch (bonus)
        {
            case 0: color = new Color(255 / 255f, 51 / 255f, 51 / 255f); break;
            case 1: color = new Color(220 / 255f, 220 / 255f, 0 / 255f); break;
            case 2: color = new Color(0 / 255f, 153 / 255f, 0 / 255f); break;
            case 3: color = new Color(0 / 255f, 102 / 255f, 204 / 255f); break;
            case 4: color = new Color(0 / 255f, 220 / 255f, 220 / 255f); break;
            case 5: color = new Color(255 / 255f, 128 / 255f, 0 / 255f); break;
            case 6: color = new Color(200 / 255f, 0 / 255f, 200 / 255f); break;
        }

        GM.player.StartCoroutine(GM.player.DropCoin(gold, 1));
        GM.player.DisplayText(str, 1 * GM.camMultiplier, color);

        float realBonus = IntToDelegate(bonus) == GM.relicManager.critA ? amount : amount * 0.01f;
        GM.relicManager.AllSummons(IntToDelegate(bonus), realBonus, 1);

        GM.relicEffectManager.RemoveRelicEffect(this);
        GM.relicManager.GetRelic(relicIndex, false);
    }

    RelicManager.StatBonusDelegate IntToDelegate(int bonus)
    {
        switch (bonus)
        {
            case 0: return GM.relicManager.damageM;
            case 1: return GM.relicManager.attackSpeedM;
            case 2: return GM.relicManager.hpM;
            case 3: return GM.relicManager.defenseM;
            case 4: return GM.relicManager.moveSpeedM;
            case 5: return GM.relicManager.critA;
            case 6: return GM.relicManager.modifierA;
        }
        return GM.relicManager.damageM;
    }
}
