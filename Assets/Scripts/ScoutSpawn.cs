using UnityEngine;

public class ScoutSpawn : MonoBehaviour
{
    public GameManager gameManager;
    public int scoutID;
    // Register in Awake so spawned tiles add themselves immediately when instantiated

    void Start()
    {
        gameManager = GameManager.gameManager;
        if (GameManager.gameManager != null)
        {
            if (scoutID == 1)
                GameManager.gameManager.scoutOneSpawnPoints.Add(this);
            else if (scoutID == 2)
                GameManager.gameManager.scoutTwoSpawnPoints.Add(this);
            else
                GameManager.gameManager.scoutThreeSpawnPoints.Add(this);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
