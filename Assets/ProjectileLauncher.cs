using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileLauncher : MonoBehaviour
{
    // Refers the projectile which is the bullet in this case
    public GameObject projectile;
    // Where the bullets shoot from
    public Transform spawnLocation;
    // This is basically what area the soldier can see the player 
    // Note I used a polygon collider just because that way the
    // player has areas to hide behind to act as "Cover" rather than a rectangle or circle with no blind spots
    public SearchArea searchArea;
    // These are used to tell when to shoot or the delay between shots
    // Could be modified to increase speed as time goes on but nahhhhh I think the speed and timing is good for now
    // A new type of enemy would be better
    public float spawnTime = 0.25f;
    private float timeSpawned = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Basically its search for objects(the player) rotating the gun (no animation) and spawns the bullet
        // this is the equivalent of grabbing and winding a wind up toy and putting it down in the direction you want it to go
        // the projectile script does the moving and damage and whatnot 
        if (searchArea.detectedObjects.Count > 0)
        {
            timeSpawned += Time.deltaTime;
            if (timeSpawned >= spawnTime)
            {
                Transform target = searchArea.detectedObjects[0].transform;

                Vector2 direction = target.position -spawnLocation.position;
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                
                Quaternion projectileRotation = Quaternion.Euler(0f, 0f, angle);

                Instantiate(projectile, spawnLocation.position, projectileRotation);
                timeSpawned = 0f;
            }
        }
        else
        {
            timeSpawned = 0f;
        }
    }
}
