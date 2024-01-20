using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Player : Entity
{
    [SerializeField]
    Transform spriteTF;
    [SerializeField]
    Camera cam;
    [SerializeField]
    Slider hpSlider;

    public float hpRegen = 1f;

    Vector3 targetPosition;
    bool isMouseMoving = false;

    public float savedGold = 0f;

    protected override void Start()
    {
        base.Start();
        targetPosition = transform.position;
        curHp = maxHp;
        RefreshHpSlider();
        StartCoroutine(RegenerateHP());
    }

    float nextTick = 0;
    protected override void Update()
    {
        base.Update();

        if (!isDied)
            MovePlayer();

        // 1틱 (0.1초) 안에 너무많은 코인을 습득하면 텍스트를 합치자
        if (Time.time > nextTick)
        {
            nextTick = Time.time + tick;
            coinNumPerTick = 0;
        }
    }

    // 디버깅용
    private void OnDrawGizmos()
    {
        if (GM)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(GM.playerPosPredict, 0.5f);
        }
    }

    private void OnCollisionStay2D(Collision2D other)
    {
        // 적과의 충돌만 감지
        if (!other.gameObject.CompareTag("Enemy")) return;

        Enemy enemy = Dictionaries.colliderEnemyDict[other.collider as CircleCollider2D];
        enemy.isPlayerTouching = true;
    }

    // 플레이어와 떨어지면 호출
    private void OnCollisionExit2D(Collision2D other)
    {
        // 적과의 충돌만 감지
        if (!other.gameObject.CompareTag("Enemy")) return;

        Enemy enemy = Dictionaries.colliderEnemyDict[other.collider as CircleCollider2D];
        enemy.isPlayerTouching = false;
    }

    // 소수점 gold만큼을 더하고 1원을 넘는다면 true
    public bool AddGold(float gold)
    {
        savedGold += gold;
        if (savedGold > 1)
        {
            savedGold -= 1;
            return true;
        }
        else return false;
    }

    protected void RefreshHpSlider()
    {
        if (curHp <= 0) hpSlider.value = 0;
        else hpSlider.value = curHp / (float)maxHp;
    }

    float remainRegen;
    const float regenBoostA = 0.03f;
    // 1초마다 체력 1% 회복, 플레이어는 체력이 적을수록 더 빨리 회복
    IEnumerator RegenerateHP()
    {
        while (!isDied)
        {
            float regenBoost = 1 - (float)curHp / maxHp; // 1 ~ 0
            float regen = maxHp * ((0.01f + regenBoostA * regenBoost) * hpRegen);
            remainRegen += regen % 1;
            if (remainRegen >= 1)
            {
                remainRegen--;
                regen++;
            }
            curHp += (int)regen;
            if (curHp > maxHp) curHp = maxHp;
            RefreshHpSlider();
            GM.bloodEffect.SetBloodEffect((float)curHp / maxHp);

            yield return Util.wait1sec;
        }
    }

    public override int Damaged(int damage, int crit = 0, int critDamage = 200)
    {
        int ret = base.Damaged(damage, crit, critDamage);
        RefreshHpSlider();
        GM.bloodEffect.SetBloodEffect((float)curHp / maxHp);

        // 보스에게 공격받으면 보스의 화가 절반으로 감소
        if (GM.playerSummon.combatBoss) GM.playerSummon.combatBoss.angerTime *= 0.5f;
        return ret;
    }

    protected override IEnumerator Dying()
    {
        bodyCollider.enabled = false;
        for (float f = 1.0f; f > 0; f -= 0.05f)
        {
            Color fadeColor = childSR.color;
            fadeColor.a = f;
            childSR.color = fadeColor;
            yield return new WaitForSeconds(0.1f);
        }
        //gameObject.SetActive(false);
        GM.endingControl.PrintEnding();
    }

    void MovePlayer()
    {
        KeyboardMove();
        MouseMove();

        if (!isKeboardMoving && !isMouseMoving)
        {
            straightTime -= Time.deltaTime;
            if (straightTime < 0) straightTime = 0;
            GM.playerPosPredict = (Vector2)GM.playerPos + prevDirection * GM.playerData.moveSpeed * straightTime / straightTimeMax;
        }
    }

    bool isKeboardMoving = false;
    void KeyboardMove()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            horizontal = -1f;
            Vector3 scale = spriteTF.localScale;
            scale.x = -1;
            spriteTF.localScale = scale;
        }
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            horizontal = 1f;
            Vector3 scale = spriteTF.localScale;
            scale.x = 1;
            spriteTF.localScale = scale;
        }

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            vertical = 1f;
        else if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            vertical = -1f;


        if (horizontal != 0 || vertical != 0)
        {
            isKeboardMoving = true;
            targetPosition = transform.position;
            Vector2 inputVecNorm = new Vector2(horizontal, vertical).normalized;
            Util.MoveToDirection(rb, inputVecNorm, GameManager.instance.playerData.moveSpeed);
            SetPlayerPosPredict(inputVecNorm);
            AnimationAndFlip(inputVecNorm);
        }
        else
        {
            isKeboardMoving = false;
            rb.velocity = Vector2.zero;
            AnimationAndFlip(Vector2.zero);
        }
    }

    public float straightTime = 0;
    const float straightTimeMax = 2;
    Vector2 prevDirection = Vector2.one;
    void SetPlayerPosPredict(Vector2 dir)
    {
        float dot = Vector2.Dot(dir, prevDirection);
        if (dot > 0.996f) straightTime += Time.deltaTime;
        else if (dot < -0.5f) straightTime *= 0.5f;
        else straightTime -= Time.deltaTime * 2;
        straightTime = Mathf.Clamp(straightTime, 0, straightTimeMax);
        GM.playerPosPredict = (Vector2)GM.playerPos + dir * GM.playerData.moveSpeed * straightTime / straightTimeMax;

        prevDirection = dir;
    }

    void MouseMove()
    {
        if (Input.GetMouseButton(1) && Input.mousePosition.x > Screen.width * 0.15) // 우클릭 감지 (1은 마우스 오른쪽 버튼)
        {
            float desiredDepth = 0;

            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            Plane plane = new Plane(Vector3.forward, new Vector3(0, 0, desiredDepth));

            if (plane.Raycast(ray, out float enter))
            {
                targetPosition = ray.GetPoint(enter);
                targetPosition.z = transform.position.z; // z-좌표는 변경하지 않음
            }
            isMouseMoving = true;
        }

        if ((transform.position - targetPosition).sqrMagnitude < 0.1f)
        {
            isMouseMoving = false;
        }

        if (isMouseMoving)
        {
            Vector2 moveDirectionNorm = (targetPosition - transform.position).normalized;
            Util.MoveToDirection(rb, moveDirectionNorm, GameManager.instance.playerData.moveSpeed);
            SetPlayerPosPredict(moveDirectionNorm);
            AnimationAndFlip(moveDirectionNorm);
        }
    }

    void AnimationAndFlip(Vector2 moveDirection)
    {
        // 애니메이션 속도 설정
        anim.SetFloat("Speed", moveDirection.magnitude);
        animShadow.SetFloat("Speed", moveDirection.magnitude);

        // 스프라이트 뒤집기
        if (moveDirection.x != 0)
        {
            Vector3 scale = spriteTF.localScale;
            scale.x = moveDirection.x > 0 ? 1 : -1; // 오른쪽 이동 시 1, 왼쪽 이동 시 -1
            spriteTF.localScale = scale;
        }
    }

    public void PaybackCoin(int price)
    {
        StartCoroutine(DropCoin(price, 1));
    }

    NumberEffect prevEffect;
    int prevGold;
    int delayedGold = 0;
    bool isDelayed = false;
    float prevTextSize;

    int coinNumPerTick = 0;
    const int maxCoinPerTick = 3;
    const float tick = 0.6f;
    // 골드 습득 후 텍스트 띄우기 (플레이어 버전)
    public void GainGold(int gold, float textSize, bool bloody = false)
    {
        string effect;

        coinNumPerTick++;
        if (coinNumPerTick > maxCoinPerTick)
        {
            delayedGold += gold;
            effect = prevGold + delayedGold > 0 ? $"+{prevGold + delayedGold}G" : $"{prevGold + delayedGold}G";
            prevTextSize += 0.01f;
            if (prevTextSize > 2) prevTextSize = 2;
            prevEffect.Initiate(effect, GM.goldColor, prevTextSize);
            prevEffect.RestartAnim();
            isDelayed = true;
            return;
        }
        else if (isDelayed)
        {
            GM.playerData.gold += delayedGold;
            GM.endingControl.goldNum += delayedGold;
            GM.shopManager.Refresh();
            isDelayed = false;

            delayedGold = 0;
        }

        Color color = bloody ? GM.bloodyColor : GM.goldColor;
        effect = gold > 0 ? $"+{gold}G" : $"{gold}G";

        Vector3 textPos = GetRandomTextPos();

        var damageEffect = GM.pool.Get(PoolManager.PoolIndex.damageEffect, textPos);
        prevEffect = damageEffect.GetComponent<NumberEffect>();
        prevEffect.Initiate(effect, color, textSize);
        prevGold = gold;
        prevTextSize = textSize;

        GM.playerData.gold += gold;
        GM.endingControl.goldNum += gold;
        GM.shopManager.Refresh();
        GM.audioManager.PlaySfx(AudioManager.Sfx.coinCollect);
    }

    Vector3 GetRandomTextPos()
    {
        float pY = transform.position.y + bodyCollider.radius * Random.Range(2f, 4.8f);
        float pX = transform.position.x + bodyCollider.radius * Random.Range(-1.2f, 1.2f);
        return new Vector3(pX, pY, transform.position.z);
    }

    public void DisplayText(string str, float textSize, Color color)
    {
        Vector3 textPos = GetRandomTextPos();

        var damageEffect = GM.pool.Get(PoolManager.PoolIndex.damageEffect, textPos);
        var effect = damageEffect.GetComponent<NumberEffect>();
        effect.Initiate(str, color, textSize, false);
        effect.StartCustomAnim(1 / 3f);
    }
}
