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
    public int coinValue;
    public int relicIndex;
    public bool isBloody = false;
    float pullSpeed;

    float groundPos;
    float bouncingPower;

    float bouncingPowerMult = 0.72f;
    float bouncingPowerOrigin = 1.2f;
    float gravity = 0.5f;

    float limitTime = 5f;

    bool isBoucing = false;

    void Awake()
    {
        GM = GameManager.instance;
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
        // 왜 동전에만 NaN 에러가 뜰까
        if(Time.timeScale == 0) return;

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
                    float textSize = 0.5f + coinValue * 0.1f;
                    if (textSize > 1) textSize = 1;
                    GM.player.GainGold(coinValue, textSize, isBloody);
                    gameObject.SetActive(false);
                }

                else if (dropsType == DropsType.relic)
                {
                    // 드랍될 때 이미 풀에서 제거 되었으므로 먹을 땐 제거하지 말자
                    GM.relicManager.GetRelic((Data.RelicIndex)relicIndex, true, true);
                    Destroy(gameObject);
                }

            }
            pullSpeed *= 1.02f;
        }
        else if (Time.time > limitTime && dropsType != DropsType.relic)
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

    const float coinLimitTime = 5;
    public void InitiateCoin(float _groundDistance, int gold, float radiusX, float radiusY)
    {
        GM = GameManager.instance;

        coinValue = gold;
        float coinScale = 0.5f + coinValue * 0.1f;
        if (coinScale > 1) coinScale = 1;
        transform.localScale = new Vector3(coinScale, coinScale, coinScale);

        float theta = UnityEngine.Random.Range(0, 2 * Mathf.PI);
        float randomX = radiusX * Mathf.Cos(theta) * UnityEngine.Random.Range(0, 1f);
        float sinTheta = Mathf.Sin(theta);
        if (sinTheta < -0.5f) sinTheta *= -1;
        float randomY = radiusY * (sinTheta + GM.valueTester.test1) * UnityEngine.Random.Range(0, 1f);
        rb.velocity = new Vector2(randomX, randomY);

        groundPos = transform.position.y - _groundDistance;
        limitTime = Time.time + coinLimitTime;
    }

    public void InitiateRelic(float _groundDistance, int index, float radiusX, float radiusY)
    {
        relicIndex = index;

        float theta = UnityEngine.Random.Range(0, 2 * Mathf.PI);
        float randomX = radiusX * Mathf.Cos(theta) * UnityEngine.Random.Range(0, 1f);
        float randomY = radiusY * (Mathf.Sin(theta) + 1.5f) * UnityEngine.Random.Range(0.2f, 1f);
        rb.velocity = new Vector2(randomX, randomY);

        groundPos = transform.position.y - _groundDistance;
        limitTime = Time.time + coinLimitTime;
    }
}
