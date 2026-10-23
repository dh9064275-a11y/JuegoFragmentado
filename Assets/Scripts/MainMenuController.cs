using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    // Carga el primer nivel
    public void Play()
    {
        SceneManager.LoadScene("Fragmentado Nivel 1");
    }

    // Cierra el juego. Solo funciona en el .exe; en el navegador no hace nada
    public void Quit()
    {
        Application.Quit();
    }
}