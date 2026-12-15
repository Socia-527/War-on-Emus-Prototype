using UnityEngine;

public class Pause : MonoBehaviour
{
    public GameObject PauseMenu;
    // Upon pressing the pause button the pause menu pops up
    public void PauseGame()
    {
        PauseMenu.SetActive(true);
        Time.timeScale = 0f;
    }
    // Resumes game
    public void ResumeButton()
    {
        PauseMenu.SetActive(false);
        Time.timeScale = 1f;
    }
    // Enter the main menu
    public void MainMenuButton()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
    // Should in theory quit the game
    public void QuitButton()
    {
        Application.Quit();

    }
}
