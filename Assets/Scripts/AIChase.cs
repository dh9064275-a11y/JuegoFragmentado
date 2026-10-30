using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class AIChase : MonoBehaviour
{
    public GameObject target;
    [SerializeField] private float speed;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (target == null) return;

        // Calculamos la dirección exacta hacia el jugador (X e Y)
        Vector2 direction = target.transform.position - transform.position;

        // Normalizamos para que la velocidad sea constante en cualquier dirección
        direction.Normalize();

        // Aplicamos la velocidad física para que vuele hacia el objetivo
        rb.linearVelocity = direction * speed;
    }
}