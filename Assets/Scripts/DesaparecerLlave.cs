using UnityEngine;


public class Llave : MonoBehaviour
{
    public GameObject puerta;  //Se crea una variable publica para que se pueda referenciar el objeto Door.

    [SerializeField] private ParticleSystem particles;

    private void OnTriggerEnter2D(Collider2D collision) //Metodo que se ejecuta cuando un objeto toque el area de uno de tipo trigger.
    {
        if (collision.CompareTag("Player")) //Ocurre unicamente si el personaje es quien toca el objeto trigger.
        {

    

            if (puerta != null) //Previene que se genere un error si no se asigna el objeto puerta.
            {
                puerta.SetActive(false); //Si hay objeto puerta asignado, se desactiva.
            }

            gameObject.SetActive(false); //Se desactiva el objeto llave una vez que se toca.

            // Sonido de agarrar la llave
            SoundManager.instance.PlaySFX(SoundManager.instance.key);
            particles.Play();
        }
    }
}