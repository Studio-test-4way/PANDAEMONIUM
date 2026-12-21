
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenu;
    public PlayerMovement playerMovement;
    public MeleeAttack meleeAttack;

    private bool isOpen = false;

    void Start()
    {
        pauseMenu.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePauseMenu();
        }
    }

    public void TogglePauseMenu()
    {
        isOpen = !isOpen;
        pauseMenu.SetActive(isOpen);

        playerMovement.SetCanMove(!isOpen);
        meleeAttack.canAttack = !isOpen;

        Cursor.lockState = isOpen ?
            CursorLockMode.None : CursorLockMode.Locked;

        Cursor.visible = isOpen;
    }

    public void ContinueGame()
    {
        isOpen = false;
        pauseMenu.SetActive(false);

        playerMovement.SetCanMove(true);
        meleeAttack.canAttack = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(0);
    }
}
