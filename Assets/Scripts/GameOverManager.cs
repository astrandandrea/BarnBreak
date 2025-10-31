using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance { get; private set; }

    [Header("You Lose visuals")]
    [Tooltip("Sprite to display on the Game Over screen.")]
    public Sprite loseSprite;

    [Tooltip("Optional: assign a font to avoid built-in font warnings.")]
    public Font uiFont; // <- drag any .ttf here (or leave empty to auto-use LegacyRuntime.ttf)

    [Tooltip("Fade duration (seconds).")]
    public float fadeDuration = 0.6f;

    private GameObject uiRoot;
    private Image loseImage;
    private Transform pendingRespawn;
    private GameObject pendingPlayer;
    private bool shown;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        BuildUI();
    }

    public static void LoseAt(Transform respawnPoint, GameObject playerGO)
    {
        if (Instance == null)
        {
            var go = new GameObject("GameOverManager");
            Instance = go.AddComponent<GameOverManager>();
        }
        Instance.InternalLose(respawnPoint, playerGO);
    }

    void InternalLose(Transform respawnPoint, GameObject playerGO)
    {
        // Example: skip Level_1 if you never lose there
        // if (SceneManager.GetActiveScene().name == "Level_1") return;

        if (shown) return;
        shown = true;
        pendingRespawn = respawnPoint;
        pendingPlayer  = playerGO;

        StartCoroutine(FadeSequence());
    }

    IEnumerator FadeSequence()
    {
        EnsureFaderExists();
        yield return FadeTo(1f); // fade to black

        Time.timeScale = 0f;
        uiRoot.SetActive(true);

        yield return FadeTo(0f); // fade back in with the image visible
    }

    public void Retry()
    {
        StartCoroutine(RetrySequence());
    }

    IEnumerator RetrySequence()
    {
        EnsureFaderExists();
        yield return FadeTo(1f); // fade to black

        uiRoot.SetActive(false);
        shown = false;
        Time.timeScale = 1f;

        if (pendingRespawn && pendingPlayer)
        {
            pendingPlayer.transform.position = pendingRespawn.position;
            var rb = pendingPlayer.GetComponent<Rigidbody2D>();
            if (rb != null) rb.velocity = Vector2.zero;
        }

        yield return FadeTo(0f); // fade back in
    }

    // -------- Fade helpers (reuse LevelExit-style overlay) --------
    static CanvasGroup s_Fader;
    static bool s_HasFader;

    void EnsureFaderExists()
    {
        if (s_HasFader && s_Fader != null) return;

        var existing = GameObject.Find("AutoScreenFader");
        if (existing)
        {
            s_Fader = existing.GetComponentInChildren<CanvasGroup>();
            s_HasFader = s_Fader != null;
            if (s_HasFader) return;
        }

        var root = new GameObject("AutoScreenFader");
        DontDestroyOnLoad(root);

        var canvas = new GameObject("Canvas", typeof(Canvas));
        canvas.transform.SetParent(root.transform, false);
        var c = canvas.GetComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = 9999;

        var imgGO = new GameObject("Black", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
        imgGO.transform.SetParent(canvas.transform, false);

        var rt = imgGO.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;

        var img = imgGO.GetComponent<Image>();
        img.color = Color.black;

        s_Fader = imgGO.GetComponent<CanvasGroup>();
        s_Fader.alpha = 0f;
        s_HasFader = true;
    }

    IEnumerator FadeTo(float target)
    {
        if (s_Fader == null) yield break;
        float start = s_Fader.alpha;
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / fadeDuration);
            s_Fader.alpha = Mathf.Lerp(start, target, p);
            yield return null;
        }
        s_Fader.alpha = target;
    }

    // ---------------- UI creation ----------------
    void BuildUI()
    {
        uiRoot = new GameObject("GameOverUI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        DontDestroyOnLoad(uiRoot);
        var canvas = uiRoot.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = uiRoot.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;

        // Dim background
        var bg = new GameObject("BG", typeof(Image));
        bg.transform.SetParent(uiRoot.transform, false);
        var bgImg = bg.GetComponent<Image>();
        bgImg.color = new Color(0, 0, 0, 0.75f);
        var bgRt = bg.GetComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero; bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = Vector2.zero; bgRt.offsetMax = Vector2.zero;

        // Lose image
        var imgGO = new GameObject("LoseImage", typeof(Image));
        imgGO.transform.SetParent(uiRoot.transform, false);
        loseImage = imgGO.GetComponent<Image>();
        if (loseSprite) loseImage.sprite = loseSprite;
        loseImage.preserveAspect = true;
        var irt = imgGO.GetComponent<RectTransform>();
        irt.anchorMin = new Vector2(0.5f, 0.6f);
        irt.anchorMax = new Vector2(0.5f, 0.6f);
        irt.sizeDelta = new Vector2(600, 300);
        irt.anchoredPosition = Vector2.zero;

        // Play Again button
        var btnGO = new GameObject("RetryButton", typeof(Image), typeof(Button));
        btnGO.transform.SetParent(uiRoot.transform, false);
        var btnImg = btnGO.GetComponent<Image>(); btnImg.color = new Color(1f, 1f, 1f, 0.9f);
        var brt = btnGO.GetComponent<RectTransform>();
        brt.anchorMin = new Vector2(0.5f, 0.3f);
        brt.anchorMax = new Vector2(0.5f, 0.3f);
        brt.sizeDelta = new Vector2(260, 70);
        brt.anchoredPosition = Vector2.zero;

        // Button text
        var btnTextGO = new GameObject("Text", typeof(Text));
        btnTextGO.transform.SetParent(btnGO.transform, false);
        var btxt = btnTextGO.GetComponent<Text>();
        btxt.text = "Play Again";
        btxt.font = ResolveFont();          // << use assigned font or LegacyRuntime.ttf
        btxt.fontSize = 32;
        btxt.color = Color.black;
        btxt.alignment = TextAnchor.MiddleCenter;
        var btr = btnTextGO.GetComponent<RectTransform>();
        btr.anchorMin = Vector2.zero; btr.anchorMax = Vector2.one;
        btr.offsetMin = Vector2.zero; btr.offsetMax = Vector2.zero;

        btnGO.GetComponent<Button>().onClick.AddListener(Retry);

        // Title text
        var labelGO = new GameObject("Label", typeof(Text));
        labelGO.transform.SetParent(uiRoot.transform, false);
        var txt = labelGO.GetComponent<Text>();
        txt.text = "You Lose";
        txt.alignment = TextAnchor.MiddleCenter;
        txt.font = ResolveFont();           // << use assigned font or LegacyRuntime.ttf
        txt.fontSize = 64;
        txt.color = Color.white;
        var lrt = labelGO.GetComponent<RectTransform>();
        lrt.anchorMin = new Vector2(0.5f, 0.75f);
        lrt.anchorMax = new Vector2(0.5f, 0.75f);
        lrt.sizeDelta = new Vector2(600, 120);
        lrt.anchoredPosition = Vector2.zero;

        uiRoot.SetActive(false);
    }

    Font ResolveFont()
    {
        if (uiFont != null) return uiFont;

        // Prefer the new built-in runtime font Unity ships
        Font f = null;
        try { f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); } catch { }

        // Final fallback (older Unity versions may still have Arial)
        if (f == null)
        {
            try { f = Resources.GetBuiltinResource<Font>("Arial.ttf"); } catch { }
        }

        return f;
    }
}
