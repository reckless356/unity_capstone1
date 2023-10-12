using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public delegate void EnemyDiedEventHandler(Enemy enemy);
    /// <summary> 적이 사망하면 발생하는 이벤트 </summary>
    public static event EnemyDiedEventHandler EnemyDied;

    Transform playerTransform;
    Rigidbody2D rb;

    Vector3 direction;
    public float moveSpeed = 10f;
    float playerRange = 0.5f;
    bool isKnockbacking = false;

    // Start is called before the first frame update
    void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Move();

        // 플레이어와 닿으면 적은 사라짐
        if (Vector3.Distance(transform.position, playerTransform.position) < playerRange)
        {
            Die();
        }
    }

    void Move()
    {
        // // 플레이어를 향하는 방향
        // direction = (playerTransform.position - transform.position).normalized;

        // float dotProduct = Vector3.Dot(rb.velocity.normalized, direction);

        // // 가야하는 방향과 현재 속도의 방향이 다를때
        // if (dotProduct < 0)
        // {
        //     // 속도를 줄이고
        //     rb.velocity *= 0.9f;
        //     // 올바른 방향으로 속도 조정
        //     rb.AddForce(direction * moveSpeed * 0.1f, ForceMode2D.Force);
        // }

        // // 최대 속도를 초과하지 않을때
        // else if (Vector3.Dot(rb.velocity, direction) < moveSpeed)
        // {
        //     // 가야하는 방향으로 힘을 가함
        //     rb.AddForce(direction * moveSpeed * 0.1f, ForceMode2D.Impulse);
        // }

        // 넉백중이 아니라면
        if (!isKnockbacking)
        {
            direction = (playerTransform.position - transform.position).normalized;
            rb.velocity = direction * moveSpeed;
        }
        else
        {
            rb.velocity *= 0.92f;
        }
    }

    // 공격을 받음 (외부에서 호출)
    public void Attacked(Summon summon)
    {
        StartCoroutine(Knockback(summon.transform, summon.attackForce));
    }

    IEnumerator Knockback(Transform opponent, float power)
    {
        isKnockbacking = true;
        rb.velocity = Vector3.zero;

        // 방향과 힘을 구해서 넉백
        Vector3 forceDirection = (transform.position - opponent.position).normalized;
        Vector3 force = forceDirection * power;
        rb.AddForce(force, ForceMode2D.Impulse);

        yield return new WaitForSeconds(2f);
        isKnockbacking = false;
    }


    /// <summary>
    /// 적이 사망할때 호출, 구독중인 클래스에 이벤트 전달
    /// </summary>
    private void Die()
    {
        if (EnemyDied != null)
        {
            EnemyDied(this); // 이벤트 발생 
        }

        gameObject.SetActive(false);
    }
}
