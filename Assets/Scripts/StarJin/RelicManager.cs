using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class RelicManager : MonoBehaviour
{
    public const int LastRelicIndex = 90;
    public int[] ownedRelic = new int[LastRelicIndex];

    public void GetRelic(int index, bool get = true)
    {
        // 두번째 매개변수가 false라면 유물을 잃는 것
        // 혹은 정보를 갱신해야 할때 (잃었다가 다시 얻기)
        float plus = get ? 1 : -1;

        switch (index)
        {
            // case 3 to case 90

            case 3: // 바람 부츠
                AllSummons(moveSpeedM, plus * 0.2f);
                break;
            case 4: // 바람 장갑
                AllSummons(attackSpeedM, plus * 0.1f);
                break;

            case 6: // 하트 젤리
                AllSummons(hpM, plus * 0.1f);
                break;

            case 20: // 고무 망치
                TypeSummons(Data.SummonType.melee, powerM, plus * 0.25f);
                break;

            case 27: // 황금 검
                StarSummons(2, damageM, plus * 0.2f);
                StarSummons(2, critA, plus * 20);
                break;
        }

        ownedRelic[index] += (int)plus;
        if(ownedRelic[index] > 1) print("Owned Relic more than 1 !");
        if(ownedRelic[index] < 0) print("Owned Relic less than 0 !");
    }
}
