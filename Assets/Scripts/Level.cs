using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour
{
    // Start is called before the first frame update

    GameManager GM;
    ShopController shopController;
    PlayerData playerData;
    LevelUpEvent levelUpEvent;
    LVEvent lVEvent;
    ShopManager shopManager;

    public int maxExp = 10, curExp = 0;
    void Start()
    {
        GM = GameManager.instance;
        playerData = GameManager.instance.playerData;
        shopController = GameManager.instance.shopController;
        shopManager = GameManager.instance.shopManager;
        levelUpEvent = GameManager.instance.levelUpEvent;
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
