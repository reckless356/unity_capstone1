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
    public GameObject combineResult;
    public GameObject[] combineIngredient = new GameObject[2];
    public Image[] combineIngredientSprite = new Image[2];
    public int[] combineIndex = new int[3];
    public Image combineResultSprite;

    public TextMeshProUGUI combineName;
    public GameObject combineNamePanel;
    public bool isInformation = false;

    GameManager GM;

    public void SetSelf(int index)
    {
        GM = GameManager.instance;

        portrait.sprite = GM.relicDropsSpawner.sprites[index];
        if (GM.data.relicDatas[index].grade == Data.RelicGrade.common)
        {
            relicGrade.text = "Common";
            relicGrade.color = GM.lvEvent.commonColor;
            portrait.material = GM.lvEvent.commonMaterial;
        }
        else if (GM.data.relicDatas[index].grade == Data.RelicGrade.uncommon)
        {
            relicGrade.text = "Uncommon";
            relicGrade.color = GM.lvEvent.uncommonColor;
            portrait.material = GM.lvEvent.uncommonMaterial;
        }
        else if (GM.data.relicDatas[index].grade == Data.RelicGrade.rare)
        {
            relicGrade.text = "Rare";
            relicGrade.color = GM.lvEvent.rareColor;
            portrait.material = GM.lvEvent.rareMaterial;
        }
        else if (GM.data.relicDatas[index].grade == Data.RelicGrade.epic)
        {
            relicGrade.text = "Epic";
            relicGrade.color = GM.lvEvent.epicColor;
            portrait.material = GM.lvEvent.epicMaterial;
        }
        else if (GM.data.relicDatas[index].grade == Data.RelicGrade.legendary)
        {
            relicGrade.text = "Legendary";
            relicGrade.color = GM.lvEvent.legendaryColor;
            portrait.material = GM.lvEvent.legendaryMaterial;
        }

        if (isInformation)
        {
            relicName.text = GM.data.relicDatas[index].OwnedName();
            relicInfo.text = GM.data.relicDatas[index].GetInfoN(1);
        }
        else
        {
            relicName.text = GM.data.relicDatas[index].Name;
            relicInfo.text = GM.data.relicDatas[index].GetInfoN();
        }

        var combineList = GM.relicManager.GetCombineFormula((Data.RelicIndex)index);
        if (combineList != null)
        {
            if (combineList.Count == 3)
            {
                combineResult.SetActive(true);
                combineIngredient[0].SetActive(true);
                combineIngredient[1].SetActive(false);
            }
            else if (combineList.Count == 4)
            {
                combineResult.SetActive(true);
                combineIngredient[0].SetActive(true);
                combineIngredient[1].SetActive(true);
            }
            for (int i = 0; i < combineList.Count - 1; i++)
            {
                if (combineList[i] == index)
                {
                    combineList[i] = -1;
                    break;
                }
            }
            int j = 0;
            for (int i = 0; i < combineList.Count - 1; i++)
            {
                if (combineList[i] != -1)
                {
                    combineIngredientSprite[j].sprite = GM.relicDropsSpawner.sprites[combineList[i]];
                    combineIngredientSprite[j].color = new Color(0.4f, 0.4f, 0.4f, 1);
                    if (GM.relicManager.ownedRelic[combineList[i]] != 0)
                    {
                        if (isInformation == true)
                        {
                            if (combineList[i] != index)
                            {
                                combineIngredientSprite[j].color = Color.white;
                            }
                        }
                        else
                        {
                            combineIngredientSprite[j].color = Color.white;
                        }
                    }
                    combineIndex[j] = combineList[i];
                    if (GM.data.relicDatas[combineList[i]].grade == Data.RelicGrade.common)
                    {
                        combineIngredientSprite[j].material = GM.lvEvent.commonMaterial;
                    }
                    else if (GM.data.relicDatas[combineList[i]].grade == Data.RelicGrade.uncommon)
                    {
                        combineIngredientSprite[j].material = GM.lvEvent.uncommonMaterial;
                    }
                    else if (GM.data.relicDatas[combineList[i]].grade == Data.RelicGrade.rare)
                    {
                        combineIngredientSprite[j].material = GM.lvEvent.rareMaterial;
                    }
                    else if (GM.data.relicDatas[combineList[i]].grade == Data.RelicGrade.epic)
                    {
                        combineIngredientSprite[j].material = GM.lvEvent.epicMaterial;
                    }
                    else if (GM.data.relicDatas[combineList[i]].grade == Data.RelicGrade.legendary)
                    {
                        combineIngredientSprite[j].material = GM.lvEvent.legendaryMaterial;
                    }
                    j++;
                }
            }
            if (GM.data.relicDatas[combineList[combineList.Count - 1]].grade == Data.RelicGrade.common)
            {
                combineResultSprite.material = GM.lvEvent.commonMaterial;
            }
            else if (GM.data.relicDatas[combineList[combineList.Count - 1]].grade == Data.RelicGrade.uncommon)
            {
                combineResultSprite.material = GM.lvEvent.uncommonMaterial;
            }
            else if (GM.data.relicDatas[combineList[combineList.Count - 1]].grade == Data.RelicGrade.rare)
            {
                combineResultSprite.material = GM.lvEvent.rareMaterial;
            }
            else if (GM.data.relicDatas[combineList[combineList.Count - 1]].grade == Data.RelicGrade.epic)
            {
                combineResultSprite.material = GM.lvEvent.epicMaterial;
            }
            else if (GM.data.relicDatas[combineList[combineList.Count - 1]].grade == Data.RelicGrade.legendary)
            {
                combineResultSprite.material = GM.lvEvent.legendaryMaterial;
            }
            combineIndex[2] = combineList[combineList.Count - 1];

        }
        else
        {
            combineResult.SetActive(false);
            combineIngredient[0].SetActive(false);
            combineIngredient[1].SetActive(false);
        }
    }
}
