using System.Collections;
using System.Collections.Generic;
using TMPro;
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

            case 26: // 황금 수집가
                unitList.attM = 0.03f;
                break;

            case 27: // 황금 검
                StarSummons(2, damageM, plus * 0.2f);
                StarSummons(2, critA, plus * 20);
                break;

            case 29: // 황금의 궁전
                unitList.attM = 0.05f;
                break;

            case 38: // 소환 의식
                unitList.SellRandomUnit();
                unitList.GetRandomUnit();
                break;
            
            case 39: // 우두머리 소환수
                break;

            case 40: // 전설의 소환수
                break;

            case 49: // 알뜰살뜰
                unitList.sellPercent = 0.9f;
                break;

            case 50: // 사채업자
                break;

            case 52: // 투자의 귀재
                unitList.sellPercent = 0.99f;
                break;

            case 53: // 상업의 신, 헤르메스
                unitList.sellPercent = 1.0f;
                break;

            case 66: // 유산
                break;

            case 67: // 동족의 복수
                break;

            case 68: // 끝없는 복수
                break;

            case 69: // 복수의 신, 네메시스
                break;

            case 81: // 페이백
                unitList.flagUpgrade = true;
                break;

            case 82: // 한 번 더
                unitList.flagReroll = 1;
                break;

            case 83: // 무한 동력
                unitList.flagUpgrade = true;
                unitList.flagReroll = 2;
                break;

            case 84: // 팀 유니폼
                break;
            
            case 85: // 대가족
                break;

            case 86: // 부족 사회
                break;

            case 89: // 다시 시작
                unitList.SellAllUnit();
                break;
        }

        ownedRelic[index] += (int)plus;
        if(ownedRelic[index] > 1) print("Owned Relic more than 1 !");
        if(ownedRelic[index] < 0) print("Owned Relic less than 0 !");
    }
}
