using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public GameObject StartMenu;
    // Plays the game when pressed need I say more?
    public void PlayButton()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene("Level");
    }
}
