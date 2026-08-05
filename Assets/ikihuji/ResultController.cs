using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultController : MonoBehaviour
{
   public void TitleScene()
   {
      FadeController.Instance.FadeOut(() =>
      {
       SceneManager.LoadScene("Hashimoto");
       FadeController.Instance.FadeIn();
      });
   }

   public void RetryScene()
   {
      FadeController.Instance.FadeOut(() =>
      {
       SceneManager.LoadScene("Main");
       FadeController.Instance.FadeIn();
      });
   }
}
