using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Linq;


public class GetRelicEffect : MonoBehaviour
{
    public Transform parent;
    public GameObject relicpanel;
    public Queue<GetRelicAnimation> myQueue = new Queue<GetRelicAnimation>();
    public bool destroyFlag = false;

    GameManager GM;
    void Start()
    {
        GM = GameManager.instance;
    }

    public void AddRelic(int index){
        GameObject newPanel = Instantiate(relicpanel, parent);
        GetRelicAnimation myScript = newPanel.GetComponent<GetRelicAnimation>();
        Transform temp = newPanel.transform.Find("Image").Find("PortraitPanel");
        Transform childTransform = temp.transform.Find("RelicPortrait");
        Image portrait = childTransform.GetComponent<Image>();
        childTransform = temp.transform.Find("RelicName");
        TextMeshProUGUI relicName = childTransform.GetComponent<TextMeshProUGUI>();
        childTransform = temp.transform.Find("Grade");
        TextMeshProUGUI grade = childTransform.GetComponent<TextMeshProUGUI>();

        temp = newPanel.transform.Find("Image").Find("InfoPanel");
        childTransform = temp.transform.Find("Info");
        TextMeshProUGUI info = childTransform.GetComponent<TextMeshProUGUI>();

        if(GM.data.relicDatas[index].grade == Data.RelicGrade.common){
            portrait.material = GM.lvEvent.commonMaterial;
            grade.text = "Common";
            grade.color = GM.lvEvent.commonColor;
        }else if(GM.data.relicDatas[index].grade == Data.RelicGrade.uncommon){
            portrait.material = GM.lvEvent.uncommonMaterial;
            grade.text = "Uncommon";
            grade.color = GM.lvEvent.uncommonColor;
        }else if(GM.data.relicDatas[index].grade == Data.RelicGrade.rare){
            portrait.material = GM.lvEvent.rareMaterial;
            grade.text = "Rare";
            grade.color = GM.lvEvent.rareColor;
        }else if(GM.data.relicDatas[index].grade == Data.RelicGrade.epic){
            portrait.material = GM.lvEvent.epicMaterial;
            grade.text = "Epic";
            grade.color = GM.lvEvent.epicColor;
        }else if(GM.data.relicDatas[index].grade == Data.RelicGrade.legendary){
            portrait.material = GM.lvEvent.legendaryMaterial;
            grade.text = "Legendary";
            grade.color = GM.lvEvent.legendaryColor;
        } 

        portrait.sprite = GM.relicDropsSpawner.sprites[index];
        relicName.text = GM.data.relicDatas[index].OwnedName();
        info.text = GM.data.relicDatas[index].GetInfoN(1);

        myScript.time = (GM.data.relicDatas[index].info.Length / 25) + 1;
        
        EnqueueItem(myScript);
        if(myQueue.Count == 1){
            StartFirstAnimation();
        }
    }
    public void StartFirstAnimation(){
        if(myQueue.Count != 0){
            StartCoroutine(myQueue.Peek().Animation());
        }
    }
    public void EnqueueItem(GetRelicAnimation item)
    {
        myQueue.Enqueue(item);
    }

    public void DequeueItem()
    {
        if (myQueue.Count > 0)
        {
            GetRelicAnimation dequeuedItem = myQueue.Dequeue();
            
        }
    }
    
}
