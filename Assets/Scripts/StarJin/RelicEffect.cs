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

    public Data.RelicIndex myIndex;
    public Image relicImage, shadowImage;

    void Awake()
    {
        GM = GameManager.instance;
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

    // [ContextMenu("PlayAnim")]
    // void PlayAnim()
    // {
    //     StartCoroutine(LoopRelic(5));
    // }

    public void InitiateRelicEffect(Data.RelicIndex relicIndex)
    {
        myIndex = relicIndex;
        relicImage.sprite = GM.relicDropsSpawner.sprites[(int)relicIndex];
        shadowImage.sprite = GM.relicDropsSpawner.sprites[(int)relicIndex];

        var relicData = GM.data.relicDatas[(int)relicIndex];
        var grade = relicData.grade;
        relicImage.material = GM.relicDropsSpawner.gradeMaterials[(int)grade];
        shadowImage.material = GM.relicDropsSpawner.gradeMaterials[(int)grade];

        infoText.text = relicData.effectInfo;
    }

    public void RefreshEffectPercent(float f, int m = 0)
    {
        timeText.text = $"{f * 100}%";
        RefreshEffectInfo(m);
    }

    public void RefreshEffectInfo(int m = 0)
    {
        var relicData = GM.data.relicDatas[(int)myIndex];
        infoText.text = relicData.GetEffectInfo(m);
    }

    public IEnumerator LoopRelic(int delay, int loopLimit = -1)
    {
        int sec = delay;
        int loopCount = 0;

        while (true)
        {
            if (sec == 0)
            {
                anim.SetTrigger("Activate");
                if (++loopCount == loopLimit) break;
            }
            else if (sec < 0) sec = delay - 1;

            timeText.text = sec.ToString();

            yield return Util.wait1sec;
            sec--;
        }

        GM.relicEffectManager.RemoveRelicEffect(this);
    }

    public IEnumerator TimeLimitRelic(int limit)
    {
        int sec = limit;
        anim.SetTrigger("Activate");

        while (gameObject.activeSelf)
        {
            if (sec < 0) break;

            timeText.text = sec.ToString();

            yield return Util.wait1sec;
            sec--;
        }
    }
}
