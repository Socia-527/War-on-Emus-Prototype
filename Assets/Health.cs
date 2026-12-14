using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.Processors;

public class PlayerHealth : MonoBehaviour
{
    Animator animator;
    Rigidbody2D rb;
    
    bool dead = false;
    public float damage = 1f;
    public float invincibility = 0.5f;
    private float invincibleTimeElapsed = 0f;
    public bool Invincible;
    public void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        animator.SetBool("dead", false);
        Invincible = false;
    }

    public float Health
    {
        set
        {
            health = value;
            if(health <= 0)
            {
                animator.SetBool("dead", true);
                if (Time.fixedDeltaTime <= 5)
                {
                    
                }
            }
        }
        get
        {
            return health;
        }
    }

    public float health = 3;

    public void Damaged(float damage)
    {
        if (!Invincible && health > 0)
        {
            health -= damage;
            animator.SetTrigger("isHit");
            Invincible = true;
        } else if (!Invincible && health <= 0)
        {
            animator.SetBool("dead", true);
            rb.linearVelocity = Vector2.zero;
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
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
