using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PickUp : MonoBehaviour
{
    private int score = 0;
    public TMPro.TextMeshProUGUI scoreText;
    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.gameObject.tag == "Crop" && collision.gameObject.activeSelf == true)
        {
            collision.gameObject.SetActive(false);
            score += 1;
            scoreText.text = "Score: " + score;
        }
    }
}
