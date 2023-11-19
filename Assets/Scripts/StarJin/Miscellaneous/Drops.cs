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

    public float pullSpeedStart = 2.5f;
    float pullSpeed;
    public int coinValue;

    float groundPos;
    float bouncingPower;

    float bouncingPowerMult = 0.7f;
    float bouncingPowerOrigin = 1;
    float gravity = 0.5f;

    bool isBoucing = false;

    void Awake()
    {
        // 콜라이더 사전을 만든다 (Summon의 시야 감지에서 사용)
        Dictionaries.colliderDropsDict[circleCollider2D] = this;
        Dictionaries.gameobjectDropsDict[this.gameObject] = this;
    }

    void OnEnable()
    {
        circleCollider2D.enabled = false;
        isCollected = false;
        magnet = null;
        bouncingPower = bouncingPowerOrigin;
        rb.gravityScale = gravity;
        pullSpeed = pullSpeedStart;
    }

    void Update()
    {
        // 수집 되었다면
        if (isCollected)
        {
            pullSpeed += Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, magnet.position, pullSpeed * Time.deltaTime);
            float sqrDistance = (transform.position - magnet.position).sqrMagnitude;

            // 대상에 딱 붙으면 사라짐
            if (sqrDistance < 0.02f)
            {
                gameObject.SetActive(false);

                // Drops가 코인일 때
                GameManager.instance.player.GainGold(coinValue);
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

            if (transform.position.y < groundPos && !isBoucing && rb.velocity.y < 0)
            {
                isBoucing = true;

                if (bouncingPower < 0.02f)
                {
                    rb.gravityScale = 0;
                    rb.velocity = Vector2.zero;
                }
                else
                {
                    // 첫 바운스 이후 수집 가능
                    if (!circleCollider2D.enabled) circleCollider2D.enabled = true;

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
        rb.gravityScale = 0;
        magnet = _transform;
    }

    public void InitiateCoin(float _groundDistance, int gold, float _minX = -0.6f, float _maxX = 0.6f, float _minY = 0.8f, float _maxY = 1.6f)
    {
        float randomX = Random.Range(_minX, _maxX);
        float randomY = Random.Range(_minY, _maxY);
        coinValue = gold;
        float coinScale = 0.5f + coinValue * 0.1f;
        transform.localScale = new Vector3(coinScale, coinScale, coinScale);

        rb.velocity = new Vector2(randomX, randomY);

        groundPos = transform.position.y - _groundDistance;
    }
}
