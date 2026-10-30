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

    // Poder del doble salto: se activa al tomar la Monster.
    // Es static para que se mantenga al cambiar de escena
    public static bool hasDoubleJump = false;

    // Si todavia le queda el segundo salto en el aire
    private bool canDoubleJump;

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

        // Al empezar un nivel Nadir pierde el poder, salvo en el del jefe:
        if (SceneManager.GetActiveScene().name != "EnfrentamientoJefe")
        {
            hasDoubleJump = false;
        }
    }


    // Lee el teclado en cada frame: mueve a Nadir en X y lo hace saltar si esta en el suelo.
    void Update()
    {
        // -1 si vas a la izquierda, 1 a la derecha, 0 si no tocas nada
        horizontal = Input.GetAxis("Horizontal");

        // Lo desplaza en X. deltaTime hace que la velocidad no dependa de los FPS
        rb.transform.Translate(new Vector2(horizontal, 0) * Time.deltaTime * speed);

                // Cada vez que toca el suelo recupera el segundo salto
        if (GroundCollider.isGrounded == true)
        {
            canDoubleJump = true;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Salto normal: desde el suelo
            if (GroundCollider.isGrounded == true)
            {
                rb.AddForce(new Vector2(0, JumpForce), ForceMode2D.Impulse);
                SoundManager.instance.PlaySFX(SoundManager.instance.jump);
            }
            // Segundo salto: en el aire, solo si tiene el poder y no lo uso
            else if (hasDoubleJump == true && canDoubleJump == true)
            {
                // Frena la caida antes de empujar, asi el segundo salto rinde igual que el primero
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
                rb.AddForce(new Vector2(0, JumpForce), ForceMode2D.Impulse);
                SoundManager.instance.PlaySFX(SoundManager.instance.jump);
                canDoubleJump = false;
            }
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
