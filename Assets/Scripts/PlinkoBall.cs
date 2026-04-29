using UnityEngine;

public class PlinkoBall : MonoBehaviour
{
    public float gravityMultiplier = 2f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        // Give extra force to the plinko balls making them fall faster
        float downwardExtra = Mathf.Max(0f, gravityMultiplier - 1f);
        if (rb.linearVelocity.y < 0f && downwardExtra > 0f)
        {
            Vector3 extraAcceleration = Vector3.down * Mathf.Abs(Physics.gravity.y) * downwardExtra;
            rb.AddForce(extraAcceleration, ForceMode.Acceleration);
        }
    }
}
