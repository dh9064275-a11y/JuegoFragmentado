
using UnityEngine;

public class HeadWeakPoint : MonoBehaviour
{
    [Header("Rebote del jugador")]
    [SerializeField] private float fuerzaEmpujeBoss = 5f;

    [Header("Cooldowns")]
    [SerializeField] private float tiempoInvulnerable = 1f;
    [SerializeField] private float cooldownAtaque = 1.5f;
    [SerializeField] private float retrasoAtaque = 2f;

    private float tiempoSiguienteGolpe = 0f;
    private float tiempoSiguienteAtaque = 0f;   

    [Header("Ataque de espinas")]
    [SerializeField] private GameObject EspinaFuego;
    [SerializeField] private Transform puntoDisparo;
    [SerializeField] private int cantidadEspinas = 4;
    [SerializeField] private float velocidadEspinas = 6f;

    [Header("Vida del jefe")]
    [SerializeField] private BossHP bossHP;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        Rigidbody2D rbJugador = collision.gameObject.GetComponent<Rigidbody2D>();

        if (rbJugador != null)
        {
            float direccionX = collision.transform.position.x > transform.position.x ? 1f : -1f;

            rbJugador.linearVelocity = new Vector2(
                direccionX * fuerzaEmpujeBoss,
                0f
            );
        }

        //cCooldown de escudo
        if (Time.time >= tiempoSiguienteGolpe)
        {
            if (bossHP != null)
            {
                bossHP.TakeDamage(1);
                tiempoSiguienteGolpe = Time.time + tiempoInvulnerable;
            }
        }

        if (Time.time >= tiempoSiguienteAtaque)
        {
            Invoke(nameof(DispararEspinasFuego), retrasoAtaque);

            tiempoSiguienteAtaque = Time.time + cooldownAtaque;
        }
    }

    void DispararEspinasFuego()
    {
        if (EspinaFuego == null || puntoDisparo == null)
            return;

        int cantidad = 8;

        float incrementoAngulo = 360f / cantidad;

        for (int i = 0; i < cantidad; i++)
        {
            float angulo = i * incrementoAngulo;

            Vector2 direccion = new Vector2(
                Mathf.Cos(angulo * Mathf.Deg2Rad),
                Mathf.Sin(angulo * Mathf.Deg2Rad)
            );

            GameObject espina = Instantiate(
                EspinaFuego,
                puntoDisparo.position,
                Quaternion.identity
            );

            Rigidbody2D rb = espina.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                rb.gravityScale = 0;
                rb.linearVelocity = direccion.normalized * velocidadEspinas;
            }
        }
    }

}
