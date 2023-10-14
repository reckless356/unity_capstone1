using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class UI_Controller : MonoBehaviour
{
    private Button _purchaseButton1;
    private Button _purchaseButton2;
    private Button _purchaseButton3;

    // Start is called before the first frame update
    void Start()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        _purchaseButton1 = root.Q<Button>("p_button1");
        _purchaseButton2 = root.Q<Button>("p_button2");
        _purchaseButton3 = root.Q<Button>("p_button3");

        _purchaseButton1.RegisterCallback<ClickEvent>(purchaseButtonClicked);

    }

    private void purchaseButtonClicked(ClickEvent evt){
        GameObject temp = GameObject.Find("Player");
        GameObject temp2 = temp.GetComponent<PlayerSummon>().summonPrefab1;
        temp.GetComponent<PlayerSummon>().AddSummon(temp2);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
