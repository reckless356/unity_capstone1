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

        switch (index)
        {
            case Data.SummonIndex.goblin:
                RM.CostSummons(1, RM.attackSpeedM, 0.10f, plus);
                break;
            case Data.SummonIndex.skeleton:
                RM.StarSummons(0, RM.hpA, 50, plus);
                break;
            case Data.SummonIndex.slime:
                slimeBonus += plus * 5;
                break;
            case Data.SummonIndex.crab:
                RM.SpecificSummons((int)Data.SummonIndex.crab, RM.critA, 20, plus);
                break;
            case Data.SummonIndex.mushroom:
                RM.AllSummons(RM.damageA, 3, plus);
                break;
            case Data.SummonIndex.bat:
                RM.TypeSummons(Data.SummonType.flight, RM.moveSpeedM, 0.10f, plus);
                break;

            case Data.SummonIndex.ghostWolf:
                RM.SpecificSummons((int)Data.SummonIndex.goblin, RM.critDamageA, 20, plus);
                RM.SpecificSummons((int)Data.SummonIndex.slime, RM.critDamageA, 20, plus);
                RM.SpecificSummons((int)Data.SummonIndex.bat, RM.critDamageA, 20, plus);
                RM.SpecificSummons((int)Data.SummonIndex.ghostWolf, RM.critDamageA, 20, plus);
                RM.SpecificSummons((int)Data.SummonIndex.huntress, RM.critDamageA, 20, plus);
                RM.SpecificSummons((int)Data.SummonIndex.darkKnight, RM.critDamageA, 20, plus);
                break;
            case Data.SummonIndex.groundFrog:
                RM.CostSummons(2, RM.damageM, 0.08f, plus);
                break;
            case Data.SummonIndex.golem:
                RM.AllSummons(RM.attackAreaM, 0.10f, plus);
                break;
            case Data.SummonIndex.fireWorm:
                RM.SpecificSummons((int)Data.SummonIndex.fireWorm, RM.attackSpeedM, 0.15f, plus);
                RM.SpecificSummons((int)Data.SummonIndex.fireDemon, RM.attackSpeedM, 0.15f, plus);
                break;
            case Data.SummonIndex.huntress:
                RM.TypeSummons(Data.SummonType.ranger, RM.critA, 6, plus);
                break;
            case Data.SummonIndex.demon:
                RM.SpecificSummons((int)Data.SummonIndex.demon, RM.critA, 12, plus);
                RM.SpecificSummons((int)Data.SummonIndex.fireDemon, RM.critA, 12, plus);
                RM.SpecificSummons((int)Data.SummonIndex.demonMage, RM.critA, 12, plus);
                break;

            case Data.SummonIndex.arachne:
                RM.CostSummons(3, RM.critA, 10, plus);
                break;
            case Data.SummonIndex.darkKnight:
                RM.bountyHunterM += plus * 0.30f;
                break;
            case Data.SummonIndex.minotaur:
                RM.SpecificSummons((int)Data.SummonIndex.minotaur, RM.damageM, 0.25f, plus);
                break;
            case Data.SummonIndex.fireDemon:
                RM.SpecificSummons((int)Data.SummonIndex.fireDemon, RM.critDamageA, 30, plus);
                break;
            case Data.SummonIndex.demonMage:
                RM.TypeSummons(Data.SummonType.flight, RM.damageM, 0.18f, plus);
                break;
            case Data.SummonIndex.babyDragon:
                RM.TypeSummons(Data.SummonType.flight, RM.attackSpeedM, 0.15f, plus);
                break;

            case Data.SummonIndex.rhinoTroll:
                RM.TypeSummons(Data.SummonType.melee, RM.attackSpeedM, 0.15f, plus);
                break;
            case Data.SummonIndex.mage:
                RM.SpecificSummons((int)Data.SummonIndex.mage, RM.prjoectileA, 4, plus);
                break;
            case Data.SummonIndex.ancientWeapon:
                RM.AllSummons(RM.moveSpeedM, 0.15f, plus);
                RM.AllSummons(RM.powerM, 0.15f, plus);
                break;
        }
    }

    float slimeBonus = 0;
    public void SlimeStarBonus()
    {
        if (slimeBonus != 0)
            GM.player.StartCoroutine(GM.player.DropCoin(slimeBonus, 1, 5));
    }
}
