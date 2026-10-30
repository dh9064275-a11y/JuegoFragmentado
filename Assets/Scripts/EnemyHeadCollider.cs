using UnityEngine;

public class EnemyHeadCollider : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy Weak Point"))
        {
            Destroy(other.transform.parent.gameObject);
            SoundManager.instance.PlaySFX(SoundManager.instance.enemyDeath);
        }
        else if (other.CompareTag("BossWeakPoint"))
        {
            // Le saca un golpe al jefe
            other.transform.parent.GetComponent<BossHP>().TakeDamage(1);

            // Rebote: Nadir sale despedido para arriba y no se queda encima del jefe
            GetComponent<Rigidbody2D>().AddForce(new Vector2(0, 10), ForceMode2D.Impulse);
        }
    }
}