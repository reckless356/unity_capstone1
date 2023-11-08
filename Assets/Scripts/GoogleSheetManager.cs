using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System;
using System.Linq;

public class GoogleSheetManager : MonoBehaviour
{
    const string URL = "https://docs.google.com/spreadsheets/d/18CDFxA0ZAAJ3k23Ybhf2DKkVL2y8r6ymI18BTh7Od4U/export?format=tsv&gid=0&range=A1:T22";
    public Data data;

    IEnumerator Start()
    {
        this.data = GameManager.instance.data;

        UnityWebRequest www = UnityWebRequest.Get(URL);
        yield return www.SendWebRequest();

        string tsv = www.downloadHandler.text;
        SheetToSummonData(tsv);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.U))
        {
            data.summonDatas[0].star[0].cost = 100;
        }
    }

    // // Sheet 정보를 Data로 저장
    // void SheetToSummonData(string tsv)
    // {
    //     string[] rows = tsv.Split('\n');
    //     int rowSize = rows.Length;
    //     int columnSize = rows[0].Split('\t').Length;

    //     if (rowSize != Data.summonIndexCount)
    //         print("GoogleSheetSize != Data.summonIndexCount\n");

    //     for (int i = 0; i < rowSize; i++)
    //     {
    //         Data.SummonData rowData = data.summonDatas[i];

    //         string[] column = rows[i].Split('\t');

    //         rowData.star[0].cost = int.Parse(column[0]);
    //         // name = column[1]
    //         rowData.star[0].type = (Data.SummonType)int.Parse(column[2]);
    //         rowData.star[0].price = int.Parse(column[3]);
    //         rowData.star[0].multi = int.Parse(column[4]);
    //         rowData.star[0].moveSpeed = float.Parse(column[5]);
    //         rowData.star[0].sight = float.Parse(column[6]);
    //         rowData.star[0].weight = float.Parse(column[7]);
    //         rowData.star[0].hp = int.Parse(column[8]);
    //         rowData.star[0].regen = float.Parse(column[9]);
    //         rowData.star[0].defense = float.Parse(column[10]);
    //         rowData.star[0].dodge = float.Parse(column[11]);
    //         rowData.star[0].damage = (int)float.Parse(column[12]);
    //         rowData.star[0].attackSpeed = float.Parse(column[13]);
    //         rowData.star[0].power = float.Parse(column[14]);
    //         rowData.star[0].crit = float.Parse(column[15]);
    //         rowData.star[0].lifesteal = float.Parse(column[16]);
    //         rowData.star[0].range = float.Parse(column[17]);
    //         rowData.star[0].projectileSpeed = float.Parse(column[18]);
    //         rowData.star[0].projectileExplosion = float.Parse(column[19]);
    //     }

    //     SetNextStar(1);
    //     SetNextStar(2);

    //     print("Load Finished");
    //     Debug.Log("Load Finish");
    // }

    void SheetToSummonData(string tsv)
    {
        string[] rows = tsv.Split('\n');
        string[] fieldNames = rows[0].Split('\t');

        if (rows.Length - 1 != Data.summonIndexCount) // 헤더를 무시한 나머지 행 수 검사
            Debug.LogError("Rows count does not match Data.summonIndexCount");

        // 헤더 이름을 기반으로 해당 데이터 필드에 값을 할당하는 딕셔너리
        var dataMappings = new Dictionary<string, Action<Data.SummonData, string>>
    {
        { "COST", (data, value) => data.star[0].cost = int.Parse(value) },
        { "TYPE", (data, value) => data.star[0].type = (Data.SummonType)int.Parse(value) },
        { "PRICE", (data, value) => data.star[0].price = int.Parse(value) },
        { "MULTI", (data, value) => data.star[0].multi = int.Parse(value) },
        { "MOVSPD", (data, value) => data.star[0].moveSpeed = float.Parse(value) },
        { "WEI", (data, value) => data.star[0].weight = float.Parse(value) },
        { "HP", (data, value) => data.star[0].hp = int.Parse(value) },
        { "REGEN", (data, value) => data.star[0].regen = float.Parse(value) },
        { "DEF", (data, value) => data.star[0].defense = float.Parse(value) },
        { "ATK", (data, value) => data.star[0].damage = int.Parse(value) },
        { "ATKSPD", (data, value) => data.star[0].attackSpeed = float.Parse(value) },
        { "POWER", (data, value) => data.star[0].power = float.Parse(value) },
        { "CRIT", (data, value) => data.star[0].crit = float.Parse(value) },
        { "LIFESTL", (data, value) => data.star[0].lifesteal = float.Parse(value) },
        { "RANGE", (data, value) => data.star[0].range = float.Parse(value) },
        { "SIGHT", (data, value) => data.star[0].sight = float.Parse(value) },
        { "PNUM", (data, value) => data.star[0].projectileNum = int.Parse(value) },
        { "PEXPL", (data, value) => data.star[0].projectileExplosion = float.Parse(value) },
        { "PSPEED", (data, value) => data.star[0].projectileSpeed = float.Parse(value) },
        { "NAME", (data, value) => data.star[0].name = value }
    };

        // 모든 행과 첫 열을 제외한 모든 열에 대해 반복
        for (int i = 1; i < rows.Length; i++)
        {
            string[] columns = rows[i].Split('\t');
            Data.SummonData rowData = data.summonDatas[i - 1]; // 현재 행에 대한 SummonData 참조

            // 첫 번째 열은 필드 이름이므로 데이터 매핑 시작은 두 번째 열(인덱스 1)부터
            for (int j = 0; j < columns.Length; j++)
            {
                string fieldName = fieldNames[j]; // 현재 열에 해당하는 필드 이름
                string value = columns[j]; // 현재 셀의 값

                // fieldName을 키로 사용하여 데이터 매핑 딕셔너리에서 매핑 함수를 찾고 실행
                if (dataMappings.TryGetValue(fieldName.ToUpper(), out var setData))
                {
                    setData(rowData, value);
                }
                else
                {
                    Debug.LogWarning($"Unrecognized field name '{fieldName}' in TSV data");
                }
            }
        }

        // 다른 초기화 함수를 호출합니다.
        SetNextStar(1);
        SetNextStar(2);

        Debug.Log("Load Finish");
    }


    /// <summary> (nextStar)성 유닛의 정보를 설정 </summary>
    void SetNextStar(int nextStar)
    {
        for (int i = 0; i < Data.summonIndexCount; i++)
        {
            Data.SummonData rowData = data.summonDatas[i];

            rowData.star[nextStar].cost = rowData.star[nextStar - 1].cost;
            rowData.star[nextStar].type = rowData.star[nextStar - 1].type;
            rowData.star[nextStar].price = rowData.star[nextStar - 1].price * 3;
            rowData.star[nextStar].multi = rowData.star[nextStar - 1].multi;
            rowData.star[nextStar].moveSpeed = rowData.star[nextStar - 1].moveSpeed;
            rowData.star[nextStar].sight = rowData.star[nextStar - 1].sight;
            rowData.star[nextStar].weight = rowData.star[nextStar - 1].weight;
            rowData.star[nextStar].hp = rowData.star[nextStar - 1].hp * 3;
            rowData.star[nextStar].regen = rowData.star[nextStar - 1].regen * 3;
            rowData.star[nextStar].defense = rowData.star[nextStar - 1].defense;
            rowData.star[nextStar].damage = rowData.star[nextStar - 1].damage * 3;
            rowData.star[nextStar].attackSpeed = rowData.star[nextStar - 1].attackSpeed;
            rowData.star[nextStar].power = rowData.star[nextStar - 1].power;
            rowData.star[nextStar].crit = rowData.star[nextStar - 1].crit;
            rowData.star[nextStar].lifesteal = rowData.star[nextStar - 1].lifesteal;
            rowData.star[nextStar].range = rowData.star[nextStar - 1].range;
            rowData.star[nextStar].projectileNum = rowData.star[nextStar - 1].projectileNum;
            rowData.star[nextStar].projectileSpeed = rowData.star[nextStar - 1].projectileSpeed;
            rowData.star[nextStar].projectileExplosion = rowData.star[nextStar - 1].projectileExplosion;
        }
    }
}

