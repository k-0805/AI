using System.Collections.Generic;
using UnityEngine;

public class CompanyRandomizer : MonoBehaviour
{
	public CompanyData[] allCompanies;

	private List<CompanyData> usedCompanies = new List<CompanyData>();

	// ★未使用企業から3つ抽選して返す
	public List<CompanyData> GetNextSelection()
	{
		List<CompanyData> candidates = new List<CompanyData>();

		foreach (var c in allCompanies)
		{
			if (!usedCompanies.Contains(c))
				candidates.Add(c);
		}

		return GetRandomCompaniesFromList(candidates, 3);
	}

	// ★選ばれた企業を記録
	public void MarkAsUsed(CompanyData data)
	{
		if (!usedCompanies.Contains(data))
			usedCompanies.Add(data);
	}

	// ★リストからランダム抽選
	private List<CompanyData> GetRandomCompaniesFromList(List<CompanyData> list, int count)
	{
		for (int i = 0; i < list.Count; i++)
		{
			int rand = Random.Range(i, list.Count);
			var temp = list[i];
			list[i] = list[rand];
			list[rand] = temp;
		}

		return list.GetRange(0, count);
	}
}
