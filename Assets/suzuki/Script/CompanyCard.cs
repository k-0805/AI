using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CompanyCard : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
	public TMP_Text nameText;
	public TMP_Text performanceText;
	public TMP_Text reputationLabel;
	public TMP_Text reputationText;
	public TMP_Text profitText;
	public Transform reputationStarsContainer;
	public Sprite starSprite;

	private CompanyData currentData;
	private SecretaryMessageWindow messageWindow;
	private ConfirmationWindow confirmationWindow;
	public ResultPanel resultPanel;
	private CompanySelectionView selectionView;

	public void Initialize(
		SecretaryMessageWindow window,
		ConfirmationWindow confirm,
		ResultPanel result,
		CompanySelectionView view)   // ← 追加
	{
		messageWindow = window;
		confirmationWindow = confirm;
		resultPanel = result;
		selectionView = view;        // ← 追加
	}
	
	public void SetData(CompanyData data)
	{
		currentData = data;

		nameText.text = data.companyName;
		performanceText.text = $"業績: {data.performance}";
		reputationLabel.text = "評判：";

		// ★ CompanyCard のフォーマッタを使う
		string formatted = NumberFormatter.FormatJapaneseNumber(data.expectedProfit);
		profitText.text = $"予想利益:{formatted}";

		UpdateStarIcons(data.reputationStars);
	}

	private void UpdateStarIcons(int starCount)
	{
		// 既存の星を削除
		foreach (Transform child in reputationStarsContainer)
		{
			Destroy(child.gameObject);
		}

		for (int i = 0; i < starCount; i++)
		{
			GameObject starObj = new GameObject("Star", typeof(UnityEngine.UI.Image));
			var img = starObj.GetComponent<UnityEngine.UI.Image>();
			img.sprite = starSprite;

			// ★ サイズを固定する（重要）
			RectTransform rt = starObj.GetComponent<RectTransform>();
			rt.sizeDelta = new Vector2(32, 32); // ← 好きなサイズに調整

			// 親にセット
			starObj.transform.SetParent(reputationStarsContainer, false);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		messageWindow.ShowMessage(currentData.secretaryComment);
		selectionView.OnCardHover(true);   // ← 追加
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		messageWindow.HideMessage();
		selectionView.OnCardHover(false);  // ← 追加
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		confirmationWindow.Show(currentData);
	}

}
