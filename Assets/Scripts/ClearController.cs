using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class ClearController : MonoBehaviour
{
    [Header("過關收集成果")]
    public TMP_Text resultText;

    [Header("成員總數")]
    public int totalMembers = 6;

    [Header("遊戲場景名稱")]
    public string gameSceneName = "Game";

    [Header("文字顏色")]
    public string normalColor = "#4E956B";
    public string completeColor = "#C48B23";

    private bool isLoading = false;

    void Start()
    {
        Time.timeScale = 1f;

        ShowResult();
    }

    // 顯示收集成果
    void ShowResult()
    {
        int count = MemberManager.finalCount;

        if (resultText == null)
        {
            Debug.LogWarning("尚未設定 ResultText！");
            return;
        }

        Color textColor;

        if (count >= totalMembers)
        {
            resultText.text =
                "ALL MEMBERS COLLECTED!  " +
                count + " / " + totalMembers;

            if (ColorUtility.TryParseHtmlString(
                completeColor, out textColor))
            {
                resultText.color = textColor;
            }
        }
        else
        {
            resultText.text =
                "MEMBERS  " +
                count + " / " + totalMembers;

            if (ColorUtility.TryParseHtmlString(
                normalColor, out textColor))
            {
                resultText.color = textColor;
            }
        }
    }

    void Update()
    {
        if (isLoading)
        {
            return;
        }

#if ENABLE_INPUT_SYSTEM

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            RestartGame();
        }

        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press
            .wasPressedThisFrame)
        {
            RestartGame();
        }

        if (Keyboard.current != null &&
            Keyboard.current.rKey.wasPressedThisFrame)
        {
            RestartGame();
        }

#else

        if (Input.GetMouseButtonDown(0))
        {
            RestartGame();
        }

        if (Input.touchCount > 0 &&
            Input.GetTouch(0).phase == TouchPhase.Began)
        {
            RestartGame();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartGame();
        }

#endif
    }

    public void RestartGame()
    {
        if (isLoading)
        {
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(
            gameSceneName))
        {
            Debug.LogError(
                "找不到 Game 場景，請檢查 Scene List！"
            );

            return;
        }

        isLoading = true;

        Time.timeScale = 1f;

        MemberManager.finalCount = 0;

        SceneManager.LoadScene(gameSceneName);
    }
}