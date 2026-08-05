using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CompanyCard : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
	public TMP_Text nameText;
	public TMP_Text performanceText;
	public TMP_Text secretaryreaction;
	public TMP_Text reputationLabel;
	public TMP_Text reputationText;
	public TMP_Text profitText;
	public Transform reputationStarsContainer;
	public Sprite starSprite;
	public Image companyImageUI;

	public CompanyData data;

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
		this.data = data;
		currentData = data;

		nameText.text = data.companyName;
		performanceText.text = $"業績: {data.performance}";
		reputationLabel.text = "評判：";
		secretaryreaction.text = $"秘書の評価:{data.secretaryreaction}";

		string formatted = NumberFormatter.FormatJapaneseNumber(data.expectedProfit);
		profitText.text = $"予想利益:{formatted}";

		UpdateStarIcons(data.reputationStars);

		// ★ 追加：企業画像をセット
		if (companyImageUI != null)
		{
			companyImageUI.sprite = data.companyImage;
		}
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
		if (selectionView == null) return;
		if (selectionView.isInteractionLocked) return;   // ★ 共通ロック

		selectionView.OnCardHover(this);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (selectionView == null) return;
		if (selectionView.isInteractionLocked) return;   // ★ 共通ロック

		selectionView.OnCardHover(null);
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (selectionView == null) return;
		if (selectionView.isInteractionLocked) return;   // ★ 共通ロック

		AudioManager.Instance.PlaySE(AudioManager.Instance.openPanelSe);
		confirmationWindow.Show(currentData);
	}

}
