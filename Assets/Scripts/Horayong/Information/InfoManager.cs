using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using TMPro;
using System.Dynamic;


public class InfoManager : MonoBehaviour
{
    public GameObject relicPortrait, dpsPanel;
    public Transform scrollViewContent, scrollViewContentDps;
    public GameObject canvas, mainCanvas, popUp, optionCanvas;
    public Material star0, star1, star2;
    public Material[] materialStar0 = new Material[21];
    public Material[] materialStar1 = new Material[21];
    public Material[] materialStar2 = new Material[21];
    public Button dpsButton;
    public TextMeshProUGUI dpsOrTotal;
    public int flag = 0;

    public PopUp popUpScript;

    GameManager GM;

    void Start()
    {
        GM = GameManager.instance;

        dpsButton.onClick.AddListener(() => OnDpsButtonClick());
    }


    void SetImage()
    {
        for (int i = 0; i < Data.relicIndexCount; i++)
        {
            for (int j = 0; j < GM.relicManager.ownedRelic[i]; j++)
            {
                GameObject newImage = Instantiate(relicPortrait, scrollViewContent);
                Transform childTransform = newImage.transform.Find("Image");
                Image portrait = childTransform.GetComponent<Image>();
                portrait.sprite = GM.relicDropsSpawner.sprites[i];
                SetAlphaMouseEventInfo relicInfo = newImage.AddComponent<SetAlphaMouseEventInfo>();
                relicInfo.relicIndex = i;

                if (GM.data.relicDatas[i].grade == Data.RelicGrade.common)
                {
                    portrait.material = GM.lvEvent.commonMaterial;
                }
                else if (GM.data.relicDatas[i].grade == Data.RelicGrade.uncommon)
                {
                    portrait.material = GM.lvEvent.uncommonMaterial;
                }
                else if (GM.data.relicDatas[i].grade == Data.RelicGrade.rare)
                {
                    portrait.material = GM.lvEvent.rareMaterial;
                }
                else if (GM.data.relicDatas[i].grade == Data.RelicGrade.epic)
                {
                    portrait.material = GM.lvEvent.epicMaterial;
                }
                else if (GM.data.relicDatas[i].grade == Data.RelicGrade.legendary)
                {
                    portrait.material = GM.lvEvent.legendaryMaterial;
                }
            }
        }
    }
    public void RemoveImage(Transform content)
    {
        foreach (Transform child in content)
        {
            Destroy(child.gameObject);
        }
    }

