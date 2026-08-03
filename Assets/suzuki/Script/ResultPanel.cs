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
			// 結果パネルが閉じている時は無視
			if (!gameObject.activeSelf)
				return;

			if (step == 0)
			{
				// ★ 前の文を消して利益だけ表示する
				resultText.text = $"利益は {currentData.actualProfit} 円でした！";
				step = 1;
			}
			else if (step == 1)
			{
				// ★ 終了して次のターンへ
				gameObject.SetActive(false);
				selectionView.OnResultClosed();
				step = 2;
			}
		});
	}
}
