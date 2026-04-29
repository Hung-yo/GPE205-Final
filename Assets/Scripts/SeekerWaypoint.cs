using UnityEngine;

public class SeekerWaypoint : MonoBehaviour
{
    // Register in Start so spawned tiles add themselves when instantiated
    void Start()
    {
        if (GameManager.gameManager == null) return;

        var list = new System.Collections.Generic.List<Transform>(GameManager.gameManager.seekerWaypoints ?? new Transform[0]);
        if (!list.Contains(transform))
        {
            list.Add(transform);
            GameManager.gameManager.seekerWaypoints = list.ToArray();
        }
    }
}
