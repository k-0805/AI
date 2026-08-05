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

	public GameObject goodEndsyatyo;
	public GameObject normalEndsyatyo;
	public GameObject badEndsyatyo;

	public TMP_Text messageText;
	public TMP_Text resultText;
	public GameObject resultTextback;

	public Button retryButton;
	public Button titleButton;
	public Button messageClickButton;

	private ScoreManager scoreManager;

	private int step = 0;

	[TextArea(2, 4)]
	public string goodEndingMessage;
	[TextArea(2, 4)]
	public string normalEndingMessage;
	[TextArea(2, 4)]
	public string badEndingMessage;

	void Start()
	{
		scoreManager = ScoreManager.Instance;
		AudioManager.Instance.PlayBGM(AudioManager.Instance.resultBgm, 0.4f);

		// 最初は非表示
		messageText.gameObject.SetActive(false);
		resultText.gameObject.SetActive(false);
		resultTextback.gameObject.SetActive(false);
		retryButton.gameObject.SetActive(false);
		titleButton.gameObject.SetActive(false);

		// 画像類を一旦消す
		goodEndingImage.SetActive(false);
		normalEndingImage.SetActive(false);
		badEndingImage.SetActive(false);

		goodEndhisyo.SetActive(false);
		normalEndhisyo.SetActive(false);
		badEndhisyo.SetActive(false);

		// ★ シーン遷移直後に画像＋「今回の結果は…」を表示
		ShowInitialEnding();

		// 次のクリックで専用メッセージへ
		step = 1;

		messageClickButton.onClick.AddListener(OnClickProgress);
	}

	void ShowInitialEnding()
	{
		int score = scoreManager.totalScore;

		// 画像と秘書を表示
		if (score >= 200000000)
		{
			goodEndingImage.SetActive(true);
			goodEndhisyo.SetActive(true);
			goodEndsyatyo.SetActive(true);
		}
		else if (score >= 130000000)
		{
			normalEndingImage.SetActive(true);
			normalEndhisyo.SetActive(true);
			normalEndsyatyo.SetActive(true);
		}
		else
		{
			badEndingImage.SetActive(true);
			badEndhisyo.SetActive(true);
			badEndsyatyo.SetActive(true);
		}

		// ★ 最初の共通メッセージを表示
		messageText.gameObject.SetActive(true);
		messageText.text = "今回の結果は…";
	}

	void OnClickProgress()
	{
		if (step == 1)
		{
			// ★ エンディング専用メッセージ表示段階
			int score = scoreManager.totalScore;

			if (score >= 200000000)
			{
				AudioManager.Instance.PlaySE(AudioManager.Instance.happySe);
				messageText.text = goodEndingMessage;
			}
			else if (score >= 130000000)
			{
				AudioManager.Instance.PlaySE(AudioManager.Instance.neutralSe);
				messageText.text = normalEndingMessage;
			}
			else
			{
				AudioManager.Instance.PlaySE(AudioManager.Instance.sadSe);
				messageText.text = badEndingMessage;
			}
			step = 2;
		}
		else if (step == 2)
		{
			// ★ 結果表示段階
			resultText.gameObject.SetActive(true); 
			resultTextback.gameObject.SetActive(true);
			AudioManager.Instance.PlaySE(AudioManager.Instance.clickSe);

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

			step = 3;
		}
	}
}
