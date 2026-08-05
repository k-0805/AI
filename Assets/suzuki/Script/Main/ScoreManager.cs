using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
	public static ScoreManager Instance { get; private set; }

	public int totalScore = 0;
	public int[] turnProfits = new int[3];

	public TMP_Text scoreText;

	void Awake()
	{
		// ★ シングルトン化（新形式）
		if (Instance != null && Instance != this)
		{
			Destroy(gameObject);
			return;
		}

		Instance = this;

		// ★ シーン間で保持
		DontDestroyOnLoad(gameObject);
	}

	public void AddScore(int amount, int turnIndex)
	{
		totalScore += amount;
		turnProfits[turnIndex] = amount;

		UpdateScoreText();
	}

	public void UpdateScoreText()
	{
		if (scoreText != null)
			scoreText.text = $"スコア: {totalScore}";
		{
			string formatted = NumberFormatter.FormatJapaneseNumber(totalScore);
			scoreText.text = $"スコア:{formatted}";
		}
	}

	// ★ 最終リザルト後にリセットしたい場合
	public void ResetScore()
	{
		totalScore = 0;
		for (int i = 0; i < turnProfits.Length; i++)
			turnProfits[i] = 0;
	}
}