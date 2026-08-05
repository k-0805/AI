using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EndingManager : MonoBehaviour
{
	public GameObject goodEndingImage;
	public GameObject normalEndingImage;
	public GameObject badEndingImage;

	public GameObject goodEndhisyo;
	public GameObject normalEndhisyo;
	public GameObject badEndhisyo;

	public TMP_Text messageText;
	public TMP_Text resultText;

	public Button retryButton;
	public Button titleButton;
	public Button messageClickButton;

	private ScoreManager scoreManager;

	private int step = 0;

	// ★ エンディングごとの専用メッセージ
	[TextArea(2, 4)]
	public string goodEndingMessage;
	[TextArea(2, 4)]
	public string normalEndingMessage;
	[TextArea(2, 4)]
	public string badEndingMessage;

	void Start()
	{
		scoreManager = ScoreManager.Instance;

		step = 0;

		// 最初の共通メッセージ
		messageText.text = "今回の取引の結果は…";

		// 最初は非表示
		resultText.gameObject.SetActive(false);

		retryButton.gameObject.SetActive(false);
		titleButton.gameObject.SetActive(false);

		goodEndingImage.SetActive(false);
		normalEndingImage.SetActive(false);
		badEndingImage.SetActive(false);

		messageClickButton.onClick.AddListener(OnClickProgress);
	}

	void OnClickProgress()
	{
		if (step == 0)
		{
			int score = scoreManager.totalScore;

			// ★ スコアに応じて画像とメッセージを切り替える
			if (score >= 200)
			{
				goodEndingImage.SetActive(true);
				goodEndhisyo.SetActive(true);
				messageText.text = goodEndingMessage;
			}
			else if (score >= 100)
			{
				normalEndingImage.SetActive(true);
				normalEndhisyo.SetActive(true);
				messageText.text = normalEndingMessage;
			}
			else
			{
				badEndingImage.SetActive(true);
				badEndhisyo.SetActive(true);
				messageText.text = badEndingMessage;
			}

			step = 1;
		}
		else if (step == 1)
		{
			// ★ このタイミングで初めて結果を表示
			resultText.gameObject.SetActive(true);

			string turn1 = NumberFormatter.FormatJapaneseNumber(scoreManager.turnProfits[0]);
			string turn2 = NumberFormatter.FormatJapaneseNumber(scoreManager.turnProfits[1]);
			string turn3 = NumberFormatter.FormatJapaneseNumber(scoreManager.turnProfits[2]);
			string total = NumberFormatter.FormatJapaneseNumber(scoreManager.totalScore);

			resultText.text =
				$"1ターン目利益：{turn1}円\n" +
				$"2ターン目利益：{turn2}円\n" +
				$"3ターン目利益：{turn3}円\n\n" +
				$"総利益：{total} 円";

			retryButton.gameObject.SetActive(true);
			titleButton.gameObject.SetActive(true);
			messageClickButton.gameObject.SetActive(false);

			step = 2;
		}
	}
}
