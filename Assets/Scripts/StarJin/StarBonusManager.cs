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
                RM.StarSummons(0, RM.hpA, param[0], plus);
                break;
            case Data.SummonIndex.slime:
                slimeBonus += plus * param[0];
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
                RM.TypeSummons(Data.SummonType.flight, RM.moveSpeedM, param[0], plus);
                break;

            case Data.SummonIndex.ghostWolf:
                RM.SpecificSummons((int)Data.SummonIndex.goblin, RM.critDamageA, param[0], plus);
                RM.SpecificSummons((int)Data.SummonIndex.slime, RM.critDamageA, param[0], plus);
                RM.SpecificSummons((int)Data.SummonIndex.bat, RM.critDamageA, param[0], plus);
                RM.SpecificSummons((int)Data.SummonIndex.ghostWolf, RM.critDamageA, param[0], plus);
                RM.SpecificSummons((int)Data.SummonIndex.huntress, RM.critDamageA, param[0], plus);
                RM.SpecificSummons((int)Data.SummonIndex.darkKnight, RM.critDamageA, param[0], plus);
                break;
            case Data.SummonIndex.groundFrog:
                GM.data.levelDataBonus.maxSummonA += (int)param[0] * plus;
                foreach (var levelData in GM.data.levelDatas)
                    levelData.RefreshBonus();
                GM.shopManager.Refresh();
                break;
            case Data.SummonIndex.golem:
                RM.AllSummons(RM.defenseA, param[0], plus);
                break;
            case Data.SummonIndex.fireWorm:
                RM.SpecificSummons((int)Data.SummonIndex.fireWorm, RM.attackSpeedM, param[0], plus);
                RM.SpecificSummons((int)Data.SummonIndex.fireDemon, RM.attackSpeedM, param[0], plus);
                break;
            case Data.SummonIndex.huntress:
                GM.timeDataManager.moreGold += param[0] * plus;
                break;
            case Data.SummonIndex.demon:
                RM.SpecificSummons((int)Data.SummonIndex.demon, RM.critA, param[0], plus);
                RM.SpecificSummons((int)Data.SummonIndex.fireDemon, RM.critA, param[0], plus);
                RM.SpecificSummons((int)Data.SummonIndex.demonMage, RM.critA, param[0], plus);
                break;

            case Data.SummonIndex.arachne:
                GM.shopManager.relicDiscount2 += param[0] * plus;
                GM.shopManager.Refresh();
                break;
            case Data.SummonIndex.darkKnight:
                RM.bountyHunterM += plus * param[0];
                break;
            case Data.SummonIndex.minotaur:
                RM.SpecificSummons((int)Data.SummonIndex.minotaur, RM.damageM, param[0], plus);
                break;
            case Data.SummonIndex.fireDemon:
                RM.SpecificSummons((int)Data.SummonIndex.fireDemon, RM.critDamageA, param[0], plus);
                break;
            case Data.SummonIndex.demonMage:
                RM.AllSummons(RM.modifierA, param[0], plus);
                break;
            case Data.SummonIndex.babyDragon:
                RM.TypeSummons(Data.SummonType.flight, RM.attackSpeedM, param[0], plus);
                break;

            case Data.SummonIndex.rhinoTroll:
                RM.TypeSummons(Data.SummonType.melee, RM.critDamageA, param[0], plus);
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

    float slimeBonus = 0;
    public void SlimeStarBonus()
    {
        if (slimeBonus != 0)
            GM.player.StartCoroutine(GM.player.DropCoin(slimeBonus, 1, 3));
    }
}
