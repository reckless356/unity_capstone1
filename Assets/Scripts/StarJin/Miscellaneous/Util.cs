using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Util
{
    public static WaitForSeconds wait1sec = new WaitForSeconds(1f);
    public static WaitForSeconds wait05Sec = new WaitForSeconds(0.5f);
    public static WaitForSeconds wait01Sec = new WaitForSeconds(0.1f);

    /// <summary>
    /// 쿨타임 중인지 확인하는 함수
    /// </summary>
    /// <returns> 쿨타임 중이라면 True </returns>
    public static bool Cooldown(float cooltime, ref float endTime)
    {
        float nowTime = Time.time;
        if (nowTime >= endTime)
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
        rb.AddForce(forceToAdd * rb.mass, ForceMode2D.Impulse);
    }

    static System.Random rng = new System.Random();
    // Fisher-Yates shuffle algorithm
    public static void Shuffle<T>(List<T> list)
    {
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            T value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }

    /// <summary> 2개의 확률에 대해 0~1 인덱스 리턴 </summary>
    public static int RandomSelect2(float a, float b)
    {
        float total = a + b;
        float r = Random.Range(0, total);
        if (r < a) return 0;
        else return 1;
    }

    /// <summary> 3개의 확률에 대해 0~2 인덱스 리턴 </summary>
    public static int RandomSelect3(float a, float b, float c)
    {
        float total = a + b + c;
        float r = Random.Range(0, total);
        if (r < a) return 0;
        else if (r < a + b) return 1;
        else return 2;
    }

    /// <summary> 4개의 확률에 대해 0~3 인덱스 리턴 </summary>
    public static int RandomSelect4(float a, float b, float c, float d)
    {
        float total = a + b + c + d;
        float r = Random.Range(0, total);
        if (r < a) return 0;
        else if (r < a + b) return 1;
        else if (r < a + b + c) return 2;
        else return 3;
    }

    /// <summary> 5개의 확률에 대해 0~4 인덱스 리턴 </summary>
    public static int RandomSelect5(float a, float b, float c, float d, float e)
    {
        float total = a + b + c + d + e;
        float r = Random.Range(0, total);
        if (r < a) return 0;
        else if (r < a + b) return 1;
        else if (r < a + b + c) return 2;
        else if (r < a + b + c + d) return 3;
        else return 4;
    }

    public static string IntToBonus(int bonus)
    {
        switch (bonus)
        {
            case 0: return "공격력";
            case 1: return "공격속도";
            case 2: return "체력";
            case 3: return "방어력";
            case 4: return "이동속도";
            case 5: return "치명타율";
            case 6: return "추가피해";
        }
        return "";
    }

    public static bool IsFragment(Data.RelicIndex index)
    {
        return index == Data.RelicIndex.SmallRelicFragments || index == Data.RelicIndex.GreenRelicFragments
        || index == Data.RelicIndex.BlueRelicsFragments;
    }
}
