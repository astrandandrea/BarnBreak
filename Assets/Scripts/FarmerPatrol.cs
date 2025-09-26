using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class FarmerPatrol : MonoBehaviour
{
    [Header("Waypoints")]
    public Transform leftPoint;
    public Transform rightPoint;

    [Header("Movement")]
    public float speed = 1.5f;
    public bool startTowardsLeft = true;
    public float pauseAtEnds = 0f; // sek att stanna vid vändning (0 = ingen paus)

    [Header("References (children)")]
    public Transform body;   // <-- dra in Body här
    public Transform vision; // <-- dra in Vision här

    [Header("Vision settings")]
    public float visionWidth = 6f;
    public float visionHeight = 2.5f;
    public float visionOffset = 2.5f; // hur långt framför bonden

    Rigidbody2D rb;
    Transform currentTarget;
    int dir; // -1 = vänster, +1 = höger
    bool waiting;

    void Reset()
    {
        var r = GetComponent<Rigidbody2D>();
        r.bodyType = RigidbodyType2D.Kinematic;
        r.gravityScale = 0f;
        r.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (leftPoint == null || rightPoint == null)
            Debug.LogWarning("FarmerPatrol: Assign leftPoint & rightPoint in Inspector.");

        // Sätt start-riktning och mål
        dir = startTowardsLeft ? -1 : +1;
        currentTarget = startTowardsLeft ? leftPoint : rightPoint;

        SetupVision();
    }

    void Update()
    {
        Patrol();
        UpdateVisionPlacement();
        UpdateBodyFlip();
    }

    void Patrol()
    {
        if (waiting || leftPoint == null || rightPoint == null) return;

        Vector2 pos = rb.position;
        Vector2 target = new Vector2(currentTarget.position.x, pos.y);

        Vector2 step = Vector2.MoveTowards(pos, target, speed * Time.deltaTime);
        rb.MovePosition(step);

        // Vänd när vi når målet
        if (Mathf.Abs(step.x - target.x) < 0.02f)
        {
            if (currentTarget == leftPoint) { currentTarget = rightPoint; dir = +1; }
            else                            { currentTarget = leftPoint; dir = -1; }

            if (pauseAtEnds > 0f) StartCoroutine(Pause());
        }
    }

    IEnumerator Pause()
    {
        waiting = true;
        yield return new WaitForSeconds(pauseAtEnds);
        waiting = false;
    }

    void UpdateBodyFlip()
    {
        if (body == null) return;

        // Flippa ENDAST Body (inte rooten) så att Vision inte speglas!
        var s = body.localScale;
        s.x = Mathf.Abs(s.x) * (dir >= 0 ? 1f : -1f);
        body.localScale = s;
    }

    void SetupVision()
    {
        if (vision == null)
        {
            Debug.LogWarning("FarmerPatrol: Vision not set.");
            return;
        }

        var box = vision.GetComponent<BoxCollider2D>();
        if (box == null) box = vision.gameObject.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = new Vector2(visionWidth, visionHeight);
        box.offset = Vector2.zero;

        var sr = vision.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = new Color(1f, 1f, 0.6f, 0.25f);
            sr.sortingOrder = 50;
            vision.localScale = new Vector3(visionWidth, visionHeight, 1f);
        }
    }

    void UpdateVisionPlacement()
    {
        if (vision == null) return;

        // Håll root-scale på (1,1,1) – då speglas INTE barnens positioner.
        transform.localScale = Vector3.one;

        // Lägg synfältet FRAMFÖR bonden utifrån dir
        vision.localPosition = new Vector3(visionOffset * dir, 0f, 0f);
    }

    public void OnPlayerCaught()
    {
        // Ladda om scenen (byt till din fade om du vill)
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        // eller: ScreenFader.Instance.FadeAndLoad(SceneManager.GetActiveScene().name);
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        if (leftPoint != null && rightPoint != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(leftPoint.position, rightPoint.position);
        }
    }
#endif
}
