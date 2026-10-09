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
    }
}