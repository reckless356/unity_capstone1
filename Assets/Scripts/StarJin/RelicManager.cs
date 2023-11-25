using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public partial class RelicManager : MonoBehaviour
{
    public int[] ownedRelic = new int[Data.LastRelicIndex];
    float plus;

    void CheckCombineFormula(int index)
    {
        List<int> formula = GM.data.relicDatas[index].combines;

        // 조합식이 없으면 조합 불가능한 유물
        // 조합식이 1개면 해당 인덱스 유물에 조합식이 들어있다
        if (formula.Count == 0) return;
        else if (formula.Count == 1)
        {
            if (ownedRelic[formula[0]] <= 0) return;
            formula = GM.data.relicDatas[formula[0]].combines;
        }

        // 조합 재료가 전부 있는지 확인
        for (int i = 0; i < formula.Count - 1; i++)
        {
            if (ownedRelic[formula[i]] <= 0) return;
        }

        // 전부 있다면 재료를 모두 잃고 조합 유물을 얻는다
        for (int i = 0; i < formula.Count - 1; i++)
        {
            GetRelic(formula[i], false);
        }
        GetRelic(formula[formula.Count - 1], true);
    }

    public void GetRelic(int index, bool get = true)
    {
        // 두번째 매개변수가 false라면 유물을 잃는 것
        // ex) 정보를 갱신해야 할때, 조합 재료로 쓰여서 조합되었을때
        plus = get ? 1 : -1;

        if (get) print($"Get Relic {index}");
        else print($"Loss Relic {index}");

        switch (index)
        {
            // case 3 to case 90

            case 3: // 바람 부츠
                AllSummons(moveSpeedM, 0.2f);
                break;
            case 4: // 바람 장갑
                AllSummons(attackSpeedM, 0.1f);
                break;
            case 5: // 바람의 가호
                AllSummons(moveSpeedM, 0.25f);
                AllSummons(attackSpeedM, 0.25f);
                break;
            case 6: // 하트 젤리
                AllSummons(hpM, 0.15f);
                break;
            case 7: // 하트 다이아몬드
                AllSummons(hpM, 0.4f);
                break;
            case 8: // 생명의 팔찌
                AllSummons(regenM, 0.4f);
                break;
            case 9: // 생명의 가호
                AllSummons(hpM, 0.6f);
                AllSummons(regenM, 0.6f);
                break;
            case 10: // 목검
                AllSummons(damageM, 0.10f);
                break;
            case 11: // 롱소드
                AllSummons(damageM, 0.25f);
                break;
            case 12: // 엑스칼리버
                AllSummons(damageM, 0.60f);
                break;
            case 13: // 바늘
                AllSummons(damageA, 6);
                break;
            case 14: // 장창
                AllSummons(damageA, 18);
                break;
            case 15: // 롱기누스의 창
                AllSummons(damageA, 50);
                break;
            case 16: // 나무 방패
                AllSummons(defenseA, 1);
                break;
            case 17: // 강철 방패
                AllSummons(defenseA, 2);
                TypeSummons(Data.SummonType.melee, defenseA, 1);
                break;
            case 18: // 아이기스
                AllSummons(defenseA, 5);
                TypeSummons(Data.SummonType.melee, defenseA, 3);
                break;
            case 19: // 전쟁의 신, 아레스
                AllSummons(damageM, 1.00f);
                AllSummons(damageA, 80);
                AllSummons(defenseA, 6);
                TypeSummons(Data.SummonType.melee, defenseA, 4);
                break;
            case 20: // 고무 망치
                TypeSummons(Data.SummonType.melee, powerM, 0.25f);
                break;
            case 21: // 고무 화살
                TypeSummons(Data.SummonType.ranger, powerM, 0.75f);
                break;
            case 22: // 탄성 장비
                TypeSummons(Data.SummonType.melee, powerM, 0.30f);
                TypeSummons(Data.SummonType.ranger, powerM, 0.90f);
                TypeSummons(Data.SummonType.flight, powerM, 0.30f);
                break;
            case 23: // 레이저 포인터
                AllSummons(critA, 10);
                break;
            case 24: // 저격 스코프
                AllSummons(critDamageA, 60);
                break;
            case 25: // 스나이퍼
                AllSummons(critA, 15);
                AllSummons(critDamageA, 75);
                break;

            case 26: // 황금 수집가
                unitList.attM = 0.03f;
                break;

            case 27: // 황금 검
                StarSummons(2, damageM, 0.20f);
                StarSummons(2, critA, 20);
                break;
            case 28: // 황금 갑옷
                StarSummons(2, hpM, 0.30f);
                StarSummons(2, defenseM, 0.30f);
                break;

            case 29: // 황금의 궁전
                StarSummons(2, critA, 40);
                StarSummons(2, hpM, 0.40f);
                StarSummons(2, defenseM, 0.40f);
                unitList.attM = 0.05f;
                break;

            case 30: // 선봉대
                TypeSummons(Data.SummonType.melee, hpM, 0.30f);
                TypeSummons(Data.SummonType.melee, defenseM, 0.30f);
                break;
            case 31: // 저격수
                TypeSummons(Data.SummonType.ranger, critA, 0.25f);
                break;
            case 32: // 정찰대
                TypeSummons(Data.SummonType.flight, moveSpeedM, 0.20f);
                TypeSummons(Data.SummonType.flight, attackSpeedM, 0.20f);
                break;
            case 33: // 완벽한 팀워크
                AllSummons(hpM, 0.30f);
                AllSummons(defenseM, 0.30f);
                AllSummons(critA, 0.25f);
                AllSummons(moveSpeedM, 0.20f);
                AllSummons(attackSpeedM, 0.20f);
                break;
            case 34: // 작은 거인
                CostSummons(1, hpM, 0.60f);
                CostSummons(2, hpM, 0.40f);
                CostSummons(3, hpM, 0.20f);
                break;
            case 35: // 작은 갑옷
                CostSummons(1, defenseA, 4);
                CostSummons(2, defenseA, 2);
                CostSummons(3, defenseA, 1);
                break;

            case 36: // 작은 식량
                // 인구 감소
                break;

            case 37: // 소인국
                CostSummons(1, hpM, 1.00f);
                CostSummons(2, hpM, 0.50f);
                CostSummons(3, hpM, 0.25f);
                CostSummons(1, defenseA, 6);
                CostSummons(2, defenseA, 4);
                CostSummons(3, defenseA, 2);
                // 인구 감소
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

        if (get) CheckCombineFormula(index);
        ownedRelic[index] += (int)plus;

        // 일단은 정보 갱신을 위해 반복 호출되면서 여러개가 드랍될 아이템은 없음
        if (get) GM.data.relicDatas[index].dropNum--;
        if (ownedRelic[index] > 1) print("Owned Relic more than 1 !");
        if (ownedRelic[index] < 0) print("Owned Relic less than 0 !");
    }
}
