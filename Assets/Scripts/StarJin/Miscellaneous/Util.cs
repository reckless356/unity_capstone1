using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Util
{
    public static WaitForSeconds wait1sec = new WaitForSeconds(1f);
    public static WaitForSeconds wait01Sec = new WaitForSeconds(0.1f);

    /// <summary>
    /// 쿨타임 중인지 확인하는 함수
    /// </summary>
    /// <returns> 쿨타임 중이라면 True </returns>
    public static bool Cooldown(float cooltime, ref float endTime)
    {
        float nowTime = Time.time;
        if(nowTime >= endTime)
        {
            endTime = nowTime += cooltime;
            return false;
        }
        else return true;
    }

    /// <summary>
    /// 원점을 중심으로 주어진 각도에 대한 위치
    /// </summary>
    public static Vector3 CalculateCirclePos(Vector3 origin, float radius, float degree)
    {
        float angleInRadians = degree * Mathf.Deg2Rad;

        float x = origin.x + radius * Mathf.Cos(angleInRadians);
        float y = origin.y + radius * Mathf.Sin(angleInRadians);
        float z = origin.z;

        return new Vector3(x, y, z);
    }


    /// <summary> 너무 많은 적이나 너무 적은 적을 탐지하지 않기 위한 최적화 </summary>
    public static void SightTuning(int length, ref float _sightUse, int max, int min)
    {
        // max 이상을 탐지했고, 최소 시야가 아니면 시야 축소
        if (length >= max && _sightUse > 0.1f)
        {
            _sightUse *= 0.9f;
        }

        // min 이하를 탐지했고, 최대 시야가 아니면 시야 확대
        else if (length <= min && _sightUse < 1)
        {
            _sightUse *= 1.1f;
            if (_sightUse > 10) _sightUse = 1;
        }
    }

    /// <summary> 지정된 방향으로 움직이게 하는 함수 </summary>
    public static void MoveToDirection(Rigidbody2D rb, Vector2 normalDir, float speed)
    {
        Vector2 forceToAdd = normalDir * speed - rb.velocity;
        rb.AddForce(forceToAdd, ForceMode2D.Impulse);
    }
}
