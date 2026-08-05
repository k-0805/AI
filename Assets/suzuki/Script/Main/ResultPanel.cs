using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ResultPanel : MonoBehaviour
{
	public TMP_Text resultText;

	// メッセージウィンドウのボタン
	public Button messageWindowButton;

	private CompanySelectionView selectionView;
	private CompanyData currentData;

	private int step = 0; // 0 = 最初の文章, 1 = 利益表示, 2 = 終了

	public void Initialize(CompanySelectionView view)
	{
		selectionView = view;
	}

	public void ShowResult(CompanyData data)
	{
		currentData = data;
		step = 0;

		// ★ 次のターンのために色を白にリセット
		resultText.color = Color.white;

		// 最初の文章だけ表示
		resultText.text = "今回の取引の結果は…";

		gameObject.SetActive(true);
	}

	void Start()
	{
		messageWindowButton.onClick.AddListener(() =>
		{
			if (!gameObject.activeSelf)
				return;

			else if (step == 0)
			{
				// ★ tradeDescription を表示するタイミングで演出を入れる
				int diff = currentData.actualProfit - currentData.expectedProfit;

				// まず文章を表示
				resultText.text = currentData.tradeDescription;

				// 色とSEを利益に応じて変更
				if (diff > 0)
				{
					// 上回った（青）
					resultText.color = new Color(0.2f, 0.5f, 1f);
					AudioManager.Instance.PlaySE(AudioManager.Instance.happySe);
				}
				else if (diff == 0)
				{
					// 同額（白）
					resultText.color = Color.white;
					AudioManager.Instance.PlaySE(AudioManager.Instance.neutralSe);
				}
				else
				{
					// 下回った（赤）
					resultText.color = new Color(1f, 0.3f, 0.3f);
					AudioManager.Instance.PlaySE(AudioManager.Instance.sadSe);
				}

				step = 1;
			}

			else if (step == 1)
			{
				AudioManager.Instance.PlaySE(AudioManager.Instance.textSe);
				// ★ 取引の様子 → 利益表示へ
				string formattedProfit = NumberFormatter.FormatJapaneseNumber(currentData.actualProfit);
				resultText.text = $"利益は{formattedProfit}円でした！";
				step = 2;
			}
			else if (step == 2)
			{
			    AudioManager.Instance.PlaySE(AudioManager.Instance.textSe);
				// ★ 終了して次のターンへ
				gameObject.SetActive(false);
				selectionView.OnResultClosed();
				step = 3;
			}
		});
	}
}
