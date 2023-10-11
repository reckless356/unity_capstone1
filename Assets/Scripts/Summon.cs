using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Summon : MonoBehaviour
{
    public PlayerSummon playerSummon;
    public Transform playerTransform;
    Rigidbody2D rb;
    
    /// <summary> 나의 원래 위치 </summary>
    public Vector3 myOriginPos;
    public float moveSpeed = 10f;

    public Vector3 direction;
    public Vector3 chasingDirection;
    public enum State{
        idle, chasing
    }
    public State state;

    // Start is called before the first frame update
    void Start()
    {
        playerTransform = playerSummon.transform;
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        SetDirection();
        Move();
    }

    void Move()
    {
        rb.velocity = direction * moveSpeed;
    }

    public void StartChasing(Vector3 chasingPos){
        chasingDirection = chasingPos - transform.position;
        state = State.chasing;
    }

    public void StartIdle(){
        state = State.idle;
    }

    void SetDirection()
    {
        switch(state){
            case State.idle:
                // 내 위치에 있다면
                if(Vector3.Distance(myOriginPos, transform.position) < 1.01f)
                    direction = Vector3.zero;
                
                // 아니면 내 위치로 이동
                else
                    direction = (myOriginPos - transform.position).normalized;
                break;

            case State.chasing:
                // 적을 추격하는 방향
                direction = chasingDirection;
                break;
        }
    }


}
