//using GamePush;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioClip backgroundMusic;

    public static AudioManager instance;

    private AudioSource musicSource;
    [SerializeField] private AudioClip _chalkSound;

    private async void Awake()
    {
        //await GP_Init.Ready;
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    async void Start()
    {
        musicSource = GetComponent<AudioSource>();
        //await GP_Init.Ready;
        musicSource.clip = backgroundMusic;
        ToggleMusic();
    }

    private void Update()
    {
        //AudioListener.pause = GameManager.soundOff;
    }

    public void PlaySFX(AudioClip clip)
    {
        musicSource.PlayOneShot(clip);
    }

    public void PlayChalk()
    {
        musicSource.PlayOneShot(_chalkSound);
    }

    public void ToggleMusic()
    {
        AudioListener.pause = GameManager.soundOff;
        if (GameManager.soundOff)
        {
            musicSource.Pause(); // Use Pause instead of Stop for smoother transition
        }
        else
        {
            musicSource.clip = backgroundMusic;
            musicSource.Play();
        }
    }

    public void PlayBackgroundMusic()
    {
        musicSource.clip = backgroundMusic;
        musicSource.Play();
    }

}
