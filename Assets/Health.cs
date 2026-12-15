using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.Processors;

public class PlayerHealth : MonoBehaviour
{
    Animator animator;
    Rigidbody2D rb;
    // Corresponds damage to the visible health displyt
    [SerializeField]
    private HealthCounter healthCounter;
    // Is the player dead
    bool dead = false;
    public float damage = 1f;
    public float health = 3f;
    // Basically tracking the time after death
    public float timeOfDeath = 0;
    // This is like a delay yes yes I know the naming is terrible but I am not changing these back 
    // If it works leave it otherwise you will break it by fixing it
    public float timeSinceDeath = 0.1f;
    // Note: this invincibility stuff just does not work but Once again if the code works IT WORKS
    // I also don't think its all that important now because its only one level and it isn't getting
    // more difficult but in a real world situation this would be important
    public float invincibility = 0.5f;
    private float invincibleTimeElapsed = 0f;
    public bool Invincible;
    public void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        animator.SetBool("dead", false);
        Invincible = false;
        healthCounter.CurrentHealth = (int)health;
    }
    // So this thing basically takes the hit from the projectile and registers the damage
    // updates the health counter and yeah
    public void Damaged(float damage)
    {
        if (dead || Invincible)
        {
            return;
        }
        health -= damage;
        if (health <= 0f)
        {
            Death();
            return;
        }
        animator.SetTrigger("isHit");
        Invincible = true;
        healthCounter.CurrentHealth -= 1;
    }
    // Handles the player death Note: the whole death timing thing does not work
    // I had to go through unity and disable like looping on the animation itself
    // but it works now and I spent too much time on the death so it works and Im leaving it
    private void Death()
    {
        Invincible = true;
        animator.SetBool("dead", true);
        rb.linearVelocity = Vector2.zero;
        rb.constraints = RigidbodyConstraints2D.FreezeAll;
        timeOfDeath += Time.fixedDeltaTime;

        if (timeOfDeath >= timeSinceDeath)
        {
            animator.enabled = false;
        }
    }
    // Damages the player upon getting shot
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (gameObject.tag == "bullet")
        {
            animator.SetTrigger("isHit");
            Damaged(health);
        }
    }
    // This was the idea behind invincibility timing but its useless
    public void FixedUpdate()
    {
        if (Invincible == true)
        {
            invincibleTimeElapsed += Time.deltaTime;

            if (invincibleTimeElapsed > invincibility)
            {
                Invincible = false;
            }
        }
    }
}
