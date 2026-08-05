using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleController : MonoBehaviour
{
    public void Buttonstart()
    {
        AudioManager.Instance.PlaySE(AudioManager.Instance.clickSe);
        FadeController.Instance.FadeOut(() =>
{
    SceneManager.LoadScene("Main");
    FadeController.Instance.FadeIn();
});
        
    }

    public void gameend()
    {
        AudioManager.Instance.PlaySE(AudioManager.Instance.clickSe);
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
           Application.Quit();
        #endif
    }
}