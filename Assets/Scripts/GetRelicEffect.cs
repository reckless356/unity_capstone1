using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;


public class GetRelicEffect : MonoBehaviour
{
    public Transform parent;
    public GameObject relicpanel;
    public int stack = 0;

    GameManager GM;
    void Start()
    {
        GM = GameManager.instance;
    }

    public void AddRelic(int index){
        stack += 3;
        GameObject newPanel = Instantiate(relicpanel, parent);
        Transform temp = newPanel.transform.Find("Image").Find("PortraitPanel");
        Transform childTransform = temp.transform.Find("RelicPortrait");
        Image portrait = childTransform.GetComponent<Image>();
        childTransform = temp.transform.Find("RelicName");
        TextMeshProUGUI relicName = childTransform.GetComponent<TextMeshProUGUI>();
        childTransform = temp.transform.Find("Grade");
        TextMeshProUGUI grade = childTransform.GetComponent<TextMeshProUGUI>();

        temp = newPanel.transform.Find("Image").Find("InfoPanel");
        childTransform = temp.transform.Find("Info");
        TextMeshProUGUI info = childTransform.GetComponent<TextMeshProUGUI>();

        if(GM.data.relicDatas[index].grade == Data.RelicGrade.common){
            portrait.material = GM.lvEvent.commonMaterial;
            grade.text = "Common";
            grade.color = GM.lvEvent.commonColor;
        }else if(GM.data.relicDatas[index].grade == Data.RelicGrade.uncommon){
            portrait.material = GM.lvEvent.uncommonMaterial;
            grade.text = "Uncommon";
            grade.color = GM.lvEvent.uncommonColor;
        }else if(GM.data.relicDatas[index].grade == Data.RelicGrade.rare){
            portrait.material = GM.lvEvent.rareMaterial;
            grade.text = "Rare";
            grade.color = GM.lvEvent.rareColor;
        }else if(GM.data.relicDatas[index].grade == Data.RelicGrade.epic){
            portrait.material = GM.lvEvent.epicMaterial;
            grade.text = "Epic";
            grade.color = GM.lvEvent.epicColor;
        }else if(GM.data.relicDatas[index].grade == Data.RelicGrade.legendary){
            portrait.material = GM.lvEvent.legendaryMaterial;
            grade.text = "Legendary";
            grade.color = GM.lvEvent.legendaryColor;
        } 

        portrait.sprite = GM.relicDropsSpawner.sprites[index];
        relicName.text = GM.data.relicDatas[index].name;
        info.text = GM.data.relicDatas[index].info;
    }
}
