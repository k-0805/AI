using UnityEngine;

[CreateAssetMenu(fileName = "CompanyData", menuName = "GameJam/Company")]
public class CompanyData : ScriptableObject
{
	public string companyName;//社名
	public string performance;//業績
	public int reputationStars;//評判の星の数
	public string secretaryreaction;
	public int expectedProfit;   // プレイヤーに見せる予想利益
	public int actualProfit;     // プレイヤーに見せない実利益（マスクデータ）

	[TextArea(2, 4)]
	public string secretaryComment; //秘書からの評価メッセージ
	[TextArea(2, 4)]
	public string tradeDescription;   // ← 取引の様子を表す文章
	public enum SecretaryMood
	{
		High,
		Normal,
		Low
	}
	public SecretaryMood secretaryMood;
	public Sprite companyImage;
}
