using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Drops : MonoBehaviour
{
    [SerializeField]
    CircleCollider2D circleCollider2D;
    [SerializeField]
    Rigidbody2D rb;
    bool isCollected = false;
    Transform magnet;

    public float pullSpeed;
    public int coinValue;

    float groundPos;
    public float bouncingPower;

    public float bouncingPowerMult;
    public float bouncingPowerTest;
    public float groundDistance;
    public float gravity;

    bool isBoucing = false;

    void Awake()
    {
        // 콜라이더 사전을 만든다 (Summon의 시야 감지에서 사용)
        Drops drops = this;
        Dictionaries.colliderDropsDict[circleCollider2D] = drops;
    }

    void OnEnable()
    {
        isCollected = false;
        magnet = null;
        groundPos = transform.position.y - groundDistance;
        bouncingPower = bouncingPowerTest;
        rb.gravityScale = gravity;
        SpawnBoucing();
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

    void FixedUpdate()
    {
        if (!isCollected)
        {
            if (isBoucing)
            {
                transform.position = new Vector3(transform.position.x, groundPos, transform.position.z);
                isBoucing = false;
            }

            if (transform.position.y < groundPos && !isBoucing)
            {
                isBoucing = true;

                if (bouncingPower < 0.02f)
                {
                    rb.gravityScale = 0;
                    rb.velocity = Vector2.zero;
                    // 바운스가 종료되면 수집 가능
                    circleCollider2D.enabled = true;
                }
                else
                {
                    rb.velocity = new Vector2(rb.velocity.x * bouncingPowerMult, 0);
                    rb.AddForce(Vector2.up * bouncingPower, ForceMode2D.Impulse);
                    bouncingPower *= bouncingPowerMult;
                }
            }
        }
    }

    public void Collected(Transform _transform)
    {
        circleCollider2D.enabled = false;
        isCollected = true;
        magnet = _transform;
    }

    public float minX = -0.6f, maxX = 0.6f;
    public float minY = 0.5f, maxY = 1.5f;
    void SpawnBoucing()
    {
        float randomX = Random.Range(minX, maxX);
        float randomY = Random.Range(minY, maxY);

        rb.velocity = new Vector2(randomX, randomY);
    }

    [ContextMenu("Reset")]
    public void Reset()
    {
        gameObject.SetActive(false);
        transform.position = new Vector2(transform.position.x, groundPos + groundDistance);
        gameObject.SetActive(true);
    }
}
