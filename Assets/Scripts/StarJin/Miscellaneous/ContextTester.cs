using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ContextTester : MonoBehaviour
{
    public GameManager GM;
    public Data.RelicGrade grade;

    [ContextMenu("SpawnRandomRelic")]
    void Test1()
    {
        var relicList = GM.relicDropsSpawner.GetRandomRelic(grade, 1);
        var randomRelic = relicList[0];
        GM.relicDropsSpawner.SpawnRelic((Data.RelicIndex)randomRelic, transform.position);
    }

    public Data.RelicIndex relicIndex;
    [ContextMenu("GetRelic")]
    public void GetRelic()
    {
        GM.relicManager.GetRelic(relicIndex, true);
    }

    public int showMeTheMoney;
    [ContextMenu("ShowMeTheMoney")]
    void ShowMeTheMoney()
    {
        GM.player.StartCoroutine(GM.player.DropCoin(showMeTheMoney, 1));
    }
}
