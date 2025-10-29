using UnityEngine;

public class LevelSpawnPoint : MonoBehaviour
{
    public string spawnID; // t.ex. "From_Level1"

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 0.3f);
    }
}
