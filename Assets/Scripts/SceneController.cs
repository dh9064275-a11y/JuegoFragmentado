using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(gameObject);
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.P))
        {
            PauseGame();
        }

        if (Input.GetKey(KeyCode.L))
        {
            ResumeGame();
        }

        if (Input.GetKey(KeyCode.R))
        {
            RestartGame();
        }

        if (Input.GetKey(KeyCode.Escape))
        {
            Quit();
        }

    }

    void PauseGame()
    {
        Time.timeScale = 0;
    }

    void ResumeGame()
    {
        Time.timeScale = 1;
    }

    void RestartGame()
    {
        SceneManager.LoadScene("Fragmentado Nivel 1");
    }

    void Quit()
    {
        Application.Quit();
    }
}
