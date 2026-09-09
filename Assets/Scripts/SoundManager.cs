using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("효과음 클립")]
    [SerializeField] private AudioClip clickSound;
    [SerializeField] private AudioClip levelUpSound;
    [SerializeField] private AudioClip bossWarningSound;

    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = gameObject.AddComponent<AudioSource>();
    }

    public void PlayClick() => audioSource.PlayOneShot(clickSound);
    public void PlayLevelUp() => audioSource.PlayOneShot(levelUpSound);
    public void PlayBossWarning() => audioSource.PlayOneShot(bossWarningSound);
}