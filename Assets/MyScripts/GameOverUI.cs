using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    public TMP_Text ScoreTextBox, HiScoreTextBox;
    public GameObject ScorePanel, Celebrate;
    private ShipMover ship;

    private void Start()
    {
        ship = FindFirstObjectByType<ShipMover>();
        gameObject.SetActive (false);
    }

    public void Show(bool celebrateHiScore)
    {
        ScoreTextBox.text = ship._score.ToString();
        HiScoreTextBox.text = ship.GetHighScore().ToString();

        ScorePanel.SetActive (true);
        Celebrate.SetActive(celebrateHiScore);
    }

    public void Reveal()
    {
        ScorePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ClickPlayAgain()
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
