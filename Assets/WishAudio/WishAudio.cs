using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class WishAudio : MonoBehaviour
{
    [Header("背景音樂")]
    public AudioClip backgroundMusic;

    [Header("跳躍音效")]
    public AudioClip jumpSound;

    [Header("彩虹彈跳音效")]
    public AudioClip bounceSound;

    [Header("平台消失音效")]
    public AudioClip disappearSound;

    [Header("一般背景音量")]
    [Range(0f, 1f)]
    public float musicVolume = 0.35f;

    [Header("過關背景音量")]
    [Range(0f, 1f)]
    public float clearMusicVolume = 0.10f;

    [Header("音效音量")]
    [Range(0f, 1f)]
    public float effectVolume = 0.8f;

    [Header("音量漸變時間")]
    public float fadeDuration = 0.8f;

    [Header("彈跳判斷")]
    public float bounceThreshold = 13.5f;

    [Header("黑色消失平台")]
    public Collider2D disappearingPlatform;

    private static AudioSource musicSource;

    private AudioSource effectSource;
    private Rigidbody2D rb;

    private float lastVelocityY;
    private bool wasSolid;
    private bool isGameClear = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // 建立跨場景背景音樂
        SetupBackgroundMusic();

        // 建立獨立音效播放器
        SetupEffectSource();

        if (disappearingPlatform != null)
        {
            wasSolid = disappearingPlatform.enabled;
        }
    }

    // 背景音樂設定
    void SetupBackgroundMusic()
    {
        // 第一次進入遊戲時建立
        if (musicSource == null)
        {
            GameObject bgmObject =
                new GameObject("BGM_Manager");

            // 切換場景後保留背景音樂
            DontDestroyOnLoad(bgmObject);

            musicSource =
                bgmObject.AddComponent<AudioSource>();

            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.spatialBlend = 0f;
            musicSource.volume = musicVolume;

            if (backgroundMusic != null)
            {
                musicSource.clip = backgroundMusic;
                musicSource.Play();

                Debug.Log("背景音樂開始播放");
            }
            else
            {
                Debug.LogWarning("尚未設定背景音樂！");
            }
        }
        else
        {
            // 重新開始遊戲時延續原本的音樂
            if (backgroundMusic != null &&
                musicSource.clip != backgroundMusic)
            {
                musicSource.clip = backgroundMusic;
                musicSource.Play();
            }
            else if (!musicSource.isPlaying &&
                     musicSource.clip != null)
            {
                musicSource.Play();
            }
        }
    }

    // 音效播放器
    void SetupEffectSource()
    {
        GameObject sfxObject =
            new GameObject("SFX_AudioSource");

        sfxObject.transform.SetParent(
            transform, false
        );

        effectSource =
            sfxObject.AddComponent<AudioSource>();

        effectSource.playOnAwake = false;
        effectSource.loop = false;
        effectSource.spatialBlend = 0f;
        effectSource.volume = effectVolume;
    }

    void FixedUpdate()
    {
        if (isGameClear)
        {
            return;
        }

        float currentVelocityY = rb.linearVelocity.y;

        // 偵測跳躍
        if (lastVelocityY <= 1f &&
            currentVelocityY > 3f)
        {
            if (currentVelocityY >= bounceThreshold)
            {
                // 彩虹彈跳音效
                if (bounceSound != null)
                {
                    effectSource.PlayOneShot(
                        bounceSound
                    );
                }
            }
            else
            {
                // 普通跳躍音效
                if (jumpSound != null)
                {
                    effectSource.PlayOneShot(
                        jumpSound
                    );
                }
            }
        }

        lastVelocityY = currentVelocityY;
    }

    void Update()
    {
        // 背景音樂漸變
        UpdateMusicVolume();

        if (isGameClear)
        {
            return;
        }

        effectSource.volume = effectVolume;

        // 偵測黑色平台消失
        if (disappearingPlatform != null)
        {
            bool isSolid =
                disappearingPlatform.enabled;

            if (wasSolid && !isSolid)
            {
                if (disappearSound != null)
                {
                    effectSource.PlayOneShot(
                        disappearSound
                    );
                }
            }

            wasSolid = isSolid;
        }
    }

    // 背景音量漸變
    void UpdateMusicVolume()
    {
        if (musicSource == null)
        {
            return;
        }

        float targetVolume = isGameClear
            ? clearMusicVolume
            : musicVolume;

        if (fadeDuration <= 0f)
        {
            musicSource.volume = targetVolume;
            return;
        }

        float fadeSpeed =
            Mathf.Max(
                Mathf.Abs(musicVolume - clearMusicVolume),
                0.01f
            ) / fadeDuration;

        musicSource.volume = Mathf.MoveTowards(
            musicSource.volume,
            targetVolume,
            fadeSpeed * Time.unscaledDeltaTime
        );
    }

    // 碰到終點旗子
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Finish") &&
            !isGameClear)
        {
            isGameClear = true;

            Debug.Log("過關，背景音樂降低音量");
        }
    }

    // 切換場景時保留過關音量
    void OnDestroy()
    {
        if (isGameClear && musicSource != null)
        {
            musicSource.volume = clearMusicVolume;
        }
    }
}