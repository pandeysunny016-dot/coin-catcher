using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [HideInInspector] public int score = 0;
    [HideInInspector] public int lives = 3;
    [HideInInspector] public bool isGameOver = false;

    private Text scoreText;
    private Text livesText;
    private Text finalScoreText;
    private GameObject gameOverPanel;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    void Start()
    {
        EnsureEventSystem();
        BuildUI();
        UpdateUI();
    }

    void Update()
    {
        if (isGameOver && Keyboard.current != null &&
            (Keyboard.current.rKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame))
        {
            RestartGame();
        }
    }

    void EnsureEventSystem()
    {
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();
        }
    }

    void BuildUI()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasGO = new GameObject("Canvas");
            canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler cs = canvasGO.AddComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1920, 1080);
            canvasGO.AddComponent<GraphicRaycaster>();
        }

        // Score (top-left)
        scoreText = CreateLabel(canvas.transform, "ScoreText", "Score: 0",
            new Vector2(30, -30), new Vector2(350, 60),
            new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1),
            40, TextAnchor.UpperLeft);

        // Lives (top-right)
        livesText = CreateLabel(canvas.transform, "LivesText", "Lives: 3",
            new Vector2(-30, -30), new Vector2(350, 60),
            new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1),
            40, TextAnchor.UpperRight);

        // Game Over Panel
        gameOverPanel = new GameObject("GameOverPanel");
        gameOverPanel.transform.SetParent(canvas.transform, false);
        Image bg = gameOverPanel.AddComponent<Image>();
        bg.color = new Color(0f, 0f, 0f, 0.80f);
        RectTransform pr = gameOverPanel.GetComponent<RectTransform>();
        pr.anchorMin = new Vector2(0.25f, 0.25f);
        pr.anchorMax = new Vector2(0.75f, 0.75f);
        pr.offsetMin = pr.offsetMax = Vector2.zero;

        CreateLabel(gameOverPanel.transform, "Title", "GAME OVER",
            new Vector2(0, 90), new Vector2(500, 80),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            64, TextAnchor.MiddleCenter, Color.red);

        finalScoreText = CreateLabel(gameOverPanel.transform, "FinalScore", "Final Score: 0",
            new Vector2(0, 10), new Vector2(500, 60),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            42, TextAnchor.MiddleCenter, Color.white);

        // Restart button
        GameObject btnGO = new GameObject("RestartBtn");
        btnGO.transform.SetParent(gameOverPanel.transform, false);
        Image btnImg = btnGO.AddComponent<Image>();
        btnImg.color = new Color(0.15f, 0.7f, 0.25f);
        Button btn = btnGO.AddComponent<Button>();
        btn.onClick.AddListener(RestartGame);
        RectTransform br = btnGO.GetComponent<RectTransform>();
        br.anchorMin = br.anchorMax = br.pivot = new Vector2(0.5f, 0.5f);
        br.anchoredPosition = new Vector2(0, -80);
        br.sizeDelta = new Vector2(260, 70);

        CreateLabel(btnGO.transform, "BtnLabel", "RESTART (R)",
            Vector2.zero, new Vector2(260, 70),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            30, TextAnchor.MiddleCenter, Color.white);

        gameOverPanel.SetActive(false);
    }

    Text CreateLabel(Transform parent, string goName, string text,
        Vector2 pos, Vector2 size, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
        int fontSize, TextAnchor align, Color? col = null)
    {
        GameObject go = new GameObject(goName);
        go.transform.SetParent(parent, false);
        Text t = go.AddComponent<Text>();
        t.text = text;
        Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (f == null) f = Font.CreateDynamicFontFromOSFont("Arial", fontSize);
        t.font = f;
        t.fontSize = fontSize;
        t.color = col ?? Color.white;
        t.fontStyle = FontStyle.Bold;
        t.alignment = align;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        RectTransform r = go.GetComponent<RectTransform>();
        r.anchorMin = anchorMin;
        r.anchorMax = anchorMax;
        r.pivot = pivot;
        r.anchoredPosition = pos;
        r.sizeDelta = size;
        return t;
    }

    public void AddScore(int amount)
    {
        if (isGameOver) return;
        score += amount;
        UpdateUI();
    }

    public void LoseLife()
    {
        if (isGameOver) return;
        lives--;
        UpdateUI();
        if (lives <= 0) TriggerGameOver();
    }

    void TriggerGameOver()
    {
        isGameOver = true;
        CoinSpawner spawner = FindFirstObjectByType<CoinSpawner>();
        if (spawner != null) spawner.enabled = false;

        foreach (Coin coin in FindObjectsByType<Coin>(FindObjectsSortMode.None))
            Destroy(coin.gameObject);

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (finalScoreText != null)
                finalScoreText.text = "Final Score: " + score;
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void UpdateUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
        if (livesText != null) livesText.text = "Lives: " + lives;
    }
}
