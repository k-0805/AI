using UnityEngine;

[CreateAssetMenu(fileName = "CompanyData", menuName = "GameJam/Company")]
public class CompanyData : ScriptableObject
{
	public string companyName;
	public string performance;
	public int reputationStars;

	public int expectedProfit;   // プレイヤーに見せる予想利益
	public int actualProfit;     // プレイヤーに見せない実利益（マスクデータ）

	[TextArea(2, 4)]
	public string secretaryComment;
}
