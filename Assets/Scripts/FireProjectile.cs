using UnityEngine;

public class FireProjectile : MonoBehaviour
{
    [SerializeField] private float tiempoVida = 4f;
    [SerializeField] private int dano = 1;

    private void Start()
    {
        Destroy(gameObject, tiempoVida);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            HP vidaJugador = other.GetComponent<HP>();

            if (vidaJugador != null)
            {
                vidaJugador.TakeDamage(dano);

                if (SoundManager.instance != null)
                {
                    SoundManager.instance.PlaySFX(
                        SoundManager.instance.hurt
                   );
                }
            }

            Destroy(gameObject);
        }
    }
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (rb.linearVelocity.sqrMagnitude > 0.01f)
        {
            float angulo = Mathf.Atan2(rb.linearVelocity.y, rb.linearVelocity.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angulo);
        }
    }
}
