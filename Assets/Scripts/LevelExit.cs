using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelExit : MonoBehaviour
{
    [Header("Next Scene")]
    public string nextSceneName = "Level_2";

    [Header("Door ID")]
    public string exitID; // e.g. "From_Level2"

    [Header("Input")]
    public KeyCode enterKey1 = KeyCode.W;
    public KeyCode enterKey2 = KeyCode.UpArrow;

    [Header("UI Prompt (optional)")]
    public GameObject prompt;

    [Header("Fade")]
    [Range(0.05f, 5f)] public float fadeDuration = 0.6f;
    public AnimationCurve fadeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private bool playerInTrigger;

    // ---- Persistent (static) helpers ----
    private static CanvasGroup s_Fader;
    private static bool s_IsFading;
    private static FaderHost s_Host;   // runs coroutines across scene loads
    private class FaderHost : MonoBehaviour { } // empty on purpose

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.GetComponent<SheepPlayerController>() != null)
        {
            playerInTrigger = true;
            if (prompt) prompt.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.GetComponent<SheepPlayerController>() != null)
        {
            playerInTrigger = false;
            if (prompt) prompt.SetActive(false);
        }
    }

    private void Update()
    {
        if (!playerInTrigger) return;

        if (Input.GetKeyDown(enterKey1) || Input.GetKeyDown(enterKey2))
        {
            if (string.IsNullOrEmpty(nextSceneName))
            {
                Debug.LogWarning("LevelExit: 'nextSceneName' is empty. Set it in the Inspector.");
                return;
            }

            if (prompt) prompt.SetActive(false);

            EnsureFaderExists();                 // ensure fader + host exist
            if (s_IsFading || s_Host == null) return;

            // Remember which exit was used (for spawn logic in the next scene)
            PlayerPrefs.SetString("LastExitID", exitID);
            PlayerPrefs.Save();

            Debug.Log($"LevelExit: starting transition to '{nextSceneName}' via exitID '{exitID}'.");
            s_Host.StartCoroutine(FadeAndLoad(nextSceneName));
        }
    }

    private static IEnumerator FadeAndLoad(string sceneName)
    {
        EnsureFaderExists();
        s_IsFading = true;

        // Fade to black
        yield return FadeTo(1f);

        // Load the next scene
        Debug.Log($"LevelExit: loading scene '{sceneName}'...");
        AsyncOperation op = null;
        try
        {
            op = SceneManager.LoadSceneAsync(sceneName);
        }
        catch (System.SystemException e)
        {
            Debug.LogError($"LevelExit: LoadSceneAsync exception for '{sceneName}'. {e}");
        }

        if (op != null)
        {
            while (!op.isDone) yield return null;
        }

        // Give the new scene one frame to initialize UI/layout
        yield return null;

        // Failsafe: even if other scripts are erroring, force the fade-in
        yield return FadeTo(0f);

        s_IsFading = false;
        Debug.Log("LevelExit: transition complete.");
    }

    private static IEnumerator FadeTo(float target)
    {
        EnsureFaderExists();
        if (s_Fader == null) yield break; // final guard

        float start = s_Fader.alpha;
        float t = 0f;

        while (t < fadeDurationStatic)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / fadeDurationStatic);
            s_Fader.alpha = Mathf.Lerp(start, target, fadeCurveStatic.Evaluate(p));

            // Don’t block clicks when invisible
            s_Fader.blocksRaycasts = s_Fader.alpha > 0.001f;
            yield return null;
        }

        s_Fader.alpha = target;
        s_Fader.blocksRaycasts = s_Fader.alpha > 0.001f;
    }

    // Mirror instance-configured fade settings into static fields used by static coroutines.
    private static float fadeDurationStatic = 0.6f;
    private static AnimationCurve fadeCurveStatic = AnimationCurve.EaseInOut(0, 0, 1, 1);

    /// <summary>
    /// Creates (once) the persistent fader canvas + coroutine host, and syncs fade settings.
    /// Can be called safely multiple times.
    /// </summary>
    private static void EnsureFaderExists()
    {
        if (s_Fader != null && s_Host != null) return;

        GameObject root;

        if (s_Host == null || s_Host.gameObject == null)
        {
            root = new GameObject("AutoScreenFader");
            Object.DontDestroyOnLoad(root);
            s_Host = root.AddComponent<FaderHost>();
        }
        else
        {
            root = s_Host.gameObject;
        }

        if (s_Fader == null)
        {
            // Canvas
            var canvasGO = new GameObject("Canvas", typeof(Canvas));
            canvasGO.transform.SetParent(root.transform, false);
            var canvas = canvasGO.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 9999;

            // Fullscreen black with CanvasGroup
            var imgGO = new GameObject("Black", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            imgGO.transform.SetParent(canvasGO.transform, false);

            var rt = imgGO.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            var img = imgGO.GetComponent<Image>();
            img.color = Color.black;
            img.raycastTarget = true;

            s_Fader = imgGO.GetComponent<CanvasGroup>();
            s_Fader.alpha = 0f;
            s_Fader.interactable = false;
            s_Fader.blocksRaycasts = false;
        }

        // Sync latest settings from any LevelExit in the scene
        var anyExit = Object.FindObjectOfType<LevelExit>();
        if (anyExit != null)
        {
            fadeDurationStatic = Mathf.Max(0.01f, anyExit.fadeDuration);
            fadeCurveStatic = anyExit.fadeCurve != null
                ? new AnimationCurve(anyExit.fadeCurve.keys)
                : AnimationCurve.EaseInOut(0, 0, 1, 1);
        }
    }
}
