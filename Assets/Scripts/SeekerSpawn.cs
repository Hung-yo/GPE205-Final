using UnityEngine;

public class SeekerSpawn : MonoBehaviour
{
    public GameManager gameManager;
    // Register in Awake so spawned tiles add themselves immediately when instantiated
    
    void Start()
    {
        gameManager = GameManager.gameManager;
        if (GameManager.gameManager != null)
            GameManager.gameManager.seekerSpawnPoints.Add(this);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
