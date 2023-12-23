using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Text.RegularExpressions;
using System;
using TMPro;
using System.Dynamic;

public class SetSummonPopUp : MonoBehaviour
{
    public TextMeshProUGUI summonName, summonInfo, summonInfo2;
    public TextMeshProUGUI hp, defense, attack, atkSpeed, speed, critical;
    public Image portrait;
    GameManager GM;
    public void SetSelf(int index){
        GM = GameManager.instance;
        double attackSpeedF = Math.Round(GM.data.summonDatas[index].star[0].attackSpeed, 2);
        portrait.sprite = GM.shopManager.summonSprite[index];
        summonName.text = GM.data.summonDatas[index].star[0].name;
        summonInfo.text = GM.data.summonDatas[index].star[0].info.Replace("\\n", "\n");
        summonInfo2.text = GM.data.summonDatas[index].star[0].starBonus.Replace("\\n", "\n");
        hp.text = GM.data.summonDatas[index].star[0].hp.ToString();
        defense.text = GM.data.summonDatas[index].star[0].defense.ToString();
        attack.text = GM.data.summonDatas[index].star[0].damage.ToString();
        atkSpeed.text = attackSpeedF.ToString();
        speed.text = GM.data.summonDatas[index].star[0].moveSpeed.ToString("F2");
        var _crit = GM.data.summonDatas[index].star[0].crit;
        if (_crit < 0) _crit = 0;
        critical.text = _crit.ToString();
    }
}
