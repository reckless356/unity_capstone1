using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlightSprite : MonoBehaviour
{
    void FixedUpdate()
    {
        // 부모의 반대로 회전하여 스프라이트가 회전하지 않게 함
        transform.rotation = Quaternion.Euler(0, 0, -transform.parent.rotation.z);
    }
}
