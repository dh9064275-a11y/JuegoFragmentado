using UnityEngine;
using UnityEngine.SceneManagement;

public class BossHP : MonoBehaviour
{
    [SerializeField] private int HPAmount = 3; // Cuantos golpes en la cabeza aguanta
    [SerializeField] private AudioClip hurtSound; // Sonido cuando Nadir le pega

    
    public void TakeDamage(int damage)
    {
        HPAmount -= damage;

        // Suena cada vez que recibe un golpe
        if (hurtSound != null)
        {
            SoundManager.instance.PlaySFX(hurtSound);
        }

        // Sin vida: gano Nadir, vamos a la pantalla de victoria
        if (HPAmount <= 0)
        {
            SceneManager.LoadScene("Victory");
        }
    }
}
