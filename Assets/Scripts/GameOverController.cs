using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
    // Guarda en que nivel murio el jugador, para que Retry vuelva a ese
    public static string lastLevel = "Fragmentado Nivel 1";

    public void Retry()
    {
        SceneManager.LoadScene(lastLevel);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
