using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Processors;
using TMPro;

public class PlayerController : MonoBehaviour
{
    // How fast the player moves
    public float moveSpeed = 1f;
    // Distance between the player and the object orobstacle that is considered a collision
    public float collisionOffset = 0.05f;
    // Score starts at 0 
    private int score = 0;
    // Total crops the player has managed to collect
    private int collectedCrops = 0;
    // Refers the crop game objects
    private GameObject[] crops;
    // UI text to show the score
    public TMPro.TextMeshProUGUI scoreText;
    // Helps determine if the player is running into a obstacle or really what is a obstacle (rocks and border)
    public ContactFilter2D movementFilter;

    Vector2 movementInput;
    Rigidbody2D rb;
    SpriteRenderer spriteRenderer;
    Animator animator;
    List<RaycastHit2D> castCollisions = new List<RaycastHit2D>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        // Searches for all the crops on the scene via their tag
        crops = GameObject.FindGameObjectsWithTag("Crop");
    }
    // Note: Fixed update is better for physics likee movement 
    private void FixedUpdate()
    {
        // This pretty much just checks if there is a collision while the player moves around and changes the animation
        if (movementInput != Vector2.zero)
        {
            int count = rb.Cast(
                movementInput,
                movementFilter,
                castCollisions,
                moveSpeed * Time.fixedDeltaTime + collisionOffset);

            if (count == 0)
            {
                rb.MovePosition(rb.position + movementInput * moveSpeed * Time.fixedDeltaTime);
            }

            animator.SetBool("isRunning", true);
        }
        else {
            animator.SetBool("isRunning", false);
        }

        // Flip sprite when moving in other direction
        if (movementInput.x > 0)
        {
            spriteRenderer.flipX = true;
        } else if (movementInput.x < 0)
        {
            spriteRenderer.flipX = false;
        }
    }
    // This allows the palyer to move when input is given via either WASD or touchscreen
    void OnMove(InputValue movementValue)
    {
        movementInput = movementValue.Get<Vector2>();
    }
    // This detects when the player collects a crop by running into it and then adjusts the score
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Crop" && collision.gameObject.activeSelf == true)
        {
            collision.gameObject.SetActive(false);
            score += 1;
            collectedCrops += 1;
            scoreText.text = "Score: " + score;

            if (collectedCrops >= crops.Length)
            {
                ResetCrops();
            }
        }
        
    }
    // Once all of the crops are collected this resets them at the same position its just a process or activating and deactivating
    private void ResetCrops()
    {
        foreach (GameObject crop in crops)
        {
            crop.SetActive(true);
        }

        collectedCrops = 0;
    }
}