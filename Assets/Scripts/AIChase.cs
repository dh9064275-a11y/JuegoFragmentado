using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class AIChase : MonoBehaviour
{
    public GameObject target;
    [SerializeField] private float speed;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void FixedUpdate()
    {
        if (target == null) return;

        Vector2 direction = target.transform.position - transform.position;
        direction.Normalize();

        rb.AddForce(direction * speed * 10f);

      
        if (rb.linearVelocity.magnitude > speed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * speed;
        }

        if (direction.x > 0) spriteRenderer.flipX = true;
        else if (direction.x < 0) spriteRenderer.flipX = false;
    }
}