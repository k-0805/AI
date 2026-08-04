using UnityEngine;

public static class NumberFormatter
{
	public static string FormatJapaneseNumber(long value)
	{
		if (value >= 100000000) // 1億以上
		{
			long oku = value / 100000000;
			long man = (value % 100000000) / 10000;
			if (man > 0)
				return $"{oku}億{man}万";
			else
				return $"{oku}億";
		}
		else if (value >= 10000) // 1万以上
		{
			long man = value / 10000;
			long rest = value % 10000;
			if (rest > 0)
				return $"{man}万{rest}";
			else
				return $"{man}万";
		}
		else
		{
			return value.ToString();
		}
	}
}
