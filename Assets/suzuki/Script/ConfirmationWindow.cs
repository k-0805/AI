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

    public void Initialize(CompanySelectionView view)
    {
        selectionView = view;
    }

    public void Show(CompanyData data)
    {
        currentData = data;
        companyNameText.text = $"{data.companyName} と取引しますか？";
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
            Hide();
        });

        cancelButton.onClick.AddListener(() =>
        {
            Hide();
        });
    }
}
