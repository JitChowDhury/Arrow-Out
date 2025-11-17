using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Arrow Sounds")]
    public AudioClip blockedArrow;
    public AudioClip successArrow;

    [Header("UI Sounds")]
    public AudioClip clickButton;
    public AudioClip normalButton;
    public AudioClip winSound;
    public AudioClip loseSound;

    private AudioSource source;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
    }

    public void Play(AudioClip clip)
    {
        if (clip != null)
            source.PlayOneShot(clip);
    }
}
