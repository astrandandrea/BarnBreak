using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelExit : MonoBehaviour
{
    [Header("Next Scene")]
    public string nextSceneName = "Level_2";

    [Header("Door ID")]
    public string exitID; // t.ex. "From_Level1"


    [Header("Input")]
    public KeyCode enterKey1 = KeyCode.W;
    public KeyCode enterKey2 = KeyCode.UpArrow;

    [Header("UI Prompt (optional)")]
    public GameObject prompt;

    [Header("Fade")]
    [Range(0.05f, 5f)] public float fadeDuration = 0.6f;
    public AnimationCurve fadeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    bool playerInTrigger;

    // --- Persistenta grejer ---
    static CanvasGroup s_Fader;
    static bool s_IsFading;
    static FaderHost s_Host;              // <- Håller coroutines över scenbyten

    // Tom komponent bara för att få StartCoroutine på ett persistent objekt
    private class FaderHost : MonoBehaviour { }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.GetComponent<SheepPlayerController>() != null)
        {
            playerInTrigger = true;
            if (prompt) prompt.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.GetComponent<SheepPlayerController>() != null)
        {
            playerInTrigger = false;
            if (prompt) prompt.SetActive(false);
        }
    }

    void Update()
    {
        if (!playerInTrigger) return;

        if (Input.GetKeyDown(enterKey1) || Input.GetKeyDown(enterKey2))
        {
            if (!string.IsNullOrEmpty(nextSceneName))
            {
                if (prompt) prompt.SetActive(false);
                EnsureFaderExists();
                    if (!s_IsFading)
                    {
                        // 🔹 Spara vilken dörr man gick igenom
                        PlayerPrefs.SetString("LastExitID", exitID);
                        PlayerPrefs.Save();

                        s_Host.StartCoroutine(FadeAndLoad(nextSceneName));
                    }
            }
            else
            {
                Debug.LogWarning("LevelExit: nextSceneName är tomt – fyll i scen-namnet i Inspector.");
            }
        }
    }

    IEnumerator FadeAndLoad(string sceneName)
    {
        s_IsFading = true;

        // Fade till svart
        yield return FadeTo(1f);

        // Ladda scen asynkront
        var op = SceneManager.LoadSceneAsync(sceneName);
        while (!op.isDone) yield return null;

        // Vänta en frame för att nya scenens UI/layout ska hinna initieras
        yield return null;

        // Fade från svart
        yield return FadeTo(0f);

        s_IsFading = false;
    }

    IEnumerator FadeTo(float target)
    {
        float start = s_Fader.alpha;
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / fadeDuration);
            s_Fader.alpha = Mathf.Lerp(start, target, fadeCurve.Evaluate(p));
            yield return null;
        }
        s_Fader.alpha = target;
    }

    void EnsureFaderExists()
    {
        if (s_Fader != null && s_Host != null) return;

        // Root som överlever scenbyten
        var root = new GameObject("AutoScreenFader");
        DontDestroyOnLoad(root);

        // Host för coroutines (måste vara en MonoBehaviour)
        s_Host = root.AddComponent<FaderHost>();

        // Canvas
        var canvasGO = new GameObject("Canvas", typeof(Canvas));
        canvasGO.transform.SetParent(root.transform, false);
        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 9999;

        // Svart overlay
        var imgGO = new GameObject("Black", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
        imgGO.transform.SetParent(canvasGO.transform, false);

        var rt = imgGO.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        var img = imgGO.GetComponent<Image>();
        img.color = Color.black;
        img.raycastTarget = true; // blockera klick under fade

        s_Fader = imgGO.GetComponent<CanvasGroup>();
        s_Fader.alpha = 0f;
        s_Fader.interactable = false;
        s_Fader.blocksRaycasts = true;
    }
}
