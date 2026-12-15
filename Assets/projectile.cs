using System.Threading;
using UnityEngine;

public class projectile : MonoBehaviour
{
    public float speed = 1f;
    // This is the range of the bullet before being destroyed
    public float range = 5f;
    private float timeSpawned = 0f;
    public string tagTarget = "Bullet";
    public float damage = 1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Basically destroys the bullet after the set time which is the range
    void Update()
    {
        transform.position += speed * transform.right * Time.deltaTime;

        timeSpawned += Time.deltaTime;

        if (timeSpawned > range)
        {
            Destroy(gameObject);
        }

        
    }

    // Deals damage to the player also worth noting it can only hit the player
    private void OnTriggerEnter2D(Collider2D collider)
    {
        string tag = collider.gameObject.tag;

        if (tag == "Player")
        {
            PlayerHealth playerHealth = collider.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.Damaged(damage);
            }
            Destroy(gameObject);
        }

    }
}
