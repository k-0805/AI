using UnityEngine;
using TMPro;

public class SecretaryMessageWindow : MonoBehaviour
{
	public TMP_Text messageText;

	public void ShowMessage(string msg)
	{
		messageText.text = msg;
		messageText.gameObject.SetActive(true);
	}

	public void HideMessage()
	{
		messageText.gameObject.SetActive(false);
	}
}
