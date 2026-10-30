using UnityEngine;

public class MonsterPickup : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        // Solo reacciona si la toca el jugador
        if (other.CompareTag("Player"))
        {
            // Le da el poder del doble salto a Nadir
            Nadir.hasDoubleJump = true;
            
            // Suena al tomarla
            SoundManager.instance.PlaySFX(SoundManager.instance.monster);

            // La lata desaparece
            Destroy(gameObject);
        }
    }
}
