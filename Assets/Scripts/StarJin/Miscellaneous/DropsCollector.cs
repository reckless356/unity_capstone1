using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropsCollector : MonoBehaviour
{
    const float restartDistance = 1;
    // 범위 안에 아이템이 들어오면
    private void OnTriggerStay2D(Collider2D other)
    {
        Drops drops = Dictionaries.colliderDropsDict[other as CircleCollider2D];
        if (drops.relicIndex != (int)Data.RelicIndex.Restart)
            drops.Collected(this.transform);
        else if (Vector2.Distance(GameManager.instance.playerPos, drops.transform.position) < restartDistance)
            drops.Collected(this.transform);
    }
}
