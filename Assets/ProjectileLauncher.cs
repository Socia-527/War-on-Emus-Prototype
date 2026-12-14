using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileLauncher : MonoBehaviour
{
    public GameObject projectile;
    public Transform spawnLocation;
    public SearchArea searchArea;
    public float spawnTime = 0.25f;
    private float timeSpawned = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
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
