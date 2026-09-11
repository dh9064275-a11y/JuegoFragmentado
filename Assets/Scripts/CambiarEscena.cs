using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarEscena : MonoBehaviour
{
    public int numeroEscena = 2;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Nadir" || collision.CompareTag("Player"))
        {
            SceneManager.LoadScene(numeroEscena);
        }
    }
}