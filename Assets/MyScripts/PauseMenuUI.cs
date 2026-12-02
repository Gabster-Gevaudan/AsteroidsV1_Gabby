using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuUI : MonoBehaviour
{
    public GameObject PausePanel;
    private MoveShip ship;

    private void Start()
    {
        ship = FindFirstObjectByType<MoveShip>();
        PausePanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Reveal();
            Debug.Log("Pause");
        }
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
    }

    public void ClickMainMenu()
    {
        SceneManager.LoadScene("TitleScreen");
    }
}
