using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField]
    Transform spriteTF;
    [SerializeField]
    Animator anim;
    [SerializeField]
    Animator animShadow;
    [SerializeField]
    Camera cam;
    [SerializeField]
    CircleCollider2D bodyCollider;
    [SerializeField]
    Rigidbody2D rb;

    Vector3 targetPosition;
    bool isMoving = false;

    public float savedGold = 0f;

    private void Start()
    {
        targetPosition = transform.position;
    }

    private void Update()
    {
        MovePlayer();
    }

    // gold만큼을 더하고, coin원짜리 동전이 몇개 생성될지를 리턴
    public int AddGold(float gold, int coin)
    {
        savedGold += gold;
        int coinNum = (int)savedGold / coin;
        savedGold -= coinNum * coin;
        return coinNum;
    }

    void MovePlayer()
    {
        KeyboradMove();
        MouseMove();
    }

    void KeyboradMove()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (Input.GetKey(KeyCode.A))
        {
            horizontal = -1f;
            Vector3 scale = spriteTF.localScale;
            scale.x = -1;
            spriteTF.localScale = scale;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            horizontal = 1f;
            Vector3 scale = spriteTF.localScale;
            scale.x = 1;
            spriteTF.localScale = scale;
        }

        if (Input.GetKey(KeyCode.W))
            vertical = 1f;
        else if (Input.GetKey(KeyCode.S))
            vertical = -1f;


        if (horizontal != 0 || vertical != 0)
        {
            targetPosition = transform.position;
            Vector2 inputVec = new Vector2(horizontal, vertical);
            Util.MoveToDirection(rb, inputVec.normalized, GameManager.instance.playerData.moveSpeed);
            AnimationAndFlip(inputVec);
        }
        else
        {
            rb.velocity = Vector2.zero;
            AnimationAndFlip(Vector2.zero);
        }
    }

    void MouseMove()
    {
        if (Input.GetMouseButton(1)) // 우클릭 감지 (1은 마우스 오른쪽 버튼)
        {
            targetPosition = cam.ScreenToWorldPoint(Input.mousePosition);
            targetPosition.z = transform.position.z; // z-좌표는 변경하지 않음
            isMoving = true;
        }

        if (Input.mousePosition.x <= Screen.width * 0.15) {
            isMoving = false;
        }

        if ((transform.position - targetPosition).sqrMagnitude < 0.1f)
        {
            isMoving = false;
        }

        if (isMoving)
        {
            Vector2 moveDirection = targetPosition - transform.position;
            Util.MoveToDirection(rb, moveDirection.normalized, GameManager.instance.playerData.moveSpeed);

            AnimationAndFlip(moveDirection);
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

    public void GainGold(int gold)
    {
        GameManager GM = GameManager.instance;
        Color color = GM.goldColor;
        string effect = $"+{gold}G";

        float pY = transform.position.y + bodyCollider.radius * Random.Range(2f, 4.8f);
        float pX = transform.position.x + bodyCollider.radius * Random.Range(-1.2f, 1.2f);
        Vector3 textPos = new Vector3(pX, pY, transform.position.z);

        var damageEffect = GM.pool.Get(PoolManager.PoolIndex.damageEffect, textPos);
        damageEffect.GetComponent<NumberEffect>().Initiate(effect, color, 0.8f);

        GM.playerData.gold += gold;
    }
}
