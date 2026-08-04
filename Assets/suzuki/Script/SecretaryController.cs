using TMPro;
using UnityEngine;
using static CompanyData;

public class SecretaryController : MonoBehaviour
{
	[Header("秘書の表情（3種類）")]
	public GameObject highSprite;
	public GameObject normalSprite;
	public GameObject lowSprite;

	[Header("秘書メッセージ表示欄")]
	public TMP_Text secretaryMessageText;

	public string highMessage = "今回の取引はとても良い結果になりそうです！";
	public string normalMessage = "まずまずの結果になりそうですね。";
	public string lowMessage = "少し心配な取引ですが…頑張りましょう。";

	public void SetMood(SecretaryMood mood)
	{
		// ★ まず全ての表情を非表示にする
		highSprite.SetActive(false);
		normalSprite.SetActive(false);
		lowSprite.SetActive(false);

		// ★ 評価値に応じて該当表情だけ表示
		switch (mood)
		{
			case SecretaryMood.High:
				highSprite.SetActive(true);
				secretaryMessageText.text = highMessage;
				break;

			case SecretaryMood.Normal:
				normalSprite.SetActive(true);
				secretaryMessageText.text = normalMessage;
				break;

			case SecretaryMood.Low:
				lowSprite.SetActive(true);
				secretaryMessageText.text = lowMessage;
				break;
		}
	}

	// ★ 呼び出し後に表情を消したい場合（必要なら使う）
	public void ResetToDefault()
	{
		highSprite.SetActive(false);
		normalSprite.SetActive(true);
		lowSprite.SetActive(false);

		secretaryMessageText.text = "";
	}
}
