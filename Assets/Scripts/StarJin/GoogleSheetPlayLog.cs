using UnityEngine;

// Legacy name retained so existing scene and gameplay references remain valid.
// All counters are local; no username or play data is transmitted.
public class GoogleSheetPlayLog : MonoBehaviour
{
    public int[] summonBuyNum = new int[21];
    public int[] namedLog = new int[11 + 3];
    public int summonGoldTotal, rerollGoldTotal, relicGoldTotal, levelGoldTotal;

    public void GameOverLog(int diedTime, int diedSummon, int totalGold)
    {
        Debug.Log($"[Summonsters2] Run ended: time={diedTime}, lostSummons={diedSummon}, gold={totalGold}");
    }
}
