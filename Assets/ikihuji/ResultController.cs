using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultController : MonoBehaviour
{
   public void TitleScene()
   {
    SceneManager.LoadScene("Title");
   }

   public void RetryScene()
   {
    SceneManager.LoadScene("Main");
   }
}
