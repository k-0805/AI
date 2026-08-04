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

		// ★ 最初の文章だけ表示
		resultText.text = "今回の取引の結果は…";

		gameObject.SetActive(true);
	}

	void Start()
	{
		messageWindowButton.onClick.AddListener(() =>
		{
			if (!gameObject.activeSelf)
				return;

			if (step == 0)
			{
				// ★ 最初の文 → 取引の様子へ
				resultText.text = currentData.tradeDescription;
				step = 1;
			}
			else if (step == 1)
			{
				// ★ 取引の様子 → 利益表示へ
				string formattedProfit = NumberFormatter.FormatJapaneseNumber(currentData.actualProfit);
				resultText.text = $"利益は{formattedProfit}円でした！";
				step = 2;
			}
			else if (step == 2)
			{
				// ★ 終了して次のターンへ
				gameObject.SetActive(false);
				selectionView.OnResultClosed();
				step = 3;
			}
		});
	}
}
