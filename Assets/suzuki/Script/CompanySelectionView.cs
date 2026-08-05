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
	public GameObject MainUi;

	public SecretaryController secretaryController;
	public TurnManager turnManager;

	public TMP_Text turnText;

	public bool isInteractionLocked = false;

	void Start()
	{
		scoreManager = ScoreManager.Instance;  // ★ 必須

		confirmationWindow.Initialize(this);
		resultPanel.Initialize(this);

		turnManager.OnTurnChanged += HandleTurnChanged;
		turnManager.OnGameFinished += HandleGameFinished;

		turnManager.StartGame();
	}

	public void OnCardHover(CompanyCard card)
	{
		if (isInteractionLocked) return; // ★追加

		if (card != null)
		{
			secretaryController.SetMood(card.data.secretaryMood);
			messageWindow.ShowMessage(card.data.secretaryComment);
		}
		else
		{
			secretaryController.ResetToDefault();
		}
	}

	void SetCardsForTurn()
	{
		var selected = randomizer.GetNextSelection();

		for (int i = 0; i < cards.Length; i++)
		{
			cards[i].Initialize(messageWindow, confirmationWindow, resultPanel, this);
			cards[i].SetData(selected[i]);
		}
	}

	void HandleTurnChanged(int turn)
	{
		turnText.text = $"ターン: {turn}";
		SetCardsForTurn();   // ← これが正しい
	}

	// ★企業を選んだ時
	public void OnCompanyConfirmed(CompanyData data)
	{
		// 選んだ企業を記録
		randomizer.MarkAsUsed(data);

		// ★実利益をスコアに加算
		scoreManager.AddScore(data.actualProfit, turnManager.currentTurn - 1);

		// 結果パネル表示
		resultPanel.ShowResult(data);
	}

	// ★結果パネルを閉じた時
	void HandleGameFinished()
	{
		Debug.Log("ゲーム終了！");
		messageWindow.HideMessage();
		MainUi.SetActive(false);

		foreach (var card in cards)
		{
			card.gameObject.SetActive(false);
		}

		FadeController.Instance.FadeOut(() =>
		{
			SceneManager.LoadScene("ikihuji");
			FadeController.Instance.FadeIn();
		});
	}
	public void OnResultClosed()
	{
		turnManager.NextTurn();
	}
	public void LockInteraction()
	{
		isInteractionLocked = true;
	}

	public void UnlockInteraction()
	{
		isInteractionLocked = false;
	}

}
