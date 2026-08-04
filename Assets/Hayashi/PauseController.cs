using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseController : MonoBehaviour
{
    [SerializeField] GameObject inGamePanel;
    [SerializeField] GameObject pausePanel;

    void Start()
    {
        ResetPauseState();
    }

    public void ResetPauseState()
    {
        Time.timeScale = 1f;
        inGamePanel.SetActive(true);
        pausePanel.SetActive(false);
    }

    public void Pause()
    {
        Time.timeScale = 0f;
        inGamePanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        inGamePanel.SetActive(true);
        pausePanel.SetActive(false);
    }

    /*public void RetryGame()
    {
        FadeController.Instance.FadeOut(() =>
        {
            SceneManager.LoadScene("Main");
            FadeController.Instance.FadeIn();
        });
    }

    public void ToTitle()
    {
        FadeController.Instance.FadeOut(() =>
        {
            SceneManager.LoadScene("Title");
            FadeController.Instance.FadeIn();
        });
    }*/
}
