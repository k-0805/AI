using UnityEngine;

public class TitleBgmPlayer : MonoBehaviour
{
    void Start()
    {
        AudioManager.Instance.PlayBGM(AudioManager.Instance.titleBgm, 0.4f);
    }
}