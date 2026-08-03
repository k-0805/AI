using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
	public int totalScore = 0;
	public TMP_Text scoreText;

	// スコア加算
	public void AddScore(int amount)
	{
		totalScore += amount;
		UpdateScoreText();
	}

	// UI更新
	public void UpdateScoreText()
	{
		if (scoreText != null)
			scoreText.text = $"スコア: {totalScore}";
	}
}
