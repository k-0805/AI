using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ConfirmationWindow : MonoBehaviour
{
	public TMP_Text companyNameText;
	public Button confirmButton;
	public Button cancelButton;

	private CompanyData currentData;
	private CompanySelectionView selectionView;
	public SecretaryController secretaryController;
	public TMP_Text secretaryMessageText;

	public void Initialize(CompanySelectionView view)
	{
		selectionView = view;
	}

	public void Show(CompanyData data)
	{
		currentData = data;
		companyNameText.text = data.companyName;

		secretaryController.SetMood(data.secretaryMood);

		selectionView.isInteractionLocked = true;   // ★ ロック

		gameObject.SetActive(true);
	}

	public void Hide()
	{
		selectionView.isInteractionLocked = false;  // ★ 解除
		gameObject.SetActive(false);
	}

	void Start()
	{
		confirmButton.onClick.AddListener(() =>
		{
			AudioManager.Instance.PlaySE(AudioManager.Instance.clickSe);
			selectionView.OnCompanyConfirmed(currentData);
			secretaryController.ResetToDefault();
			Hide();
		});

		cancelButton.onClick.AddListener(() =>
		{
			AudioManager.Instance.PlaySE(AudioManager.Instance.clickSe);
			secretaryController.ResetToDefault();
			Hide();
		});

	}
}
