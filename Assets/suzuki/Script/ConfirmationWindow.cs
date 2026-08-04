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

		companyNameText.text = $"{data.companyName}";

		// ★ 秘書の表情とメッセージを mood に応じて切り替え
		secretaryController.SetMood(data.secretaryMood);

		gameObject.SetActive(true);
	}

	public void Hide()
    {
        gameObject.SetActive(false);
    }

    void Start()
    {
		confirmButton.onClick.AddListener(() =>
		{
			selectionView.OnCompanyConfirmed(currentData);
			secretaryController.ResetToDefault();
			Hide();
		});

		cancelButton.onClick.AddListener(() =>
		{
			secretaryController.ResetToDefault();
			Hide();
		});

	}
}
