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

		// ★ シーンを跨いでも消えない
		DontDestroyOnLoad(gameObject);
	}

	public void FadeIn(System.Action onComplete = null)
	{
		StartCoroutine(Fade(1, 0, onComplete));
	}

	public void FadeOut(System.Action onComplete = null)
	{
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
