using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

public class StatBounsManager : MonoBehaviour
{
    GameManager GM;
    public float bonus = 0.1f;

    // Start is called before the first frame update
    void Start()
    {
        GM = GameManager.instance;
    }

    [ContextMenu("AllAttack_")]
    public void AllAttack_()
    {
        AllAttack(bonus);
    }

    public void AllAttack(float m)
    {
        var summonDatas = GM.data.summonDatas;

        // 21가지의 소환수
        for (int i = 0; i < Data.summonIndexCount; i++)
        {
            // 1, 2, 3성
            for (int s = 0; s < 3; s++)
            {
                var stat = summonDatas[i].star[s];
                stat.statBonus.damageM += m;
                stat.ReFreshStat();
            }
        }
    }
}
