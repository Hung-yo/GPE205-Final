using UnityEngine;

public class ScoutWaypoint : MonoBehaviour
{
    // Register in Start so spawned tiles add themselves when instantiated
    void Start()
    {
        if (GameManager.gameManager == null) return;

        var list = new System.Collections.Generic.List<Transform>(GameManager.gameManager.scoutWaypoints ?? new Transform[0]);
        if (!list.Contains(transform))
        {
            list.Add(transform);
            GameManager.gameManager.scoutWaypoints = list.ToArray();
        }
    }
}
