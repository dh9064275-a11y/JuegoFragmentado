using UnityEngine;

public class Llave : MonoBehaviour
{
    public GameObject puerta;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Nadir")
        {
            if (puerta != null)
            {
                puerta.SetActive(false);
            }

            gameObject.SetActive(false);
        }
    }
}