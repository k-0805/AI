using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class TurnStartPanelController : MonoBehaviour
{
	[Header("UI References")]
	public CanvasGroup panelCanvasGroup;   // パネルのフェード用
	public TextMeshProUGUI turnText;       // 「○ターン目」表示
	public float autoHideTime = 2.0f;      // 自動で消えるまでの時間
	public float fadeDuration = 0.5f;      // フェード時間

	public CompanySelectionView selectionView;

	private bool isShowing = false;

	void Start()
	{
		// 最初は非表示
		panelCanvasGroup.alpha = 0f;
		panelCanvasGroup.blocksRaycasts = false;
	}

	/// <summary>
	/// ターン開始時に呼ばれる
	/// </summary>
	public void ShowTurn(int turnNumber)
	{
		gameObject.SetActive(true);

		// ★ 入力ロック
		selectionView.LockInteraction();

		turnText.text = $"{turnNumber}ターン目";

		StopAllCoroutines();
		StartCoroutine(ShowRoutine());
	}

	IEnumerator ShowRoutine()
	{
		isShowing = true;

		// フェード中はクリック無効
		panelCanvasGroup.blocksRaycasts = false;

		// フェードイン
		yield return Fade(0f, 1f);

		// フェード完了後にクリック有効化
		panelCanvasGroup.blocksRaycasts = true;

		float timer = 0f;
		while (timer < autoHideTime && isShowing)
		{
			timer += Time.deltaTime;
			yield return null;
		}

		// フェードアウト
		yield return Fade(1f, 0f);

		panelCanvasGroup.blocksRaycasts = false;
		isShowing = false;

		selectionView.UnlockInteraction();
		gameObject.SetActive(false);
	}

	/// <summary>
	/// クリックで閉じる
	/// </summary>
	public void OnClickPanel()
	{
		AudioManager.Instance.PlaySE(AudioManager.Instance.clickSe);
		if (!isShowing) return;

		isShowing = false; // ShowRoutine の待機を解除
	}

	IEnumerator Fade(float from, float to)
	{
		float t = 0f;
		while (t < fadeDuration)
		{
			t += Time.deltaTime;
			panelCanvasGroup.alpha = Mathf.Lerp(from, to, t / fadeDuration);
			yield return null;
		}
		panelCanvasGroup.alpha = to;
	}
}
