using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [HideInInspector] public int score = 0;
    [HideInInspector] public int lives = 3;
    [HideInInspector] public bool isGameOver = false;

    private TMP_Text scoreText;
    private TMP_Text livesText;
    private TMP_Text finalScoreText;
    private GameObject gameOverPanel;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    void Start()
    {
        BuildUI();
        UpdateUI();
    }

    void BuildUI()
    {
        // ── Canvas ───────────────────────────────────────────────────────────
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

        // ── Score (top-left) ─────────────────────────────────────────────────
        scoreText = CreateTMP(canvas.transform, "ScoreText", "Score: 0",
            new Vector2(120, -40), new Vector2(220, 50),
            new Vector2(0, 1), new Vector2(0, 1), 28, TextAlignmentOptions.Left);

        // ── Lives (top-right) ────────────────────────────────────────────────
        livesText = CreateTMP(canvas.transform, "LivesText", "Lives: ❤❤❤",
            new Vector2(-120, -40), new Vector2(220, 50),
            new Vector2(1, 1), new Vector2(1, 1), 28, TextAlignmentOptions.Right);

        // ── Game Over Panel ──────────────────────────────────────────────────
        gameOverPanel = new GameObject("GameOverPanel");
        gameOverPanel.transform.SetParent(canvas.transform, false);
        Image bg = gameOverPanel.AddComponent<Image>();
        bg.color = new Color(0f, 0f, 0f, 0.80f);
        RectTransform pr = gameOverPanel.GetComponent<RectTransform>();
        pr.anchorMin = new Vector2(0.25f, 0.3f);
        pr.anchorMax = new Vector2(0.75f, 0.7f);
        pr.offsetMin = pr.offsetMax = Vector2.zero;

        CreateTMP(gameOverPanel.transform, "Title", "GAME OVER",
            new Vector2(0, 70), new Vector2(400, 70),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), 48, TextAlignmentOptions.Center, Color.red);

        finalScoreText = CreateTMP(gameOverPanel.transform, "FinalScore", "Final Score: 0",
            new Vector2(0, 5), new Vector2(400, 50),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), 28, TextAlignmentOptions.Center);

        // Restart button
        GameObject btnGO = new GameObject("RestartBtn");
        btnGO.transform.SetParent(gameOverPanel.transform, false);
        Image btnImg = btnGO.AddComponent<Image>();
        btnImg.color = new Color(0.1f, 0.7f, 0.2f);
        Button btn = btnGO.AddComponent<Button>();
        btn.onClick.AddListener(RestartGame);
        RectTransform br = btnGO.GetComponent<RectTransform>();
        br.anchorMin = br.anchorMax = new Vector2(0.5f, 0.5f);
        br.anchoredPosition = new Vector2(0, -65);
        br.sizeDelta = new Vector2(180, 50);
        CreateTMP(btnGO.transform, "BtnLabel", "▶  RESTART",
            Vector2.zero, new Vector2(180, 50),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), 22, TextAlignmentOptions.Center);

        gameOverPanel.SetActive(false);
    }

    TMP_Text CreateTMP(Transform parent, string goName, string text,
        Vector2 pos, Vector2 size, Vector2 anchorMin, Vector2 anchorMax,
        int fontSize, TextAlignmentOptions align, Color? col = null)
    {
        GameObject go = new GameObject(goName);
        go.transform.SetParent(parent, false);
        TMP_Text t = go.AddComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = fontSize;
        t.color = col ?? Color.white;
        t.fontStyle = FontStyles.Bold;
        t.alignment = align;
        RectTransform r = go.GetComponent<RectTransform>();
        r.anchorMin = anchorMin;
        r.anchorMax = anchorMax;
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
        if (livesText != null)
        {
            string hearts = "";
            for (int i = 0; i < lives; i++) hearts += "❤ ";
            livesText.text = hearts.TrimEnd();
        }
    }
}
