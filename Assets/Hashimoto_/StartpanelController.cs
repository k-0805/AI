using UnityEngine;

public class StartpanelController : MonoBehaviour
{
    [SerializeField] GameObject titlePanel;
    [SerializeField] GameObject setumeiPanel;
    [SerializeField] GameObject setumeiPanel2;
    
    void Start()
    {
        Default();
    }

    public void Default()
    {
        titlePanel.SetActive(true);
        setumeiPanel.SetActive(false);
        setumeiPanel2.SetActive(false);
    }

    public void PanelSetting()
    {
        AudioManager.Instance.PlaySE(AudioManager.Instance.clickSe);
        titlePanel.SetActive(false);
        setumeiPanel.SetActive(true);
        setumeiPanel2.SetActive(false);
    }

    public void panel2Setting()
    {
        AudioManager.Instance.PlaySE(AudioManager.Instance.clickSe);
        titlePanel.SetActive(false);
        setumeiPanel.SetActive(false);
        setumeiPanel2.SetActive(true);
    }
}
