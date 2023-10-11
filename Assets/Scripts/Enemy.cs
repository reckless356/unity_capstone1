using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float moveSpeed = 10f;
    Transform playerTransform;
    Rigidbody2D rb;

    Vector3 direction;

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
        SetDirection();

        // 플레이어와 닿으면 적은 사라짐
        if(Vector3.Distance(transform.position, playerTransform.position) < 1.01f){
            Destroy(gameObject);
        }
    }

    void Move(){
        rb.velocity = direction * moveSpeed;
    }

    void SetDirection(){
        // 플레이어를 향하는 방향
        direction = (playerTransform.position - transform.position).normalized;
    }
}
