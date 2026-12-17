using System.IO;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;
    public Camera PlayerCamera;
    public Transform Camera;
    public float speed = 12f;
    private float gravity = -9.81f * 2;
    public float jumpHeight = 3f;

    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    Vector3 velocity;
    private Vector3 lastPosition = new Vector3(0f, 0f, 0f);
    bool isGrounded;
    bool isMoving;

    void Movement()
    {
        // Ground check
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        
        // resseting velocity
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // getting inputs
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // creating inputs
        Vector3 move = Camera.transform.right * x + Camera.transform.forward * z;

        // actually moving the player
        controller.Move(move * speed * Time.deltaTime);
    }
    void Update()
    {
        Movement();

        // Check if the Character can jump
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // falling down
        velocity.y += gravity * Time.deltaTime;

        // executing the jump
        controller.Move(velocity * Time.deltaTime);

        // for later
        //if (lastPosition != gameObject.transform.position && isGrounded == true)
        //{
        //    isMoving = true;
        //}
        //else
        //{
        //    isMoving = false;
        //}

        //lastPosition = gameObject.transform.position;
    }
}
