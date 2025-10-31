using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup; // For fade animation
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private Button homeButton;
    [SerializeField] private Button retryButton;
    [SerializeField] private float fadeDuration = 0.5f;

    private bool isVisible = false;

    void Awake()
    {
        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
        }
        HideImmediate();
        if (homeButton != null)
        {
            homeButton.onClick.AddListener(OnHomeClicked);
        }
        if (retryButton != null)
        {
            retryButton.onClick.AddListener(OnRetryClicked);
        }
    }

    public void Show(int finalScore)
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + finalScore.ToString();
        }
        gameObject.SetActive(true);
        isVisible = true;
        StopAllCoroutines();
        StartCoroutine(FadeCanvas(0f, 1f, fadeDuration));
    }

    public void HideImmediate()
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
        }
        gameObject.SetActive(false);
        isVisible = false;
    }

    System.Collections.IEnumerator FadeCanvas(float from, float to, float duration)
    {
        if (canvasGroup == null)
        {
            yield break;
        }
        canvasGroup.alpha = from;
        canvasGroup.blocksRaycasts = true;
        canvasGroup.interactable = true;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }
        canvasGroup.alpha = to;
    }

    private void OnHomeClicked()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    private void OnRetryClicked()
    {
        Time.timeScale = 1f;
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.name);
    }

    public static GameOverUI CreateDefault()
    {
        // Ensure EventSystem
        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }

        // Canvas root
        GameObject canvasGO = new GameObject("GameOverCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5000; // ensure on top
        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        // Panel
        GameObject panelGO = new GameObject("GameOverOverlay", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
        panelGO.transform.SetParent(canvasGO.transform, false);
        RectTransform panelRT = panelGO.GetComponent<RectTransform>();
        panelRT.anchorMin = new Vector2(0, 0);
        panelRT.anchorMax = new Vector2(1, 1);
        panelRT.offsetMin = Vector2.zero;
        panelRT.offsetMax = Vector2.zero;
        Image panelImg = panelGO.GetComponent<Image>();
        panelImg.color = new Color(0, 0, 0, 0.6f);

        // Add component
        GameOverUI ui = panelGO.AddComponent<GameOverUI>();
        ui.canvasGroup = panelGO.GetComponent<CanvasGroup>();

        // Title
        GameObject titleGO = new GameObject("Title", typeof(RectTransform), typeof(TextMeshProUGUI));
        titleGO.transform.SetParent(panelGO.transform, false);
        RectTransform titleRT = titleGO.GetComponent<RectTransform>();
        titleRT.anchorMin = new Vector2(0.5f, 0.75f);
        titleRT.anchorMax = new Vector2(0.5f, 0.75f);
        titleRT.sizeDelta = new Vector2(800, 120);
        TextMeshProUGUI titleTMP = titleGO.GetComponent<TextMeshProUGUI>();
        titleTMP.text = "Game Over";
        titleTMP.alignment = TextAlignmentOptions.Center;
        titleTMP.fontSize = 72;
        if (TMP_Settings.defaultFontAsset != null)
        {
            titleTMP.font = TMP_Settings.defaultFontAsset;
        }
        ui.titleText = titleTMP;

        // Score
        GameObject scoreGO = new GameObject("Score", typeof(RectTransform), typeof(TextMeshProUGUI));
        scoreGO.transform.SetParent(panelGO.transform, false);
        RectTransform scoreRT = scoreGO.GetComponent<RectTransform>();
        scoreRT.anchorMin = new Vector2(0.5f, 0.6f);
        scoreRT.anchorMax = new Vector2(0.5f, 0.6f);
        scoreRT.sizeDelta = new Vector2(600, 90);
        TextMeshProUGUI scoreTMP = scoreGO.GetComponent<TextMeshProUGUI>();
        scoreTMP.text = "Score: 0";
        scoreTMP.alignment = TextAlignmentOptions.Center;
        scoreTMP.fontSize = 48;
        if (TMP_Settings.defaultFontAsset != null)
        {
            scoreTMP.font = TMP_Settings.defaultFontAsset;
        }
        ui.scoreText = scoreTMP;

        // Home button
        GameObject homeGO = CreateButton("HomeButton", panelGO.transform, new Vector2(0.45f, 0.4f), new Vector2(260, 80), "Home");
        ui.homeButton = homeGO.GetComponent<Button>();

        // Retry button
        GameObject retryGO = CreateButton("RetryButton", panelGO.transform, new Vector2(0.55f, 0.4f), new Vector2(260, 80), "Retry");
        ui.retryButton = retryGO.GetComponent<Button>();

        ui.Awake();
        ui.HideImmediate();
        return ui;
    }

    private static GameObject CreateButton(string name, Transform parent, Vector2 anchor, Vector2 size, string label)
    {
        GameObject btnGO = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        btnGO.transform.SetParent(parent, false);
        RectTransform rt = btnGO.GetComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.sizeDelta = size;
        Image img = btnGO.GetComponent<Image>();
        img.color = new Color(1, 1, 1, 0.9f);
        Button btn = btnGO.GetComponent<Button>();

        GameObject labelGO = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        labelGO.transform.SetParent(btnGO.transform, false);
        RectTransform lrt = labelGO.GetComponent<RectTransform>();
        lrt.anchorMin = new Vector2(0, 0);
        lrt.anchorMax = new Vector2(1, 1);
        lrt.offsetMin = Vector2.zero;
        lrt.offsetMax = Vector2.zero;
        TextMeshProUGUI tmp = labelGO.GetComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.fontSize = 32;
        tmp.color = Color.black;
        if (TMP_Settings.defaultFontAsset != null)
        {
            tmp.font = TMP_Settings.defaultFontAsset;
        }
        return btnGO;
    }
}


