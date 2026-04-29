using UnityEngine;

public class ScoutCamera : MonoBehaviour
{
    public GameManager gameManager;
    public Scout scout;
    public float offsetX;
    public float offsetY;
    public float offsetZ;
    public bool matchYawOnly = true;
    public float rotationSpeed = 80f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameManager.gameManager;
        transform.rotation = Quaternion.Euler(0, 0, 0);
    }

    // Update is called once per frame
    void Update()
    {
        if (scout != null)
        {
            // Always keep the camera on the scout's position
            transform.position = scout.transform.position + scout.transform.rotation * new Vector3(offsetX, offsetY, offsetZ);
            ControllerAI ci = scout.GetComponentInParent<ControllerAI>();
            if (ci == null)
                ci = scout.GetComponentInChildren<ControllerAI>();

            if (ci != null && ci.CurrentState == AIState.Flee && ci.target != null)
            {
                // If a seeker is seen/heard, turn the camera to face it
                Vector3 dirToTarget = ci.target.position - transform.position;
                if (dirToTarget.sqrMagnitude > 0.0001f)
                {
                    Quaternion targetRot = Quaternion.LookRotation(dirToTarget);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
                }
            }
            else
            {
                if (matchYawOnly)
                {
                    Vector3 e = transform.rotation.eulerAngles;
                    e.y = scout.transform.eulerAngles.y;
                    transform.rotation = Quaternion.Euler(e);
                }
                else
                {
                    transform.rotation = scout.transform.rotation;
                }
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
