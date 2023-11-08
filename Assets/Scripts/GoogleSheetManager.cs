using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class GoogleSheetManager : MonoBehaviour
{
    const string URL = "https://docs.google.com/spreadsheets/d/18CDFxA0ZAAJ3k23Ybhf2DKkVL2y8r6ymI18BTh7Od4U/export?format=tsv&gid=0&range=A2:T22";
    public Data data;

    IEnumerator Start()
    {
        this.data = GameManager.instance.data;

        UnityWebRequest www = UnityWebRequest.Get(URL);
        yield return www.SendWebRequest();

        string tsv = www.downloadHandler.text;
        SheetToSummonData(tsv);
    }

    private void Update() {
        if(Input.GetKeyDown(KeyCode.U)){
            data.summonDatas[0].star[0].cost = 100;
        }
    }

    // Sheet 정보를 Data로 저장
    void SheetToSummonData(string tsv)
    {
        string[] rows = tsv.Split('\n');
        int rowSize = rows.Length;
        int columnSize = rows[0].Split('\t').Length;

        if (rowSize != Data.summonIndexCount)
            print("GoogleSheetSize != Data.summonIndexCount\n");

        for (int i = 0; i < rowSize; i++)
        {
            Data.SummonData rowData = data.summonDatas[i];

            string[] column = rows[i].Split('\t');

            rowData.star[0].cost = int.Parse(column[0]);
            // name = column[1]
            rowData.star[0].type = (Data.SummonType)int.Parse(column[2]);
            rowData.star[0].price = int.Parse(column[3]);
            rowData.star[0].multi = int.Parse(column[4]);
            rowData.star[0].moveSpeed = float.Parse(column[5]);
            rowData.star[0].sight = float.Parse(column[6]);
            rowData.star[0].weight = float.Parse(column[7]);
            rowData.star[0].hp = int.Parse(column[8]);
            rowData.star[0].regen = float.Parse(column[9]);
            rowData.star[0].defense = float.Parse(column[10]);
            rowData.star[0].dodge = float.Parse(column[11]);
            rowData.star[0].damage = (int)float.Parse(column[12]);
            rowData.star[0].attackSpeed = float.Parse(column[13]);
            rowData.star[0].power = float.Parse(column[14]);
            rowData.star[0].crit = float.Parse(column[15]);
            rowData.star[0].lifesteal = float.Parse(column[16]);
            rowData.star[0].range = float.Parse(column[17]);
            rowData.star[0].projectileSpeed = float.Parse(column[18]);
            rowData.star[0].projectileExplosion = float.Parse(column[19]);
        }

        SetNextStar(1);
        SetNextStar(2);

        print("Load Finished");
        Debug.Log("Load Finish");
    }

    /// <summary> (nextStar)성 유닛의 정보를 설정 </summary>
    void SetNextStar(int nextStar)
    {
        for (int i = 0; i < Data.summonIndexCount; i++)
        {
            Data.SummonData rowData = data.summonDatas[i];

            rowData.star[nextStar].cost = rowData.star[nextStar - 1].cost;
            // name = column[1]
            rowData.star[nextStar].type = rowData.star[nextStar - 1].type;
            rowData.star[nextStar].price = rowData.star[nextStar - 1].price * 3;
            rowData.star[nextStar].multi = rowData.star[nextStar - 1].price;
            rowData.star[nextStar].moveSpeed = rowData.star[nextStar - 1].moveSpeed;
            rowData.star[nextStar].sight = rowData.star[nextStar - 1].sight;
            rowData.star[nextStar].weight = rowData.star[nextStar - 1].weight;
            rowData.star[nextStar].hp = rowData.star[nextStar - 1].hp * 3;
            rowData.star[nextStar].regen = rowData.star[nextStar - 1].regen * 3;
            rowData.star[nextStar].defense = rowData.star[nextStar - 1].defense;
            rowData.star[nextStar].dodge = rowData.star[nextStar - 1].dodge;
            rowData.star[nextStar].damage = rowData.star[nextStar - 1].damage * 3;
            rowData.star[nextStar].attackSpeed = rowData.star[nextStar - 1].attackSpeed;
            rowData.star[nextStar].power = rowData.star[nextStar - 1].power;
            rowData.star[nextStar].crit = rowData.star[nextStar - 1].crit;
            rowData.star[nextStar].lifesteal = rowData.star[nextStar - 1].lifesteal;
            rowData.star[nextStar].range = rowData.star[nextStar - 1].range;
            rowData.star[nextStar].projectileSpeed = rowData.star[nextStar - 1].projectileSpeed;
            rowData.star[nextStar].projectileExplosion = rowData.star[nextStar - 1].projectileExplosion;
        }
    }
}

