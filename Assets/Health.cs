using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.Processors;

public class PlayerHealth : MonoBehaviour
{
    Animator animator;
    Rigidbody2D rb;
    [SerializeField]
    private HealthCounter healthCounter;
    bool dead = false;
    public float damage = 1f;
    public float health = 3f;
    public float timeOfDeath = 0;
    public float timeSinceDeath = 0.1f;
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

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (gameObject.tag == "bullet")
        {
            animator.SetTrigger("isHit");
            Damaged(health);
        }
    }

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
