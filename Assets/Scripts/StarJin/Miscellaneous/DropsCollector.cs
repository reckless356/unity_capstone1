using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropsCollector : MonoBehaviour
{
    List<Data.RelicIndex> debuffRelics = new List<Data.RelicIndex>();
    private void Start()
    {
        // 다시시작, 더 시리즈는 가까이 가야 먹어지게
        debuffRelics.Add(Data.RelicIndex.Restart);
        debuffRelics.Add(Data.RelicIndex.More);
        debuffRelics.Add(Data.RelicIndex.Stronger);
        debuffRelics.Add(Data.RelicIndex.Larger);
    }

    const float debuffRelicDist = 1.5f;
    // 범위 안에 아이템이 들어오면
    private void OnTriggerStay2D(Collider2D other)
    {
        Drops drops = Dictionaries.colliderDropsDict[other as CircleCollider2D];
        if (!debuffRelics.Contains((Data.RelicIndex)drops.relicIndex))
            drops.Collected(this.transform);
        else if (Vector2.Distance(GameManager.instance.playerPos, drops.transform.position) < debuffRelicDist)
            drops.Collected(this.transform);
    }
}
