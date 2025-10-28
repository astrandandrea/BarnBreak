using UnityEngine;
using UnityEngine.UI;

public class FarmerEdgeWarning : MonoBehaviour
{
    [Header("Refs")]
    public Transform player;   // Sheep
    public Transform farmer;   // Farmer
    public Image icon;         // UI-bilden (FarmerWarningIcon)

    [Header("Behavior")]
    public float showDistance = 18f;  // börja visa varningen
    public float dangerDistance = 9f; // närmare = starkare varning
    public Vector2 edgeOffset = new Vector2(60f, 0f); // hur långt från kanten

    [Header("Colors")]
    public Color farColor   = new Color(1f,1f,1f,0.6f);
    public Color nearColor  = new Color(1f,0.75f,0f,0.9f);
    public Color dangerColor= new Color(1f,0f,0f,1f);
    public float blinkSpeed = 6f;

    RectTransform rt;

    void Awake()
    {
        if (!icon) icon = GetComponentInChildren<Image>(true);
        rt = icon ? icon.rectTransform : null;
    }

    void LateUpdate()
    {
        if (!player || !farmer || icon == null || rt == null) return;

        float distX = Mathf.Abs(farmer.position.x - player.position.x);

        // visa endast inom räckhåll
        bool show = distX <= showDistance;
        icon.enabled = show;
        if (!show) return;

        // välj sida: höger kant om bonden är till höger om spelaren, annars vänster
        bool onRight = farmer.position.x > player.position.x;
        Vector2 anchor = onRight ? new Vector2(1f, 0.5f) : new Vector2(0f, 0.5f);
        rt.anchorMin = rt.anchorMax = anchor;

        float xOff = onRight ? -edgeOffset.x : edgeOffset.x;
        rt.anchoredPosition = new Vector2(xOff, edgeOffset.y);

        // färg + ev. blink baserat på avstånd (ingen koppling till din detect-logik)
        Color target = farColor;
        if (distX <= dangerDistance) target = nearColor;

        if (distX <= dangerDistance)
        {
            float a = 0.6f + 0.4f * Mathf.Abs(Mathf.Sin(Time.time * blinkSpeed));
            target.a = a;
        }

        icon.color = target;
    }
}
