using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class GoogleSheetPlayLog : MonoBehaviour
{
    const string URL = "https://script.google.com/macros/s/AKfycbwIUTqWqjYLXdUtsLC3E_ozz79roAt0cMHLHO_dF-BbTboUCMfGLSqb1hiAsPn5lqVl/exec";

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
        form.AddField("b", diedTime);
        form.AddField("c", diedSummon);
        form.AddField("d", totalGold);

        var own = GM.relicManager.ownedRelic;
        int legendaryBinary = own[13] + own[23] * 2 + own[34] * 4 + own[46] * 8
        + own[58] * 16 + own[71] * 32 + own[82] * 64 + own[93] * 128;

        form.AddField("e", legendaryBinary);


        form.AddField("a1", GM.loginManager.userName);
        form.AddField("b1", GetSummonBuyNum(0));
        form.AddField("c1", GetSummonBuyNum(3));
        form.AddField("d1", GetSummonBuyNum(6));
        form.AddField("e1", GetSummonBuyNum(9));
        form.AddField("f1", GetSummonBuyNum(12));
        form.AddField("g1", GetSummonBuyNum(15));
        form.AddField("h1", GetSummonBuyNum(18));


        int i = 0;
        form.AddField("a2", GM.loginManager.userName);
        form.AddField("b2", namedLog[i++]);
        form.AddField("c2", namedLog[i++]);
        form.AddField("d2", namedLog[i++]);
        form.AddField("e2", namedLog[i++]);
        form.AddField("f2", namedLog[i++]);
        form.AddField("g2", namedLog[i++]);
        form.AddField("h2", namedLog[i++]);
        form.AddField("i2", namedLog[i++]);
        form.AddField("j2", namedLog[i++]);
        form.AddField("k2", namedLog[i++]);
        form.AddField("l2", namedLog[i++]);
        form.AddField("m2", namedLog[i++]);
        form.AddField("n2", namedLog[i++]);
        form.AddField("o2", namedLog[i++]);

        StartCoroutine(PostLog(form));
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

}
