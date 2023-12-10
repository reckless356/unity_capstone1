using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour
{
    // Start is called before the first frame update

    GameManager GM;
    PlayerData playerData;
    LVEvent lVEvent;
    ShopManager shopManager;

    public int maxExp = 10, curExp = 0;
    void Start()
    {
        GM = GameManager.instance;
        playerData = GameManager.instance.playerData;
        shopManager = GameManager.instance.shopManager;
        lVEvent = GameManager.instance.lvEvent;
    }

    public void GetExp(){
        curExp++;
        if(curExp == maxExp){
            curExp = 0;  
            LevelUP();
        }
        //shopController.Refresh();
    }

    public void LevelUP(){
        playerData.level++;
        if (GM.relicManager.isEmptyRelic) GM.relicManager.UpdateEmptyPopulation();

        //levelUpEvent.ActivateEventUI();
        lVEvent.ActiveLevelUpUI();
        GM.playerData.LevelUpPlayerStat();
        shopManager.Refresh();
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
