using UnityEngine;
using UnityEngine.SceneManagement;
public class Nadir : MonoBehaviour
{
    [SerializeField] private float speed = 8f;
    private Rigidbody2D rb;
    private float horizontal;
    [SerializeField] private float JumpForce = 8f;
    private Animator animator; // Agregamos variable Animator
    private SpriteRenderer renderer;

    // Variables para fijar limites
    [SerializeField] private float leftLimit;
    [SerializeField] private float rightLimit;
    [SerializeField] private float bottomLimit;
    [SerializeField] private float topLimit;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent <Animator>();
        renderer = GetComponent<SpriteRenderer>();
    }


    // Lee el teclado en cada frame: mueve a Nadir en X y lo hace saltar si esta en el suelo.
    void Update()
    {
        // -1 si vas a la izquierda, 1 a la derecha, 0 si no tocas nada
        horizontal = Input.GetAxis("Horizontal");

        // Lo desplaza en X. deltaTime hace que la velocidad no dependa de los FPS
        rb.transform.Translate(new Vector2(horizontal, 0) * Time.deltaTime * speed);

        // Salta solo si apretas espacio Y ademas esta pisando el suelo
        if (Input.GetKeyDown(KeyCode.Space) && GroundCollider.isGrounded == true)
        {
            // Empujon instantaneo hacia arriba
            rb.AddForce(new Vector2(0, JumpForce), ForceMode2D.Impulse);

            // Sonido del salto
            SoundManager.instance.PlaySFX(SoundManager.instance.jump);
        }

        animator.SetFloat("MovX", Mathf.Abs(horizontal));
        animator.SetBool("IsGrounded", GroundCollider.isGrounded);

        Flip();

    }
    private void Flip()
    {
        if (horizontal < 0)
        {
            renderer.flipX = true;
        }
        else if (horizontal > 0)
        {
            renderer.flipX = false;
        }
    }


    // Corre junto con las fisicas: encierra a Nadir dentro del area permitida
    private void FixedUpdate()
    {
        // Mathf.Clamp recorta el valor: si X o Y se pasan de los limites, devuelve el limite
        Vector3 limitado = new Vector3(Mathf.Clamp(transform.position.x, leftLimit, rightLimit), Mathf.Clamp(transform.position.y, bottomLimit, topLimit), transform.position.z);

        // Solo lo reubica si de verdad se salio. Si ya esta adentro no lo toca,
        // porque escribirle la posicion todos los frames le rompe la gravedad
        if (transform.position != limitado)
        {
            rb.transform.position = limitado;
        }
    }


    // Se ejecuta cuando Nadir Entra en un collider marcado como trigger
    void OnTriggerEnter2D(Collider2D other)
    {
        // Si cae a la zona de muerte, guarda en que nivel estaba y va al Game Over
        if (other.gameObject.tag == "Muerte")
        {
            GameOverController.lastLevel = SceneManager.GetActiveScene().name;
            SceneManager.LoadScene("GameOver");
        }
    }
}
