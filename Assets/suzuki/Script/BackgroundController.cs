using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class BackgroundController : MonoBehaviour
{
	[Header("昼 → 夕方に切り替える画像（Image）")]
	public Image backgroundDay;
	public Image backgroundEvening;

	public Image deskDay;
	public Image deskEvening;

	[Header("フェード時間")]
	public float fadeDuration = 1.5f;

	void Start()
	{
		// 夕方画像は透明にしておく（アクティブのまま）
		SetAlpha(backgroundEvening, 0f);
		SetAlpha(deskEvening, 0f);

		// 昼画像は完全に表示
		SetAlpha(backgroundDay, 1f);
		SetAlpha(deskDay, 1f);
	}

	void SetAlpha(Image img, float alpha)
	{
		var c = img.color;
		c.a = alpha;
		img.color = c;
	}

	public void FadeToEvening()
	{
		StartCoroutine(FadeRoutine());
	}

	IEnumerator FadeRoutine()
	{
		float time = 0f;

		while (time < fadeDuration)
		{
			time += Time.deltaTime;
			float t = time / fadeDuration;

			// 昼 → 夕方へクロスフェード
			SetAlpha(backgroundEvening, t);
			SetAlpha(deskEvening, t);

			yield return null;
		}

		// 完全に夕方へ
		SetAlpha(backgroundEvening, 1f);
		SetAlpha(deskEvening, 1f);
	}
}
