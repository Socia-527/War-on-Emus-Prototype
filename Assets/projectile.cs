using System.Threading;
using UnityEngine;

public class projectile : MonoBehaviour
{
    public float speed = 1f;
    public float range = 5f;
    private float timeSpawned = 0f;
    public string tagTarget = "Bullet";
    public float damage = 1f; // Add this field to define the damage value

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += speed * transform.right * Time.deltaTime;

        timeSpawned += Time.deltaTime;

        if (timeSpawned > range)
        {
            Destroy(gameObject);
        }

        
    }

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
