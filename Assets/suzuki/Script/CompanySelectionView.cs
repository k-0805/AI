using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CompanySelectionView : MonoBehaviour
{
	public CompanyCard[] cards;
	public SecretaryMessageWindow messageWindow;
	public ConfirmationWindow confirmationWindow;
	public ResultPanel resultPanel;
	public CompanyRandomizer randomizer;   // ★追加：抽選専用クラス
	public ScoreManager scoreManager;

	public int currentTurn = 1;
	public int maxTurn = 3;
	public TMP_Text turnText;
	private bool isHoveringCard = false;

	void Start()
	{
		confirmationWindow.Initialize(this);
		resultPanel.Initialize(this);

		UpdateTurnText();
		NextTurn();
	}
	public void OnCardHover(bool hover)
	{
		isHoveringCard = hover;

		if (!isHoveringCard)
		{
			// ★ カーソルがどのカードにも乗っていない時だけ案内メッセージを表示
			messageWindow.ShowMessage("取引相手を選んでください");
		}
	}

	// ★企業を選んだ時
	public void OnCompanyConfirmed(CompanyData data)
	{
		// 選んだ企業を記録
		randomizer.MarkAsUsed(data);

		// ★実利益をスコアに加算
		scoreManager.AddScore(data.actualProfit, currentTurn - 1);

		// 結果パネル表示
		resultPanel.ShowResult(data);
	}

	// ★結果パネルを閉じた時
	public void OnResultClosed()
	{
		currentTurn++;

		if (currentTurn > maxTurn)
		{
			Debug.Log("ゲーム終了！");
			FadeController.Instance.FadeOut(() =>
			{
				SceneManager.LoadScene("ikihuji");

				FadeController.Instance.FadeIn();
			});
			return;
		}

		UpdateTurnText();
		NextTurn();
	}

	// ★ターン数表示
	void UpdateTurnText()
	{
		turnText.text = $"ターン: {currentTurn}";
	}

	// ★抽選してカードにセット
	public void NextTurn()
	{
		var selected = randomizer.GetNextSelection();

		for (int i = 0; i < cards.Length; i++)
		{
			cards[i].Initialize(messageWindow, confirmationWindow, resultPanel, this);
			cards[i].SetData(selected[i]);
		}
	}
}
