using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;


public class GetRelicEffect : MonoBehaviour
{
    public Transform parent;
    public GameObject relicpanel;

    GameManager GM;
    void Start()
    {
        GM = GameManager.instance;
    }

    public void AddRelic(int index){
        GameObject newPanel = Instantiate(relicpanel, parent);
        Transform temp = newPanel.transform.Find("Image");
        Transform childTransform = temp.transform.Find("RelicPortrait");
        Image portrait = childTransform.GetComponent<Image>();
        Transform childTransform2 = temp.transform.Find("RelicName");
        TextMeshProUGUI relicName = childTransform2.GetComponent<TextMeshProUGUI>();

        if(GM.data.relicDatas[index].grade == Data.RelicGrade.common){
            portrait.material = GM.lvEvent.commonMaterial;
        }else if(GM.data.relicDatas[index].grade == Data.RelicGrade.uncommon){
            portrait.material = GM.lvEvent.uncommonMaterial;
        }else if(GM.data.relicDatas[index].grade == Data.RelicGrade.rare){
            portrait.material = GM.lvEvent.rareMaterial;
        }else if(GM.data.relicDatas[index].grade == Data.RelicGrade.epic){
            portrait.material = GM.lvEvent.epicMaterial;
        }else if(GM.data.relicDatas[index].grade == Data.RelicGrade.legendary){
            portrait.material = GM.lvEvent.legendaryMaterial;
        } 

        portrait.sprite = GM.relicDropsSpawner.sprites[index];
        relicName.text = GM.data.relicDatas[index].name;
    }
}
