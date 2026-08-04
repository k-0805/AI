using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

public class TurnStartPanelController : MonoBehaviour
{
	[Header("UI")]
	public GameObject panel;
	public TMP_Text turnText;
	public Button closeButton;

	[Header("Other")]
	public CompanySelectionView selectionView;

	private Action onFinished;

	public void ShowTurnStart(int turnNumber, Action finishedCallback)
	{
		Debug.Log("ShowTurnStart 呼ばれた");

		selectionView.isInteractionLocked = true;
		onFinished = finishedCallback;

		// パネルを最前面へ
		panel.transform.SetAsLastSibling();

		panel.SetActive(true);
		turnText.text = $"{turnNumber}ターン目";

		// ボタンイベントを安全に登録
		closeButton.onClick.RemoveAllListeners();
		closeButton.onClick.AddListener(() => OnCloseButtonPressed());
	}

	private void OnCloseButtonPressed()
	{
		Debug.Log("ボタン押した");

		panel.SetActive(false);
		selectionView.isInteractionLocked = false;

		onFinished?.Invoke();
	}
}
