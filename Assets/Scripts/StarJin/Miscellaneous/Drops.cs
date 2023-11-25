using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Drops : MonoBehaviour
{
    public enum DropsType
    {
        coin, relic
    }
    GameManager GM;

    [SerializeField]
    CircleCollider2D circleCollider2D;
    [SerializeField]
    Rigidbody2D rb;
    [SerializeField]
    DropsType dropsType;

    bool isCollected = false;
    Transform targetMagnet;

    public float pullSpeedStart = 2f;
    float pullSpeed;
    public int coinValue;
    public int relicIndex;

    float groundPos;
    float bouncingPower;

    float bouncingPowerMult = 0.72f;
    float bouncingPowerOrigin = 1.2f;
    float gravity = 0.5f;

    float limitTime = 10f;

    bool isBoucing = false;

    void Awake()
    {
        // 콜라이더 사전을 만든다 (Summon의 시야 감지에서 사용)
        Dictionaries.colliderDropsDict[circleCollider2D] = this;
        Dictionaries.gameobjectDropsDict[this.gameObject] = this;
    }

    private void Start()
    {
        GM = GameManager.instance;
    }

    void OnEnable()
    {
        circleCollider2D.enabled = false;
        isCollected = false;
        targetMagnet = null;
        bouncingPower = bouncingPowerOrigin;
        rb.gravityScale = gravity;
        pullSpeed = pullSpeedStart;
    }

    void Update()
    {
        // 수집 되었다면
        if (isCollected)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetMagnet.position, pullSpeed * Time.deltaTime);
            float sqrDistance = (transform.position - targetMagnet.position).sqrMagnitude;

            // 대상에 딱 붙으면 사라짐
            if (sqrDistance < 0.02f)
            {
                if (dropsType == DropsType.coin)
                {
                    //GM.player.GainGold(coinValue);
                    GM.shopManager.Refresh();
                    //GM.shopController.Refresh();
                    float textSize = 0.5f + coinValue * 0.1f;
                    GM.player.GainGold(coinValue, textSize);
                    //GM.shopController.Refresh();
                    gameObject.SetActive(false);
                }

                else if (dropsType == DropsType.relic)
                {
                    GM.relicManager.GetRelic(relicIndex);
                    Destroy(gameObject);
                }

            }
            pullSpeed *= 1.02f;
        }
        else if (Time.time > limitTime)
            Collected(GM.player.transform);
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
        targetMagnet = _transform;
    }

    public void InitiateCoin(float _groundDistance, int gold, float _minX = -0.6f, float _maxX = 0.6f, float _minY = 0.8f, float _maxY = 1.6f)
    {
        coinValue = gold;
        float coinScale = 0.5f + coinValue * 0.1f;
        transform.localScale = new Vector3(coinScale, coinScale, coinScale);

        float randomX = UnityEngine.Random.Range(_minX, _maxX);
        float randomY = UnityEngine.Random.Range(_minY, _maxY);
        rb.velocity = new Vector2(randomX, randomY);
        groundPos = transform.position.y - _groundDistance;
        limitTime = Time.time + 10f;
    }

    public void InitiateRelic(float _groundDistance, int index, float _minX = -0.6f, float _maxX = 0.6f, float _minY = 0.8f, float _maxY = 1.6f)
    {
        relicIndex = index;

        float randomX = UnityEngine.Random.Range(_minX, _maxX);
        float randomY = UnityEngine.Random.Range(_minY, _maxY);
        rb.velocity = new Vector2(randomX, randomY);
        groundPos = transform.position.y - _groundDistance;
        limitTime = Time.time + 10f;
    }
}
