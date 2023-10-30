using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Reposition : MonoBehaviour
{
    public int size = 40;

    const float minDiff = 0.1f;

    private void OnTriggerExit2D(Collider2D other)
    {
        Vector3 playerPos = GameManager.instance.player.transform.position;
        Vector3 myPos = transform.position;

        float diffX = Mathf.Abs(playerPos.x - myPos.x);
        float diffY = Mathf.Abs(playerPos.y - myPos.y);

        // 플레이어가 내 오른쪽에 있으면 1, 아니면 -1
        float dirX = playerPos.x - myPos.x > 0 ? 1 : -1;
        float dirY = playerPos.y - myPos.y > 0 ? 1 : -1;

        if (Mathf.Abs(diffX - diffY) < minDiff)
        {
            transform.Translate(Vector3.up * dirY * size);
            transform.Translate(Vector3.right * dirX * size);
        }
        else if (diffX > diffY)
        {
            transform.Translate(Vector3.right * dirX * size);
        }
        else if (diffX < diffY)
        {
            transform.Translate(Vector3.up * dirY * size);
        }
    }
}
