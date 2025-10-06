using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThirdPersonMovement : MonoBehaviour
{
    public CharacterController controller;
    public Transform camera;
    public GameObject GroundCheck;

    public Animator anim;
    bool input = false;

   

  

    //fixing implementation
    public float speed = 12f;
    Vector3 velocity;
    public float gravity = -9.81f;

    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;
    bool isGrounded;

    //fixed section end

    public float MovementSpeed = 6f;

    // Update is called once per frame
    void Update()
    {

        //fixing implementation
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask); //uses the position of the 'groundcheck's
                                                                                            //position againt the ground distance which is
                                                                                            //calculated through the ground masks listed
                                                                                            //in the Unity inspector and creates a boolean

        if (isGrounded && velocity.y < 0) // if it is on the ground and the velocity on the up axsis (y) is smaller than 0 (not moving)
        {
            velocity.y = -60f;
        }

        velocity.y += gravity * Time.deltaTime; //delta.time = time in game 
        controller.Move(velocity * Time.deltaTime);

        //new implemented section end
        float horizontal = Input.GetAxisRaw("Horizontal");
        anim.SetFloat("horizontal", Input.GetAxisRaw("Horizontal"));
        anim.SetBool("input", input );
        float vertical = Input.GetAxisRaw("Vertical");
        anim.SetFloat("vertical", Input.GetAxisRaw("Vertical"));
        Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;
        //new section for animation
        if (horizontal >= 0.01 || vertical >= 0.01 || horizontal <= -0.01 ||  vertical <= -0.01)
        { // if the float value of the y or x axis is bigger than 0.01 (moving in the positive axis) or less than -0.01 (moving in the negative axis) input is occuring
            input = true;
        }
        else
        {
            input = false;
        }
        //section end
            if (direction.magnitude >= 0.1f)
        {
            float Angle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + camera.eulerAngles.y;
            // atan2 is a mathematical function that returns the angle between the x-axis and the vector starting at zero, and terminating at x, y

            transform.rotation = Quaternion.Euler(0f, Angle, 0f);

            Vector3 MovementDirection = Quaternion.Euler(0f, Angle, 0f) * Vector3.forward;
            controller.Move(MovementDirection.normalized * MovementSpeed * Time.deltaTime);
        }

    }
}
