using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FadeController : MonoBehaviour
{
	public static FadeController Instance;

	public Image fadeImage;
	public float fadeDuration = 1.0f;

	void Awake()
	{
		// ★ シングルトン化
		if (Instance != null && Instance != this)
		{
			Destroy(gameObject);
			return;
		}

		Instance = this;

	}

	public void FadeIn(System.Action onComplete = null)
    {
        // ★ フェード開始時に必ず表示状態にする
        fadeImage.gameObject.SetActive(true);

        StartCoroutine(Fade(1, 0, () =>
        {
            // ★ 完全に透明になったら非表示にする
            fadeImage.gameObject.SetActive(false);
            onComplete?.Invoke();
        }));
    }

    public void FadeOut(System.Action onComplete = null)
    {
        // ★ フェード開始時に必ず表示状態にする
        fadeImage.gameObject.SetActive(true);

        StartCoroutine(Fade(0, 1, onComplete));
    }

	private IEnumerator Fade(float start, float end, System.Action onComplete)
	{
		float t = 0;
		Color c = fadeImage.color;

		while (t < fadeDuration)
		{
			t += Time.deltaTime;
			float a = Mathf.Lerp(start, end, t / fadeDuration);
			c.a = a;
			fadeImage.color = c;
			yield return null;
		}

		c.a = end;
		fadeImage.color = c;

		onComplete?.Invoke();
	}
}
