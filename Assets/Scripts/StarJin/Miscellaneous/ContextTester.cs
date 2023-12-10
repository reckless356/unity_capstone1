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
        int randomRelic = GM.relicDropsSpawner.GetRandomRelic(grade);
        GM.relicDropsSpawner.SpawnRelic(randomRelic, transform.position);
    }

    public Data.RelicIndex relicIndex;
    [ContextMenu("GetRelic")]
    public void GetRelic()
    {
        GM.relicManager.GetRelic(relicIndex);
    }

    public int showMeTheMoney;
    [ContextMenu("ShowMeTheMoney")]
    void ShowMeTheMoney()
    {
        GM.player.StartCoroutine(GM.player.DropCoin(showMeTheMoney, 1));
    }
}
