using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [SerializeField] GameObject gameWindow;
    [SerializeField] GameObject mainMenuPanel;

    public void PlayGame()
    {
        mainMenuPanel.SetActive(false);
        Invoke(nameof(ActivateGameWindow), 0.5f);

    }

    private void ActivateGameWindow()
    {
        gameWindow.SetActive(true);
    }


}
