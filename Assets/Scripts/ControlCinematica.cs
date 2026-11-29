
using UnityEngine;
using UnityEngine.Video;

public class ControlCinematica : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private Nadir nadir;
    [SerializeField] private GameObject hpBar;

    private Rigidbody2D rb;

    // Recuerda si la cinematica ya se reprodujo
    private static bool cinematicaReproducida = false;

    void Start()
    {
        rb = nadir.GetComponent<Rigidbody2D>();

        // Si ya se reprodujo, saltamos directamente al nivel
        if (cinematicaReproducida)
        {
            videoPlayer.Stop();
            videoPlayer.targetCameraAlpha = 0f;
            videoPlayer.enabled = false;

            nadir.enabled = true;
            hpBar.SetActive(true);
            rb.simulated = true;

            Debug.Log("Cinematica ya reproducida. Comienza el nivel.");
            return;
        }

        // Primera vez: marcamos la cinematica como reproducida
        cinematicaReproducida = true;

        // Bloquea a Nadir durante el video
        nadir.enabled = false;
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
        hpBar.SetActive(false);

        // Prepara el video
        videoPlayer.targetCameraAlpha = 1f;
        videoPlayer.enabled = true;

        // Detecta cuando termina
        videoPlayer.loopPointReached += FinalizarCinematica;

        // En la web solo se pueden reproducir videos por URL: 
        videoPlayer.url = System.IO.Path.Combine(Application.streamingAssetsPath, "CinematicaInicio.mp4");

        // Reproduce la cinematica
        videoPlayer.Play();
    }

    private void FinalizarCinematica(VideoPlayer vp)
    {
        // Oculta y detiene el video
        videoPlayer.targetCameraAlpha = 0f;
        videoPlayer.Stop();
        videoPlayer.enabled = false;

        // Reactiva a Nadir
        rb.simulated = true;
        nadir.enabled = true;
        hpBar.SetActive(true);

        videoPlayer.loopPointReached -= FinalizarCinematica;

        Debug.Log("Cinematica finalizada. Comienza el juego.");
    }

    private void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= FinalizarCinematica;
        }
    }
}
