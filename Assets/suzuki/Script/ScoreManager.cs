using UnityEngine;

public class ScoreManager : MonoBehaviour
{
	public static ScoreManager Instance;

	// 各ターンの実利益
	public int[] turnProfits = new int[3];

	// 合計スコア
	public int totalScore => turnProfits[0] + turnProfits[1] + turnProfits[2];

	void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
			DontDestroyOnLoad(gameObject);
		}
		else
		{
			Destroy(gameObject);
		}
	}

	// CompanySelectionView から呼ばれる
	public void AddScore(int profit, int turnIndex)
	{
		turnProfits[turnIndex] += profit;
	}
}
