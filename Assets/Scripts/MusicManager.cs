using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [Header("音量設定")]
    public float normalVolume = 0.25f;
    public float clearVolume = 0.1f;
    public float fadeDuration = 1f;

    private AudioSource bgm;
    private Coroutine fadeCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        bgm = GetComponent<AudioSource>();
        bgm.loop = true;
        bgm.volume = normalVolume;

        if (!bgm.isPlaying)
        {
            bgm.Play();
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (Instance != this)
            return;

        float targetVolume = scene.name == "ClearScene"
            ? clearVolume
            : normalVolume;

        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }

        fadeCoroutine = StartCoroutine(
            FadeVolume(targetVolume)
        );
    }

    private IEnumerator FadeVolume(float targetVolume)
    {
        float startVolume = bgm.volume;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            bgm.volume = Mathf.Lerp(
                startVolume,
                targetVolume,
                elapsed / fadeDuration
            );

            yield return null;
        }

        bgm.volume = targetVolume;
    }
}