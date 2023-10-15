using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Shop_Controller : MonoBehaviour
{
    // Start is called before the first frame update
    
    private Button p_button1, p_button2, p_button3;
    public Label Level_text, gold_text;
    public int gold = 100;
    void Start()
    {   
        var root = GetComponent<UIDocument>().rootVisualElement;
        
        p_button1 = root.Q<Button>("p_button1");
        p_button2 = root.Q<Button>("p_button2");
        p_button3 = root.Q<Button>("p_button3");
        Level_text = root.Q<Label>("Level");
        gold_text = root.Q<Label>("gold");
        gold_text.text = gold.ToString();



        p_button1.RegisterCallback<ClickEvent>(P_buttonClicked1);
        p_button2.RegisterCallback<ClickEvent>(P_buttonClicked2);
        p_button3.RegisterCallback<ClickEvent>(P_buttonClicked3);
    }

    private void P_buttonClicked1(ClickEvent evt){
        PlayerSummon temp = GameObject.Find("Player").GetComponent<PlayerSummon>();
        temp.AddSummon(temp.summonPrefabs[0]);
        gold -= 2;
        gold_text.text = gold.ToString();
    }
    private void P_buttonClicked2(ClickEvent evt){
        PlayerSummon temp = GameObject.Find("Player").GetComponent<PlayerSummon>();
        temp.AddSummon(temp.summonPrefabs[1]);
        gold -= 2;
        gold_text.text = gold.ToString();
    }
    private void P_buttonClicked3(ClickEvent evt){
        PlayerSummon temp = GameObject.Find("Player").GetComponent<PlayerSummon>();
        temp.AddSummon(temp.summonPrefabs[0]);
        gold -= 2;
        gold_text.text = gold.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
