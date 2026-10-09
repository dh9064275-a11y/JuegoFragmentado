using UnityEngine;


public class AddPoints : MonoBehaviour
{
    public int pointsToAdd;
    //[SerializeField] private ParticleSystem particles;


    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            //particles.Play();
            PointSytem.Instance.AddingPoints(pointsToAdd);
            other.gameObject.GetComponent<HP>().GainHealth(20);

            // Sonido de recuperar vida
            SoundManager.instance.PlaySFX(SoundManager.instance.heal);
            
            Destroy(gameObject);
        }
    }
}
