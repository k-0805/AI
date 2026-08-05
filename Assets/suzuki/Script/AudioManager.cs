using UnityEngine;

public class AudioManager : MonoBehaviour
{
	public static AudioManager Instance;

	[Header("Audio Sources")]
	public AudioSource bgmSource;
	public AudioSource seSource;

	[Header("BGM Clips")]
	public AudioClip titleBgm;
	public AudioClip mainBgm;
	public AudioClip resultBgm;

	[Header("SE Clips")]
	public AudioClip clickSe;          // 汎用クリック
	public AudioClip textSe;           // 文字送り
	public AudioClip hoverSe;          // カードホバー
	public AudioClip openPanelSe;      // 確認パネル表示
	public AudioClip happySe;
	public AudioClip neutralSe;
	public AudioClip sadSe;

	void Awake()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(gameObject);
			return;
		}

		Instance = this;
		DontDestroyOnLoad(gameObject);
	}

	public void PlayBGM(AudioClip clip, float volume = 1f)
	{
		if (clip == null) return;

		bgmSource.clip = clip;
		bgmSource.volume = volume;
		bgmSource.loop = true;
		bgmSource.Play();
	}

	public void PlaySE(AudioClip clip, float volume = 1f)
	{
		if (clip == null) return;

		seSource.PlayOneShot(clip, volume);
	}
}
