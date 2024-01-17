using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StarBonusManager : MonoBehaviour
{
    GameManager GM;

    void Start()
    {
        GM = GameManager.instance;
    }

    public void UpdateStarBonus(Data.SummonIndex index, int plus)
    {
        ListControl LC = GM.listControl;
        RelicManager RM = GM.relicManager;
        var param = GM.data.summonDatas[(int)index].star[0].param;

        switch (index)
        {
            case Data.SummonIndex.goblin:
                RM.CostSummons(1, RM.attackSpeedM, param[0], plus);
                break;
            case Data.SummonIndex.skeleton:
                RM.AllSummons(RM.hpA, param[0], plus);
                break;
            case Data.SummonIndex.slime:
                slimeGold = (int)param[1];
                if (!slimeCorutine) StartCoroutine(SlimeStarBonus((int)param[0]));
                break;
            case Data.SummonIndex.crab:
                RM.SpecificSummons((int)Data.SummonIndex.crab, RM.critA, param[0], plus);
                break;
            case Data.SummonIndex.mushroom:
                GM.data.levelDataBonus.levelUpCostM -= param[0] * plus;
                foreach (var levelData in GM.data.levelDatas)
                    levelData.RefreshBonus();
                GM.shopManager.Refresh();

                break;
            case Data.SummonIndex.bat:
                GM.playerData.moveSpeedM += param[0] * plus;
                GM.playerData.RelicRefreshPlayerStat();
                break;

            case Data.SummonIndex.ghostWolf:
                for (int i = 0; i < Data.summonIndexCount; i++)
                {
                    if (GM.data.summonDatas[i].star[0].multi == 1 && GM.data.summonDatas[i].star[0].projectileNum == 1)
                        RM.SpecificSummons(i, RM.modifierA, param[0], plus);
                }
                break;
            case Data.SummonIndex.groundFrog:
                RM.AllSummons(RM.critBuffA, param[0], -plus);
                RM.AllSummons(RM.critDamageA, param[1], plus);
                break;
            case Data.SummonIndex.golem:
                RM.AllSummons(RM.defenseA, param[0], plus);
                break;
            case Data.SummonIndex.fireWorm:
                RM.SpecificSummons((int)Data.SummonIndex.fireWorm, RM.critA, param[0], plus);
                RM.SpecificSummons((int)Data.SummonIndex.fireDemon, RM.critA, param[0], plus);
                break;
            case Data.SummonIndex.huntress:
                RM.CostSummons(2, RM.attackSpeedM, param[0], plus);
                break;
            case Data.SummonIndex.demon:
                GM.timeDataManager.moreGold += param[0] * plus;
                break;

            case Data.SummonIndex.arachne:
                float minus = 1f - param[0]; // ex) 1 - 0.08 = 0.92
                if (plus == -1) minus = 1 / minus;
                RM.AllSummons(RM.hpBuff2, minus, 1);
                RM.AllSummons(RM.atk4M, param[1], plus);
                break;
            case Data.SummonIndex.darkKnight:
                RM.bountyHunterM += plus * param[0];
                break;
            case Data.SummonIndex.minotaur:
                RM.SpecificSummons((int)Data.SummonIndex.minotaur, RM.damageMM, param[0], plus);
                break;
            case Data.SummonIndex.fireDemon:
                RM.SpecificSummons((int)Data.SummonIndex.fireDemon, RM.critDamageA, param[0], plus);
                break;
            case Data.SummonIndex.demonMage:
                RM.TypeSummons(Data.SummonType.flight, RM.modifierA, param[0], plus);
                break;
            case Data.SummonIndex.babyDragon:
                RM.TypeSummons(Data.SummonType.flight, RM.attackSpeedM, param[0], plus);
                break;

            case Data.SummonIndex.rhinoTroll:
                RM.TypeSummons(Data.SummonType.melee, RM.attackSpeedM, param[0], plus);
                break;
            case Data.SummonIndex.mage:
                RM.SpecificSummons((int)Data.SummonIndex.mage, RM.prjoectileA, param[0], plus);
                break;
            case Data.SummonIndex.ancientWeapon:
                RM.AllSummons(RM.moveSpeedM, param[0], plus);
                RM.AllSummons(RM.attackAreaM, param[0], plus);
                break;
        }
    }

    public float shopPriceM = 1;
    int slimeGold = 0;
    bool slimeCorutine = false;

    IEnumerator SlimeStarBonus(int gainDelay)
    {
        slimeCorutine = true;
        int sec = 0;
        while (true)
        {
            yield return Util.wait1sec;
            sec++;

            if (sec == gainDelay)
            {
                sec = 0;

                var summonList = GM.listControl.summonList;
                int index = (int)Data.SummonIndex.slime;

                // 3성 슬라임에서 골드 얻기
                foreach (Summon s in summonList[index, 2])
                {
                    s.GainGold(slimeGold, 1f, 1);
                }

                GM.shopManager.Refresh();
            }
        }
    }
}
