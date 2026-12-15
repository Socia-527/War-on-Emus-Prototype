using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SearchArea : MonoBehaviour
{
    // Stores all the colliders in the area
    public List<Collider2D> detectedObjects = new List<Collider2D>();
    public Collider2D col;
    // The player tag should make it so only the player can be detected/targeted
    public string tagTarget = "Player";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        col.GetComponent<Collider2D>();
    }
    // This is what finds the player based off of the tag
    void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.tag == tagTarget)
        {
            detectedObjects.Add(collider);
        }
    }
    // If the player is out of sight this removes them from the detected list so they are not targeted
    void OnTriggerExit2D(Collider2D collider)
    {
        if (collider.gameObject.tag == tagTarget)
        {
            detectedObjects.Remove(collider);
        }
    }
}
