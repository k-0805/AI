using TMPro;
using UnityEngine;

public class ScoreView : MonoBehaviour
{
	public TMP_Text scoreText;

	void Start()
	{
		if (scoreText == null)
			scoreText = GetComponent<TMP_Text>();

		UpdateView();
	}

	void OnEnable()
	{
		UpdateView();
	}

	public void UpdateView()
	{
		if (ScoreManager.Instance == null || scoreText == null) return;

		int total = ScoreManager.Instance.totalScore;
		scoreText.text = $"総利益:{NumberFormatter.FormatJapaneseNumber(total)}円";
	}
}
