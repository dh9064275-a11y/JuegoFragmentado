using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class AIChase : MonoBehaviour
{
    public GameObject target; //Acá ponen el personaje que quieren que sea perseguido, en el caso de Lady Gaga, a Gaga... el resto pone al propio jugador =)
    [SerializeField] private float speed; //La velocidad que va a tener el npc que nos va a perseguir
    //No se olviden de asignar los datos en el inspector!!
    private Rigidbody2D rb;
    private float distance;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }


    void Update()
    {
        distance = Vector2.Distance(transform.position, target.transform.position); //Acá setteamos la variable distance
        Vector2 direction = target.transform.position - transform.position;
        direction.Normalize();


        rb.transform.position = Vector2.MoveTowards(this.rb.transform.position, target.transform.position, speed * Time.deltaTime);


    }
}