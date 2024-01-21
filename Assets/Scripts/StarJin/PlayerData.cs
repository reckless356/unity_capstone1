using System;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using UnityEngine;

public class PlayerData : MonoBehaviour
{
    GameManager GM;

    public float moveSpeed = 1.5f;
    public int gold = 20;
    public int level = 1;
    public int maxLevel = 15;

    void Start()
    {
        GM = GameManager.instance;
    }

    // Loan Shark n 골드 획득 후 10분동안 1분마다 10퍼센트 씩 상환합니다. 상환이 불가능할 경우 소환수가 판매됩니다.
    public IEnumerator RelicLoan(int loanCoin)
    {
        int loanTime = 0;
        while (loanTime != 10)
        {
            for (int i = 0; i < 60; i++)
                yield return Util.wait1sec;

            if (gold >= loanCoin)
            {
                GM.player.GainGold(-loanCoin, 1);
            }
            else
            {
                GM.listControl.SellTillPayback(loanCoin);
            }

            loanTime++;

            string str = $"\n{10 - loanTime}번 남았습니다.";
            var relicEffect = GM.relicManager.ownedEffect[(int)Data.RelicIndex.LoanShark].FirstOrDefault();
            relicEffect.RefreshEffectInfo(str, false, loanCoin);
        }
    }

    // Savings bank	4초마다 보유한 100골드당 1골드를 이자로 받습니다. 이자는 최대 n골드까지만 받을 수 있습니다.
    // type 0 = 저축은행, 1 = 투자의귀재, 2 = 상업의신
    public IEnumerator RelicInterest(int interestDelay, int goldPer, int type)
    {
        int maxInterest, interest;
        while (true)
        {
            for (int i = 0; i < interestDelay; i++)
                yield return Util.wait1sec;

            Data.RelicIndex relicIndex = 0;
            switch (type)
            {
                case 0: relicIndex = Data.RelicIndex.SavingsBank; break;
                case 1: relicIndex = Data.RelicIndex.InvestmentGenius; break;
                case 2: relicIndex = Data.RelicIndex.HermesGodOfCommerce; break;
            }
            maxInterest = (int)Math.Round(GM.data.relicDatas[(int)relicIndex].n * GM.timeDataManager.goldPerSec);

            RelicEffect relicEffect;
            relicEffect = GM.relicManager.ownedEffect[(int)relicIndex].FirstOrDefault();

            if (relicEffect) relicEffect.RefreshEffectInfo(maxInterest);
            else break;

            interest = gold / goldPer;
            if (interest > maxInterest) interest = maxInterest;

            // 유물 능력
            GM.player.StartCoroutine(GM.player.DropCoin(interest, 1));
        }
    }

    public float hpM15 = 1.2f;
    public float hpM20 = 1.1f;
    public float moveSpeedM20 = 1.03f;
    public void LevelUpPlayerStat()
    {
        if (level < 16) hpOrigin = (int)Mathf.Round(hpOrigin * hpM15);
        else hpOrigin = (int)Mathf.Round(hpOrigin * hpM20);

        moveSpeedOrigin = moveSpeedOrigin * moveSpeedM20;
        RelicRefreshPlayerStat();
    }

    // voracity	플레이어의 체력이 40% 증가합니다. 이동속도가 20% 감소합니다.
    // trot 플레이어의 이동속도가 20% 증가합니다.
    // Healthy body 플레이어의 체력이 50%, 이동속도가 20% 증가합니다.
    public float hpM = 1;
    public float moveSpeedM = 1;
    public int hpOrigin = 50;
    public int hpA = 0;
    public float moveSpeedOrigin = 1.5f;
    public void RelicRefreshPlayerStat()
    {
        int _maxHp = Mathf.RoundToInt((hpOrigin * hpM + hpA) * GM.timeDataManager.ascPlayerHp);
        int moreHp = _maxHp - GM.player.maxHp;
        GM.player.maxHp = _maxHp;
        if (moreHp > 0) GM.player.curHp += moreHp;

        float _moveSpeed = moveSpeedOrigin * moveSpeedM;
        moveSpeed = _moveSpeed;
    }

    public int savingTotal = 0;
    bool isPiggy = false;
    // piggy bank	3초마다 보유 골드의 5%를 저축합니다. 사용시 이 유물을 파괴하고 저축한 골드를 2배로 돌려 받습니다.
    public IEnumerator RelicPiggyBank(int delay, float _saving, float _piggyM)
    {
        isPiggy = true;
        piggyM = _piggyM;

        while (isPiggy)
        {
            for (int i = 0; i < delay; i++)
                yield return Util.wait1sec;

            int saving = (int)(gold * _saving);

            // -1씩 저장가능
            if (saving < 0) saving = -1;

            gold -= saving;
            GM.endingControl.goldNum -= saving;
            savingTotal += saving;
            GM.shopManager.Refresh();
            var relicEffect = GM.relicManager.ownedEffect[(int)Data.RelicIndex.PiggyBank].FirstOrDefault();
            if (relicEffect) relicEffect.RefreshEffectGold(savingTotal);
        }
    }

    float piggyM = 1.5f;
    [ContextMenu("PiggyBankDestroy")]
    public void RelicPiggyBankDestroy()
    {
        GM.player.StartCoroutine(GM.player.DropCoin(savingTotal * piggyM, 1));
        isPiggy = false;
        savingTotal = 0;

        GM.relicManager.GetRelic(Data.RelicIndex.PiggyBank, false);
    }
}
