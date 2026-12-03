using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuUI : MonoBehaviour
{
    public GameObject PausePanel;

    private void Start()
    {
        PausePanel.SetActive(false);
    }

    public void Hide()
    {
        PausePanel.SetActive(false);
    }

    public void Reveal()
    {
        PausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ClickUnpause()
    {
        Hide();
        Time.timeScale = 1f;
    }

    public void ClickRestart()
    {
        SceneManager.LoadScene("SpaceRace");
        Time.timeScale = 1f;
    }

    public void ClickMainMenu()
    {
        SceneManager.LoadScene("TitleScreen");
        Time.timeScale = 1f;
    }
}
