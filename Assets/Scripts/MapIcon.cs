using UnityEngine;
using TMPro;

public class MapIcon : MonoBehaviour
{
    public GameManager gameManager;
    public GameObject objectToTrack;
    public float offsetX;
    public float offsetY = 90;
    public float offsetZ = 5;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public virtual void Start()
    {
        gameManager = GameManager.gameManager;
        transform.rotation = Quaternion.Euler(90, 0, 0);
    }

    // Update is called once per frame
    public virtual void Update()
    {
        if (objectToTrack != null)
        {
            transform.position = objectToTrack.transform.position + objectToTrack.transform.rotation * new Vector3(offsetX, offsetY, offsetZ);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
