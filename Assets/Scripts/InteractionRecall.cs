
using UnityEngine;

public class InteraccionRecuerdo : MonoBehaviour
{
    public GameObject mano;
    public GameObject panelRecuerdo;

    private bool jugadorCerca;

    void Start()
    {
        mano.SetActive(false);
        panelRecuerdo.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorCerca = true;

            if (!panelRecuerdo.activeSelf)
                mano.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorCerca = false;
            mano.SetActive(false);
            panelRecuerdo.SetActive(false);
        }
    }

    public void MostrarRecuerdo()
    {
        mano.SetActive(false);
        panelRecuerdo.SetActive(true);
    }

    public void CerrarRecuerdo()
    {
        panelRecuerdo.SetActive(false);

        if (jugadorCerca)
            mano.SetActive(true);
    }
}
