using System;
using NUnit.Framework;
using UnityEngine;

public class PlayerController : MonoBehaviour
{

    // Movement
    public float moveSpeed , jumpForce, radius; // Speed at which the player moves
    Rigidbody2D rb; // Reference to the Rigidbody2D component
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public bool isFacingRight , isJumping; // Flag to track the direction the player is facing

    // GroundChecker
    public Transform groundCheck; // Reference to the ground check transform
    public LayerMask groundLayer; // Layer mask to identify the ground layer

    // Animator Reference
    Animator anim; 
    string walk_Parameter = "walk";
    string idle_Parameter = "idle"; 
    string jump_Parameter = "jump";
    string land_Parameter = "land"; 
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>(); // Get the Rigidbody2D component attached to the player
        anim = GetComponent<Animator>(); // Get the Animator component attached to the player 
    }

    // Update is called once per frame
    void Update()
    {
         Jump(); // Call the Jump method to handle player jumping
    }

    void FixedUpdate()
    {
       
        Movement(); // Call the Movement method to handle player movement
    }

    void Movement()
    {
        float moveInput = Input.GetAxisRaw("Horizontal"); // Get horizontal input from the player
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y); // Set the player's velocity based on input and move speed

        if (moveInput != 0)
        {
            anim.SetTrigger(walk_Parameter);
        }else
        {
            anim.SetTrigger(idle_Parameter); 
        }

        if (moveInput > 0 && !isFacingRight ) // If moving right and not facing right
        {
            transform.eulerAngles  = Vector2.zero; // Flip the player's sprite to face right
            isFacingRight = true; // Update the facing direction flag
        }
        else if (moveInput < 0 && isFacingRight ) // If moving left and facing right
        {
            transform.eulerAngles = Vector2.up * 180; // Flip the player's sprite to face left
            isFacingRight = false; // Update the facing direction flag
        }
    
    }    void Jump()
    {
        if(Input.GetKeyDown(KeyCode.Space) && isGrounded()) // Check if the space key is pressed
        {
            rb.linearVelocity = Vector2.up * jumpForce; // Apply an upward force to the player's Rigidbody2D to make them jump
        }

        if (!isGrounded() && !isJumping)
        {
            anim.SetTrigger(jump_Parameter);
            isJumping = true; 
        }else if (isGrounded() && isJumping)
        {
            anim.SetTrigger(land_Parameter);
            isJumping = false; 
        }
    }

    bool isGrounded()
    {
        // Implement ground check logic here (e.g., using raycasting or collision detection)
        // Return true if the player is grounded, false otherwise
        return Physics2D.OverlapCircle(groundCheck.position, radius, groundLayer); // Placeholder implementation
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(groundCheck.position, radius); // Draw a wireframe sphere at the ground check position with the specified radius
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("HolyWater"))
        {
            GoalManager.singelton.CollectHolyWater();
            Destroy(collision.gameObject);
        }else if (collision.CompareTag("Goal"))
        {
            if (GoalManager.singelton.canEnter)
            {
                print("congratulations u win");
            }
        }
    }
}