    public void SetTotalDamagePanel()
    {
        List<Summon> sortedSummons = GM.playerSummon.summons.OrderByDescending(s => s.totalDamage).ToList();
        float curTime = Time.time;
        dpsOrTotal.text = "TotalDMG";
        for (int i = 0; i < sortedSummons.Count; i++)
        {
            GameObject newImage = Instantiate(dpsPanel, scrollViewContentDps);
            Transform childTransform = newImage.transform.Find("Image").Find("portrait");
            Image portrait = childTransform.GetComponent<Image>();
            int index = (int)sortedSummons[i].curIndex;
            portrait.sprite = GM.shopManager.summonSprite[index];
            if (sortedSummons[i].stat.star == 0)
            {
                //portrait.material = star0;
                portrait.material = materialStar0[index];
            }
            else if (sortedSummons[i].stat.star == 1)
            {
                //portrait.material = star1;
                portrait.material = materialStar1[index];
            }
            else if (sortedSummons[i].stat.star == 2)
            {
                //portrait.material = star2;
                portrait.material = materialStar2[index];
            }

            Transform childTransform2 = newImage.transform.Find("damageBar");
            Transform childTransform3 = childTransform2.transform.Find("damageText");
            Image damageBar = childTransform2.GetComponent<Image>();
            TextMeshProUGUI damageText = childTransform3.GetComponent<TextMeshProUGUI>();

            float summonTime = curTime - sortedSummons[i].summonedTime; // Calculate the time the summon has been active
            //float dps = (summonTime > 0) ? sortedSummons[i].totalDamage / summonTime : 0; // Calculate DPS
            //sortedSummons[i].dps = dps;
            damageText.text = $"총 {summonTime.ToString("F2")} 초 동안\n{sortedSummons[i].totalDamage} 데미지";

            if (sortedSummons[0].totalDamage != 0)
            {
                damageBar.fillAmount = (float)sortedSummons[i].totalDamage / (float)sortedSummons[0].totalDamage;
            }
            else
            {
                damageBar.fillAmount = 0.0f;
            }
        }
    }
    void SetDpsPanel()
    {
        List<Summon> sortedSummons = GM.playerSummon.summons;
        float curTime = Time.time;
        dpsOrTotal.text = "DPS";

        for (int i = 0; i < sortedSummons.Count; i++)
        {
            // float summonTime = curTime - sortedSummons[i].summonedTime; // Calculate the time the summon has been active
            // float dps = (summonTime > 0) ? sortedSummons[i].totalDamage / summonTime : 0; // Calculate DPS
            // sortedSummons[i].dps = dps;
            sortedSummons[i].dps = sortedSummons[i].CalculateDPS();
        }

        sortedSummons = sortedSummons.OrderByDescending(s => s.dps).ToList();

        for (int i = 0; i < sortedSummons.Count; i++)
        {
            GameObject newImage = Instantiate(dpsPanel, scrollViewContentDps);
            Transform childTransform = newImage.transform.Find("Image").Find("portrait");
            Image portrait = childTransform.GetComponent<Image>();
            int index = (int)sortedSummons[i].curIndex;
            portrait.sprite = GM.shopManager.summonSprite[index];

            if (sortedSummons[i].stat.star == 0)
            {
                portrait.material = materialStar0[index];
            }
            else if (sortedSummons[i].stat.star == 1)
            {
                portrait.material = materialStar1[index];
            }
            else if (sortedSummons[i].stat.star == 2)
            {
                portrait.material = materialStar2[index];
            }

            Transform childTransform2 = newImage.transform.Find("damageBar");
            Transform childTransform3 = childTransform2.transform.Find("damageText");
            Image damageBar = childTransform2.GetComponent<Image>();
            TextMeshProUGUI damageText = childTransform3.GetComponent<TextMeshProUGUI>();

            //float summonTime = curTime - sortedSummons[i].summonedTime; // Calculate the time the summon has been active
            //float dps = (summonTime > 0) ? sortedSummons[i].totalDamage / summonTime : 0; // Calculate DPS
            //sortedSummons[i].dps = dps;
            //damageText.text = $"{sortedSummons[i].dps.ToString("F2")} DPS\n{sortedSummons[i].totalDamage} dmg / {(curTime - sortedSummons[i].summonedTime).ToString("F2")} s";
            damageText.text = $"초당 {sortedSummons[i].dps.ToString("F2")} 데미지";

            if (sortedSummons[0].dps != 0)
            {
                damageBar.fillAmount = (float)sortedSummons[i].dps / (float)sortedSummons[0].dps;
            }
            else
            {
                damageBar.fillAmount = 0.0f;
            }
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            ToggleUI();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (canvas.activeSelf == true && GM.optionControl.canvas.activeSelf == false)
                ToggleUI();
            else
                GM.optionControl.ControlOption();
        }
    }
    public void ToggleUI(){
        if(canvas.activeSelf == false && mainCanvas.activeSelf == false && optionCanvas.activeSelf == false){
            canvas.SetActive(true);
            GM.gameStopManager.AddStopUI();
            SetImage();
            if (flag == 0)
            {
                RemoveImage(scrollViewContentDps);
                SetDpsPanel();
            }
            else if (flag == 1)
            {
                RemoveImage(scrollViewContent);
                SetTotalDamagePanel();
            }
            //Time.timeScale = 0.0f;
        }
        else if (canvas.activeSelf == true)
        {
            canvas.SetActive(false);
            GM.gameStopManager.MinusStopUI();
            RemoveImage(scrollViewContent);
            RemoveImage(scrollViewContentDps);
            //Time.timeScale = 1.0f;
        }
        popUp.SetActive(false);
        popUpScript.lockPopUp = false;

    }

    public void OnDpsButtonClick()
    {
        if (flag == 0)
        {
            flag = 1;
            RemoveImage(scrollViewContentDps);
            SetTotalDamagePanel();
        }
        else
        {
            flag = 0;
            RemoveImage(scrollViewContentDps);
            SetDpsPanel();
        }
    }
}
