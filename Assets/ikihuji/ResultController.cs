using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultController : MonoBehaviour
{
   public void TitleScene()
   {
      AudioManager.Instance.PlaySE(AudioManager.Instance.clickSe);
      FadeController.Instance.FadeOut(() =>
      {
       SceneManager.LoadScene("Hashimoto");
       FadeController.Instance.FadeIn();
      });
   }

   public void RetryScene()
   {
      AudioManager.Instance.PlaySE(AudioManager.Instance.clickSe);
      FadeController.Instance.FadeOut(() =>
      {
       SceneManager.LoadScene("Main");
       FadeController.Instance.FadeIn();
      });
   }
}
