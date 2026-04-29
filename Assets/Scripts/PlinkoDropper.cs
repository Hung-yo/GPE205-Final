using UnityEngine;

public class PlinkoDropper : MonoBehaviour
{
    // Z bounds: default from your note
    public GameObject plinkoBallPrefab;
    public float maxZ = -1476f;
    public float minZ = -2313f;
    public float speed = 50f;
    public Vector3 spawnOffset = Vector3.zero;

    int direction = 1;

    void Start()
    {
        Vector3 p = transform.position;
        p.z = Mathf.Clamp(p.z, minZ, maxZ);
        transform.position = p;
        direction = (transform.position.z >= maxZ) ? -1 : 1;
    }

    void Update()
    {
        // Move the dropper back and forth between set coords
        Vector3 pos = transform.position;
        pos.z += direction * speed * Time.deltaTime;

        if (pos.z > maxZ)
        {
            pos.z = maxZ;
            direction = -1;
        }
        else if (pos.z < minZ)
        {
            pos.z = minZ;
            direction = 1;
        }

        transform.position = pos;

        // Spawn a plinko ball when the player presses spacebar
        if (Input.GetKeyDown(KeyCode.Space) && plinkoBallPrefab != null)
        {
            Instantiate(plinkoBallPrefab, transform.position + spawnOffset, Quaternion.identity);
        }
    }
}
