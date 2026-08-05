using UnityEngine;

public class GameInitializer : MonoBehaviour
{
	public TurnManager turnManager;
	public TurnStartPanelController turnPanel;

	void Start()
	{
		// ★ ターンが変わったらパネルを表示するように登録
		turnManager.OnTurnChanged += turnPanel.ShowTurn;

		// ★ ゲーム開始時に1ターン目を通知
		turnManager.StartGame();
	}
}
