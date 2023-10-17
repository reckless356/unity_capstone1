using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Drops : MonoBehaviour
{
    CircleCollider2D circleCollider2D;
    bool isCollected = false;
    Transform magnet;

    public float pullSpeed = 10f;
    public int coinValue = 1;

    void Awake()
    {
        circleCollider2D = GetComponent<CircleCollider2D>();
    }

    void OnEnable()
    {
        circleCollider2D.enabled = true;
        isCollected = false;
        magnet = null;
    }

    void Update()
    {
        if (isCollected)
        {
            transform.position = Vector3.MoveTowards(transform.position, magnet.position, pullSpeed * Time.deltaTime);
            float sqrDistance = (transform.position - magnet.position).sqrMagnitude;

            // 대상에 딱 붙으면 사라짐
            if (sqrDistance < 0.02f)
            {
                gameObject.SetActive(false);

                // Drops가 코인일 때
                GameManager.instance.playerData.gold += coinValue;
                GameManager.instance.shop_Controller.Refresh();
            }

        }
    }

    public void Collected(Transform _transform)
    {
        circleCollider2D.enabled = false;
        isCollected = true;
        magnet = _transform;
    }
}
