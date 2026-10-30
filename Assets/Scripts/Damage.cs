using UnityEngine;

public class Damage : MonoBehaviour
{
    [SerializeField] private int damage = 20; // Cuanta vida le saca al player por golpe
    [SerializeField] private float fuerzaEmpuje = 10f; // Cuanto empuja al player al golpearlo
        [SerializeField] private AudioClip hitSound; // Sonido propio del que pega

    void OnCollisionEnter2D(Collision2D other)
    {
        // Solo pega si Nadir NO esta arriba suyo.
        // Si viene de arriba es porque le esta pegando en la cabeza
        if (other.gameObject.tag == "Player" && other.transform.position.y < transform.position.y)
        {
            // Le saca vida (si llega a 0, HP lo manda al Game Over)
            other.gameObject.GetComponent<HP>().TakeDamage(damage);
            SoundManager.instance.PlaySFX(SoundManager.instance.hurt);

            // Si este enemigo tiene un sonido propio, lo hace sonar tambien
            if (hitSound != null)
            {
                SoundManager.instance.PlaySFX(hitSound);
            }
            

            // Empuje: calculamos la direccion que va del enemigo hacia el player
            Rigidbody2D rbPlayer = other.gameObject.GetComponent<Rigidbody2D>();
            Vector2 direccion = (other.transform.position - transform.position).normalized;
            rbPlayer.AddForce(direccion * fuerzaEmpuje, ForceMode2D.Impulse);
        }
    }
}
