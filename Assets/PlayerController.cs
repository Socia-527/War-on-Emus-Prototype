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
    private int score = 0;
    private int collectedCrops = 0;

    private GameObject[] crops;
    public TMPro.TextMeshProUGUI scoreText;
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

        crops = GameObject.FindGameObjectsWithTag("Crop");
    }

    private void FixedUpdate()
    {
        // This pretty much just checks if there is a collision while the player moves around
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
    // This allows the palyer to move when input is given
    void OnMove(InputValue movementValue)
    {
        movementInput = movementValue.Get<Vector2>();
    }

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

    private void ResetCrops()
    {
        foreach (GameObject crop in crops)
        {
            crop.SetActive(true);
        }

        collectedCrops = 0;
    }
}