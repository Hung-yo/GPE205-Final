using Unity.VisualScripting;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    GameManager gameManager;
    Player player;
    public float offsetX;
    public float offsetY;
    public float offsetZ;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameManager.gameManager;
        player = gameManager.player;
        transform.rotation = player.transform.rotation;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = player.transform.position + player.transform.rotation * new Vector3(offsetX, offsetY, offsetZ);
    }
}
