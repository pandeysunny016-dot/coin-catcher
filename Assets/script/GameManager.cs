using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [System.NonSerialized] public int score = 0;
    [System.NonSerialized] public int highScore = 0;
    [System.NonSerialized] public int lives = 3;
    [System.NonSerialized] public int maxLives = 5;
    [System.NonSerialized] public int combo = 0;
    [System.NonSerialized] public bool isGameOver = false;
    [System.NonSerialized] public bool isPaused = false;

    private Canvas mainCanvas;
    private Text scoreText;
    private Text highScoreText;
    private Text comboText;
    private Text livesText;
    private Text finalScoreText;
    private Text newHighScoreText;
    private GameObject gameOverPanel;
    private GameObject pausePanel;

    void Awake()
    {
        Time.timeScale = 1f;
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        highScore = PlayerPrefs.GetInt("HighScore", 0);
    }

    void Start()
    {
        EnsureEventSystem();
        BuildUI();
        UpdateUI();
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        if (isGameOver)
        {
            if (Keyboard.current.rKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame)
                RestartGame();
            return;
        }

        if (Keyboard.current.pKey.wasPressedThisFrame || Keyboard.current.escapeKey.wasPressedThisFrame)
            TogglePause();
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
        mainCanvas = FindFirstObjectByType<Canvas>();
        if (mainCanvas == null)
        {
            GameObject canvasGO = new GameObject("Canvas");
            mainCanvas = canvasGO.AddComponent<Canvas>();
            mainCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler cs = canvasGO.AddComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1920, 1080);
            canvasGO.AddComponent<GraphicRaycaster>();
        }

        // Score (top-left)
        scoreText = CreateLabel(mainCanvas.transform, "ScoreText", "Score: 0",
            new Vector2(30, -25), new Vector2(350, 50),
            new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1),
            40, TextAnchor.UpperLeft);

        // Best Score (below Score)
        highScoreText = CreateLabel(mainCanvas.transform, "HighScoreText", "Best: " + highScore,
            new Vector2(30, -78), new Vector2(350, 40),
            new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1),
            26, TextAnchor.UpperLeft, new Color(1f, 0.85f, 0.3f));

        // Combo (top-center)
        comboText = CreateLabel(mainCanvas.transform, "ComboText", "",
            new Vector2(0, -25), new Vector2(350, 50),
            new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1),
            36, TextAnchor.UpperCenter, Color.cyan);

        // Lives (top-right)
        livesText = CreateLabel(mainCanvas.transform, "LivesText", "Lives: 3",
            new Vector2(-30, -25), new Vector2(350, 50),
            new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1),
            40, TextAnchor.UpperRight);

        // Pause hint (bottom-right)
        CreateLabel(mainCanvas.transform, "PauseHint", "P: Pause",
            new Vector2(-20, 15), new Vector2(200, 35),
            new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0),
            22, TextAnchor.LowerRight, new Color(1f, 1f, 1f, 0.55f));

        // Pause Panel
        pausePanel = CreateOverlayPanel("PausePanel", new Color(0f, 0f, 0f, 0.70f));
        CreateLabel(pausePanel.transform, "PauseTitle", "PAUSED",
            new Vector2(0, 40), new Vector2(400, 80),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            64, TextAnchor.MiddleCenter, Color.white);
        CreateLabel(pausePanel.transform, "PauseSub", "Press P or ESC to Resume",
            new Vector2(0, -40), new Vector2(500, 50),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            28, TextAnchor.MiddleCenter, Color.yellow);
        pausePanel.SetActive(false);

        // Game Over Panel
        gameOverPanel = CreateOverlayPanel("GameOverPanel", new Color(0f, 0f, 0f, 0.82f));

        CreateLabel(gameOverPanel.transform, "Title", "GAME OVER",
            new Vector2(0, 120), new Vector2(500, 80),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            64, TextAnchor.MiddleCenter, Color.red);

        finalScoreText = CreateLabel(gameOverPanel.transform, "FinalScore", "Final Score: 0",
            new Vector2(0, 40), new Vector2(500, 60),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            42, TextAnchor.MiddleCenter, Color.white);

        newHighScoreText = CreateLabel(gameOverPanel.transform, "NewHighScore", "NEW BEST SCORE!",
            new Vector2(0, -15), new Vector2(500, 45),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            30, TextAnchor.MiddleCenter, Color.yellow);
        newHighScoreText.gameObject.SetActive(false);

        // Restart button
        GameObject btnGO = new GameObject("RestartBtn");
        btnGO.transform.SetParent(gameOverPanel.transform, false);
        Image btnImg = btnGO.AddComponent<Image>();
        btnImg.color = new Color(0.15f, 0.7f, 0.25f);
        Button btn = btnGO.AddComponent<Button>();
        btn.onClick.AddListener(RestartGame);
        RectTransform br = btnGO.GetComponent<RectTransform>();
        br.anchorMin = br.anchorMax = br.pivot = new Vector2(0.5f, 0.5f);
        br.anchoredPosition = new Vector2(0, -95);
        br.sizeDelta = new Vector2(280, 70);

        CreateLabel(btnGO.transform, "BtnLabel", "RESTART (R)",
            Vector2.zero, new Vector2(280, 70),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            30, TextAnchor.MiddleCenter, Color.white);

        gameOverPanel.SetActive(false);
    }

    GameObject CreateOverlayPanel(string name, Color bgColor)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(mainCanvas.transform, false);
        Image bg = panel.AddComponent<Image>();
        bg.color = bgColor;
        RectTransform pr = panel.GetComponent<RectTransform>();
        pr.anchorMin = new Vector2(0.22f, 0.22f);
        pr.anchorMax = new Vector2(0.78f, 0.78f);
        pr.offsetMin = pr.offsetMax = Vector2.zero;
        return panel;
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

    public int AddScoreWithCombo(int baseAmount)
    {
        if (isGameOver) return 0;
        combo++;
        int multiplier = Mathf.Min(5, 1 + (combo - 1) / 3); // x2 at 4, x3 at 7, x4 at 10, x5 at 13
        int total = baseAmount * multiplier;
        score += total;

        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
            if (newHighScoreText != null) newHighScoreText.gameObject.SetActive(true);
        }

        UpdateUI();
        return total;
    }

    public void ResetCombo()
    {
        combo = 0;
        UpdateUI();
    }

    public void GainLife()
    {
        if (isGameOver) return;
        lives = Mathf.Min(maxLives, lives + 1);
        UpdateUI();
    }

    public void LoseLife()
    {
        if (isGameOver) return;
        lives--;
        UpdateUI();
        if (lives <= 0) TriggerGameOver();
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
        if (pausePanel != null) pausePanel.SetActive(isPaused);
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
                finalScoreText.text = "Final Score: " + score + "  |  Best: " + highScore;
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void SpawnPopup(string message, Vector3 worldPos, Color color)
    {
        if (mainCanvas == null || Camera.main == null) return;
        Vector3 screenPos = Camera.main.WorldToScreenPoint(worldPos);
        StartCoroutine(AnimatePopup(message, screenPos, color));
    }

    IEnumerator AnimatePopup(string message, Vector3 screenPos, Color color)
    {
        GameObject go = new GameObject("Popup");
        go.transform.SetParent(mainCanvas.transform, false);
        Text t = go.AddComponent<Text>();
        t.text = message;
        Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (f == null) f = Font.CreateDynamicFontFromOSFont("Arial", 32);
        t.font = f;
        t.fontSize = 32;
        t.fontStyle = FontStyle.Bold;
        t.alignment = TextAnchor.MiddleCenter;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.color = color;

        RectTransform r = go.GetComponent<RectTransform>();
        r.position = screenPos;
        r.sizeDelta = new Vector2(220, 50);

        float elapsed = 0f;
        float duration = 0.7f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            r.position += Vector3.up * 60f * Time.deltaTime;
            Color c = color;
            c.a = 1f - (elapsed / duration);
            t.color = c;
            yield return null;
        }
        Destroy(go);
    }

    void UpdateUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
        if (highScoreText != null) highScoreText.text = "Best: " + highScore;
        if (livesText != null) livesText.text = "Lives: " + lives;
        if (comboText != null)
        {
            int mult = Mathf.Min(5, 1 + Mathf.Max(0, combo - 1) / 3);
            comboText.text = combo >= 2 ? ("Combo: " + combo + (mult > 1 ? " (x" + mult + ")" : "")) : "";
        }
    }
}
