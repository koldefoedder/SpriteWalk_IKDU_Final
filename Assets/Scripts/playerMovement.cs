using UnityEngine;
using UnityEngine.InputSystem; 
public class playerMovement : MonoBehaviour // Script der styrer spillerens bevægelse
{
    private Vector2 movement; // Her gemmer jeg inputtet til bevægelse
    private Rigidbody2D myBody; // Bruger denne til at styre fysikken på spilleren
    private Animator myAnimator; // Til animationer på spilleren

    [SerializeField] private int speed = 5; // Hvor hurtigt spilleren bevæger sig

    private void Awake() // Kører en gang når objektet loader
    {
        myBody = GetComponent<Rigidbody2D>(); // Finder Rigidbody2D på spilleren
        myAnimator = GetComponent<Animator>(); // Finder Animator på spilleren
    } 

    private void OnMovement(InputValue value) // Bliver kaldt når jeg clicker på WASD
    {
        movement = value.Get<Vector2>(); // Gemmer inputtet som en Vector2

        if (movement.x != 0 || movement.y != 0) // Hvis jeg bevæger mig
        {
            myAnimator.SetFloat("x", movement.x); // Sætter x-værdien til animationen
            myAnimator.SetFloat("y", movement.y); // Sætter y-værdien til animationen
            myAnimator.SetBool("IsWalking", true); // Siger til animator at jeg går
        }
        else
        {
            myAnimator.SetBool("IsWalking", false); // Siger til animator at jeg står stille
        }
    }

    private void FixedUpdate() // Kører hver frame
    {
        myBody.linearVelocity = movement * speed; // Sætter spillerens hastighed 
    }
}

