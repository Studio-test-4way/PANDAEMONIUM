
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject settingsPanel;

    public void playGame()
    {
        SceneManager.LoadSceneAsync(1);
    }

    public void openSettings()
    {
        settingsPanel.SetActive(true);
    }

    public void closeSettings()
    {
        settingsPanel.SetActive(false);
    }

    public void exitGame()
    {
        Application.Quit();
    }
}
