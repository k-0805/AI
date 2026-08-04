using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EndingManager : MonoBehaviour
{
	public Image endingImage;
	public Sprite goodEndingSprite;
	public Sprite normalEndingSprite;
	public Sprite badEndingSprite;

	public TMP_Text messageText;
	public TMP_Text resultText;

	public Button retryButton;
	public Button titleButton;

	private ScoreManager scoreManager;

	private int step = 0;

	void Start()
	{
		scoreManager = ScoreManager.Instance;

		step = 0;

		// ★ 最初の共通メッセージ
		messageText.text = "今回の取引の結果は…";

		// ボタンはまだ非表示
		retryButton.gameObject.SetActive(false);
		titleButton.gameObject.SetActive(false);

		// クリックで進行
		messageText.GetComponent<Button>().onClick.AddListener(OnClickProgress);
	}

	void OnClickProgress()
	{
		if (step == 0)
		{
			// ★ スコアに応じてエンディング画像を切り替え
			int score = scoreManager.totalScore;

			if (score >= 100)
				endingImage.sprite = normalEndingSprite;
			else
				endingImage.sprite = badEndingSprite;
			/*if (score >= 200)
				endingImage.sprite = goodEndingSprite;
			else if (score >= 100)
				endingImage.sprite = normalEndingSprite;
			else
				endingImage.sprite = badEndingSprite;*/

			messageText.text = "最終結果は…";
			step = 1;
		}
		else if (step == 1)
		{
			// ★ 最終結果を表示
			resultText.text =
				$"1ターン目利益：{scoreManager.turnProfits[0]} 円\n" +
				$"2ターン目利益：{scoreManager.turnProfits[1]} 円\n" +
				$"3ターン目利益：{scoreManager.turnProfits[2]} 円\n\n" +
				$"総利益：{scoreManager.totalScore} 円";

			retryButton.gameObject.SetActive(true);
			titleButton.gameObject.SetActive(true);

			step = 2;
		}
	}
}
