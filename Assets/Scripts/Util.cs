using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Util
{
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
}
