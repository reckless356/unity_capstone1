using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ContextTester : MonoBehaviour
{
    public GameManager GM;
    public Data.RelicGrade grade;

    [ContextMenu("Test one")]
    void TestOne()
    {
        int randomRelic = GM.relicDropsSpawner.GetRandomRelic(grade);
        GM.relicDropsSpawner.SpawnRelic(randomRelic, transform.position);
    }
}
