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

        portrait.sprite = GM.relicDropsSpawner.sprites[index];
        relicName.text = GM.data.relicDatas[index].name;
    }
}
