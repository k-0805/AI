using UnityEngine;

public class ScoreManager : MonoBehaviour
{
	public static ScoreManager Instance;

	public int[] turnProfits = new int[5];
	public int totalScore = 0;

	void Awake()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(gameObject);
			return;
		}

		Instance = this;
		DontDestroyOnLoad(gameObject);
	}

	public void AddScore(int amount, int turnIndex)
	{
		turnProfits[turnIndex] = amount;
		totalScore += amount;
	}

	public void ResetScore()
	{
		totalScore = 0;
		for (int i = 0; i < turnProfits.Length; i++)
			turnProfits[i] = 0;
	}
}
