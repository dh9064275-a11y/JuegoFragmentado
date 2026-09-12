using UnityEngine;


public class GroundCollider : MonoBehaviour
{
    public static bool isGrounded;


    void Start()
    {
        isGrounded = true;
    }


    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }


    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}
