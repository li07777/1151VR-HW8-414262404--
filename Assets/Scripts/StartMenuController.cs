using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class StartMenuController : MonoBehaviour
{
    [Header("遊戲說明視窗")]
    public GameObject howToPlayPanel;

    [Header("場景設定")]
    public string gameSceneName = "Game";

    [Header("按鈕音效")]
    public AudioSource buttonAudio;
    public AudioClip clickSound;

    [Header("切換延遲")]
    public float transitionDelay = 0.3f;

    private bool isChangingScene = false;

    private void Start()
    {
        Time.timeScale = 1f;

        if (howToPlayPanel != null)
        {
            howToPlayPanel.SetActive(false);
        }
    }

    private void PlayClickSound()
    {
        if (buttonAudio != null && clickSound != null)
        {
            buttonAudio.PlayOneShot(clickSound);
        }
    }

    // 開始遊戲
    public void StartGame()
    {
        if (isChangingScene)
            return;

        isChangingScene = true;

        PlayClickSound();

        StartCoroutine(LoadGame());
    }

    private IEnumerator LoadGame()
    {
        yield return new WaitForSecondsRealtime(
            transitionDelay
        );

        Time.timeScale = 1f;

        SceneManager.LoadScene(gameSceneName);
    }

    // 開啟遊戲說明
    public void ShowHowToPlay()
    {
        if (isChangingScene)
            return;

        PlayClickSound();

        if (howToPlayPanel != null)
        {
            howToPlayPanel.SetActive(true);
        }
    }

    // 關閉遊戲說明
    public void CloseHowToPlay()
    {
        if (isChangingScene)
            return;

        PlayClickSound();

        if (howToPlayPanel != null)
        {
            howToPlayPanel.SetActive(false);
        }
    }

    // 離開遊戲
    public void QuitGame()
    {
        if (isChangingScene)
            return;

        isChangingScene = true;

        PlayClickSound();

        StartCoroutine(ExitGame());
    }

    private IEnumerator ExitGame()
    {
        yield return new WaitForSecondsRealtime(
            transitionDelay
        );

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}