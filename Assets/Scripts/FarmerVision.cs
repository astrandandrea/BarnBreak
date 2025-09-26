using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class FarmerVision : MonoBehaviour
{
    FarmerPatrol farmer;

    void Awake()
    {
        farmer = GetComponentInParent<FarmerPatrol>();
        var box = GetComponent<BoxCollider2D>();
        box.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            farmer?.OnPlayerCaught();
    }
}
