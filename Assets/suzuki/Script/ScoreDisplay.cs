using UnityEngine;
using TMPro;

public class ScoreDisplay : MonoBehaviour
{
	public TMP_Text scoreText;

	void Start()
	{
		UpdateUI();
	}

	public void UpdateUI()
	{
		if (scoreText == null) return;

		int total = ScoreManager.Instance.totalScore;
		scoreText.text = $"スコア: {total}";
	}
}
