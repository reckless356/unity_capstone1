using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Dynamic;
public class SetRelicPanel : MonoBehaviour
{
    public Image portrait;
    public TextMeshProUGUI relicName;
    public TextMeshProUGUI relicGrade;
    public TextMeshProUGUI relicInfo;
    public TextMeshProUGUI combineResultText;
    public Transform[] combineIngredient = new Transform[2];
    public Image[] combineIngredientSprite = new Image[2];

    GameManager GM;

    public void SetSelf(int index){
        GM = GameManager.instance;

        portrait.sprite = GM.relicDropsSpawner.sprites[index];
        relicName.text = GM.data.relicDatas[index].name;
        if(GM.data.relicDatas[index].grade == Data.RelicGrade.common){
            relicGrade.text = "Common";
            relicGrade.color = GM.lvEvent.commonColor;
            portrait.material = GM.lvEvent.commonMaterial;
        }else if(GM.data.relicDatas[index].grade == Data.RelicGrade.uncommon){
            relicGrade.text = "Uncommon";
            relicGrade.color = GM.lvEvent.uncommonColor;
            portrait.material = GM.lvEvent.uncommonMaterial;
        }else if(GM.data.relicDatas[index].grade == Data.RelicGrade.rare){
            relicGrade.text = "Rare";
            relicGrade.color = GM.lvEvent.rareColor;
            portrait.material = GM.lvEvent.rareMaterial;
        }else if(GM.data.relicDatas[index].grade == Data.RelicGrade.epic){
            relicGrade.text = "Epic";
            relicGrade.color = GM.lvEvent.epicColor;
            portrait.material = GM.lvEvent.epicMaterial;
        }else if(GM.data.relicDatas[index].grade == Data.RelicGrade.legendary){
            relicGrade.text = "Legendary";
            relicGrade.color = GM.lvEvent.legendaryColor;
            portrait.material = GM.lvEvent.legendaryMaterial;
        }

        relicInfo.text = GM.data.relicDatas[index].GetInfo();

    }
}
