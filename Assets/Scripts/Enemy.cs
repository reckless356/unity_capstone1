using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float moveSpeed = 10f;
    Transform playerTransform;
    Rigidbody rb;

    Vector3 direction;

    // Start is called before the first frame update
    void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Move();
        Set_Direction();
    }

    void Move(){
        rb.velocity = direction * moveSpeed;
    }

    void Set_Direction(){
        direction = (playerTransform.position - transform.position).normalized;
    }
}
