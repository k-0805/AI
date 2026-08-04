using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleController : MonoBehaviour
{
    public void Buttonstart()
    {
        FadeController.Instance.FadeOut(() =>
{
    SceneManager.LoadScene("Main");
    FadeController.Instance.FadeIn();
});
        
    }

    public void gameend()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
           Application.Quit();
        #endif
    }
}