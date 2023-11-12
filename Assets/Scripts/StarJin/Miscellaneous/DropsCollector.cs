using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropsCollector : MonoBehaviour
{
    // 범위 안에 아이템이 들어오면
    private void OnTriggerStay2D(Collider2D other) {
        Drops drops = Dictionaries.colliderDropsDict[other as CircleCollider2D];
        drops.Collected(this.transform);
    }
}
