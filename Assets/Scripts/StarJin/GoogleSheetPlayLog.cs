using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class GoogleSheetPlayLog : MonoBehaviour
{
    const string URL = "https://script.google.com/macros/s/AKfycbwIFNp0oM4KYFLCaELCkGnub_LVmru4E_xaLKnEctNJRmO0kiK72okRz5Z8dPZ8wxZ0/exec";

    GameManager GM;

    private void Start()
    {
        GM = GameManager.instance;
    }

    public void GameOverLog(int diedTime, int diedSummon, int totalGold)
    {
        WWWForm form = new WWWForm();
        form.AddField("order", "playLog");
        form.AddField("a", GM.loginManager.userName);
        AddForm(form, "b", diedTime);
        AddForm(form, "b", diedTime);
        AddForm(form, "c", diedSummon);
        AddForm(form, "d", totalGold);

        CalculateGoldTotal();
        AddForm(form, "e", summonAndReroll);
        AddForm(form, "f", rellicAndLevel);

        var own = GM.relicManager.ownedRelic;
        int legendaryBinary = own[13] + own[23] * 2 + own[34] * 4 + own[46] * 8
        + own[58] * 16 + own[71] * 32 + own[82] * 64 + own[93] * 128;
        AddForm(form, "g", legendaryBinary);


        AddForm(form, "b1", GetSummonBuyNum(0));
        AddForm(form, "c1", GetSummonBuyNum(3));
        AddForm(form, "d1", GetSummonBuyNum(6));
        AddForm(form, "e1", GetSummonBuyNum(9));
        AddForm(form, "f1", GetSummonBuyNum(12));
        AddForm(form, "g1", GetSummonBuyNum(15));
        AddForm(form, "h1", GetSummonBuyNum(18));


        int i = 0;
        AddForm(form, "b2", namedLog[i++]);
        AddForm(form, "c2", namedLog[i++]);
        AddForm(form, "d2", namedLog[i++]);
        AddForm(form, "e2", namedLog[i++]);
        AddForm(form, "f2", namedLog[i++]);
        AddForm(form, "g2", namedLog[i++]);
        AddForm(form, "h2", namedLog[i++]);
        AddForm(form, "i2", namedLog[i++]);
        AddForm(form, "j2", namedLog[i++]);
        AddForm(form, "k2", namedLog[i++]);
        AddForm(form, "l2", namedLog[i++]);
        AddForm(form, "m2", namedLog[i++]);
        AddForm(form, "n2", namedLog[i++]);
        AddForm(form, "o2", namedLog[i++]);

        StartCoroutine(PostLog(form));
    }

    void AddForm(WWWForm form, string key, int value)
    {
        form.AddField(key, value.ToString());
    }

    public int[] summonBuyNum = new int[21];

    // 0~10은 엘리트, 11~13는 보스
    public int[] namedLog = new int[11 + 3];

    int GetSummonBuyNum(int startIndex)
    {
        return summonBuyNum[startIndex] + summonBuyNum[startIndex + 1] * 100 + summonBuyNum[startIndex + 2] * 10000;
    }

    IEnumerator PostLog(WWWForm form)
    {
        using (UnityWebRequest www = UnityWebRequest.Post(URL, form))
        {
            yield return www.SendWebRequest();

            if (!www.isDone) print("웹 응답없음");
            else print(www.downloadHandler.text);
        }
    }

    public int summonGoldTotal, rerollGoldTotal, relicGoldTotal, levelGoldTotal;
    int summonAndReroll, rellicAndLevel;
    void CalculateGoldTotal()
    {
        if (summonGoldTotal > 99999) summonGoldTotal = 99999;
        if (rerollGoldTotal > 9999) rerollGoldTotal = 9999;
        if (relicGoldTotal > 99999) relicGoldTotal = 99999;
        if (levelGoldTotal > 9999) levelGoldTotal = 9999;

        summonAndReroll = summonGoldTotal * 10000 + rerollGoldTotal;
        rellicAndLevel = relicGoldTotal * 10000 + levelGoldTotal;
    }

}
