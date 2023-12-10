using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dictionaries : MonoBehaviour
{
    /// <summary> 콜라이더에 대응하는 Summon 사전 </summary>
    public static Dictionary<CircleCollider2D, Summon> colliderSummonDict = new Dictionary<CircleCollider2D, Summon>();

    /// <summary> 콜라이더에 대응하는 Enemy 사전 </summary>
    public static Dictionary<CircleCollider2D, Enemy> colliderEnemyDict = new Dictionary<CircleCollider2D, Enemy>();

    /// <summary> 콜라이더에 대응하는 Drops 사전 </summary>
    public static Dictionary<CircleCollider2D, Drops> colliderDropsDict = new Dictionary<CircleCollider2D, Drops>();

    /// <summary> 오브젝트에 대응하는 Drops 사전 </summary>
    public static Dictionary<GameObject, Drops> gameobjectDropsDict = new Dictionary<GameObject, Drops>();

    // Dicts 초기화
    public static void ClearDicts()
    {
        colliderSummonDict.Clear();
        colliderEnemyDict.Clear();
        colliderDropsDict.Clear();
        gameobjectDropsDict.Clear();
    }
}
