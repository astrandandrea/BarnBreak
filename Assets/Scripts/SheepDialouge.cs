using UnityEngine;
using TMPro;

public class SheepDialogue : MonoBehaviour
{
    [SerializeField] private string message = "Baa-ware of the farmer!";
    [SerializeField] private float showTime = 3f;

    private TextMeshProUGUI textUI;

    void Start()
    {
        // Hitta TextMeshPro i barnen
        textUI = GetComponentInChildren<TextMeshProUGUI>();
        if (textUI != null) textUI.text = "";
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            StartCoroutine(ShowMessage());
    }

    System.Collections.IEnumerator ShowMessage()
    {
        if (textUI == null) yield break;
        textUI.text = message;
        yield return new WaitForSeconds(showTime);
        textUI.text = "";
    }
}
