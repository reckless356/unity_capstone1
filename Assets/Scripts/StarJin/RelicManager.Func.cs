using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class RelicManager : MonoBehaviour
{
    IEnumerator silverMineCoroutine;
    IEnumerator SilverMine(int delay)
    {
        while (true)
        {
            yield return new WaitForSeconds(delay);

            foreach (var summon in GM.playerSummon.summons)
            {
                if (summon.stat.star == 1)
                {
                    summon.DropCoin(1, 1);
                }
            }
        }
    }

    IEnumerator goldenMineCoroutine;
    IEnumerator GoldenMine(int delay)
    {
        while (true)
        {
            yield return new WaitForSeconds(delay);

            foreach (var summon in GM.playerSummon.summons)
            {
                if (summon.stat.star == 2)
                {
                    summon.DropCoin(1, 1);
                    print("goldmine");
                }
            }
        }
    }
}
