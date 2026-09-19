using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarEscena : MonoBehaviour
{
    public int numeroEscena = 2; //Variable definida que indica el numero de la escena a ir. Tiene que estar correctamente asignada en la ventana de Build Settings.

    private void OnTriggerEnter2D(Collider2D collision) //Metodo que se ejecuta cuando un objeto toque el area de uno de tipo trigger.
    {
        if (collision.CompareTag("Player")) //Se ejecuta unicamente si el personaje es quien toca el trigger.
        {
            SceneManager.LoadScene(numeroEscena); //Carga la escena indicada en la variable numeroEscena.
        }
    }
}