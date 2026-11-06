using UnityEngine;
using UnityEngine.SceneManagement;

public class BossHP : MonoBehaviour
{
    [SerializeField] private int HPAmount;          // Vida actual (se llena sola en Start)
    [SerializeField] private int MaxHP = 20;        //cuantos golpes aguanta
    [SerializeField] private AudioClip hurtSound;   // Sonido cuando Nadir le pega

    private void Start() // NUEVO
    {
        HPAmount = MaxHP;
        if (BossHPBar.Instance != null)
        {
            BossHPBar.Instance.InitializeHPBar(HPAmount);
        }
    }

    public void TakeDamage(int damage)
    {
        HPAmount -= damage;
        if (BossHPBar.Instance != null)
        {
            BossHPBar.Instance.ChangeCurrentHP(HPAmount);
        } // NUEVO: baja la barra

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