
using UnityEngine;
using System.Collections;

public class MonsterPickup : MonoBehaviour
{
    public GameObject cartelHabilidad;
    public float duracionCartel = 3f;

    private bool recogida = false;

    void Start()
    {
        if (cartelHabilidad != null)
            cartelHabilidad.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !recogida)
        {
            recogida = true;

            // Desbloquea el doble salto
            Nadir.hasDoubleJump = true;

            // Reproduce el sonido
            SoundManager.instance.PlaySFX(SoundManager.instance.monster);

            // Desactiva la Monster visualmente
            foreach (SpriteRenderer sr in GetComponentsInChildren<SpriteRenderer>())
                sr.enabled = false;

            // Desactiva sus colisionadores
            foreach (Collider2D col in GetComponentsInChildren<Collider2D>())
                col.enabled = false;

            // Muestra el cartel
            StartCoroutine(MostrarCartel());
        }
    }

    IEnumerator MostrarCartel()
    {
        if (cartelHabilidad != null)
        {
            cartelHabilidad.SetActive(true);

            yield return new WaitForSeconds(duracionCartel);

            cartelHabilidad.SetActive(false);
        }

        // Destruye la Monster al finalizar
        Destroy(gameObject);
    }
}
