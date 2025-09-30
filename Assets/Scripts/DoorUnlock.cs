using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine;

public class DoorUnlock : MonoBehaviour
{
    [Header("References")]
    public GameObject closedDoor;   // dörren som syns först
    public SpriteRenderer openDoor; // sprite som ska bli synlig när låset tas bort

    public Sprite openDoorSprite;   // bilden på den öppna dörren (nyDoorOpen.png)

    private bool unlocked = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (unlocked) return;

        // Kolla om spelaren nuddar låset
        if (other.GetComponent<SheepPlayerController>() != null)
        {
            UnlockDoor();
        }
    }

    void UnlockDoor()
    {
        unlocked = true;

        // Dölj låset
        gameObject.SetActive(false);

        // Byt sprite på dörren
        if (openDoor != null && openDoorSprite != null)
        {
            openDoor.sprite = openDoorSprite;
        }

        // Dölj stängda dörr-objektet (om du har den som separat bild)
        if (closedDoor != null)
        {
            closedDoor.SetActive(false);
        }
    }
}

