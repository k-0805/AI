using UnityEngine;

public class TurnManager : MonoBehaviour
{
	public int currentTurn = 1;
	public int maxTurn = 3;

	public System.Action<int> OnTurnChanged;
	public System.Action OnGameFinished;
	public BackgroundController backgroundController;

	public void StartGame()
	{
		currentTurn = 1;
		OnTurnChanged?.Invoke(currentTurn);
		ScoreManager.Instance.ResetScore();
		AudioManager.Instance.PlayBGM(AudioManager.Instance.mainBgm, 0.4f);
	}

	public void NextTurn()
	{
		currentTurn++;

		if (currentTurn > maxTurn)
		{
			OnGameFinished?.Invoke();
			return;
		}

		// ★ 3ターン目になったら夕方へクロスフェード
		if (currentTurn == 3)
		{
			backgroundController.FadeToEvening();
		}

		OnTurnChanged?.Invoke(currentTurn);
	}
}
