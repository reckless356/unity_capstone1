using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour
{
    // Start is called before the first frame update

    ShopController shopController;
    PlayerData playerData;
    LevelUpEvent levelUpEvent;

    public int maxExp = 10, curExp = 0;
    void Start()
    {
        playerData = GameManager.instance.playerData;
        shopController = GameManager.instance.shop_Controller;
        levelUpEvent = GameManager.instance.levelUpEvent;
    }

    public void GetExp(){
        curExp++;
        if(curExp == maxExp){
            curExp = 0;  
            LevelUP();
        }
        shopController.Refresh();
    }

    public void LevelUP(){
        playerData.level++;
        
        levelUpEvent.ActivateEventUI();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
