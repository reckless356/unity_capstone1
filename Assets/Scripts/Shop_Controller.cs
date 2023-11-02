using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Shop_Controller : MonoBehaviour
{
    private Button p_button1, p_button2, p_button3;
    public Label Level_text, gold_text;

    PlayerData playerData;

    void Start()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        playerData = GameManager.instance.playerData;

        p_button1 = root.Q<Button>("p_button1");
        p_button2 = root.Q<Button>("p_button2");
        p_button3 = root.Q<Button>("p_button3");
        Level_text = root.Q<Label>("Level");
        gold_text = root.Q<Label>("gold");
        gold_text.text = playerData.gold.ToString();

        p_button1.RegisterCallback<ClickEvent>(P_buttonClicked1);
        p_button2.RegisterCallback<ClickEvent>(P_buttonClicked2);
        p_button3.RegisterCallback<ClickEvent>(P_buttonClicked3);
    }

    /// <summary> UI의 정보를 갱신 </summary>
    public void Refresh()
    {
        //gold_text.text = playerData.gold.ToString();
    }


    private void P_buttonClicked1(ClickEvent evt)
    {
        PlayerSummon temp = GameObject.Find("Player").GetComponent<PlayerSummon>();
        temp.AddSummon(PoolManager.PoolIndex.meleeSummon);
        playerData.gold -= 2;
        gold_text.text = playerData.gold.ToString();
    }
    private void P_buttonClicked2(ClickEvent evt)
    {
        PlayerSummon temp = GameObject.Find("Player").GetComponent<PlayerSummon>();
        temp.AddSummon(PoolManager.PoolIndex.rangerSummon);
        playerData.gold -= 2;
        gold_text.text = playerData.gold.ToString();
    }
    private void P_buttonClicked3(ClickEvent evt)
    {
        PlayerSummon temp = GameObject.Find("Player").GetComponent<PlayerSummon>();
        temp.AddSummon(PoolManager.PoolIndex.flightSummon);
        playerData.gold -= 2;
        gold_text.text = playerData.gold.ToString();
    }

    // Update is called once per frame
    void Update()
    {

    }
}
