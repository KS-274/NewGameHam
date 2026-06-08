
using UnityEngine;

public class BridgeStableStart : MonoBehaviour
{
    private Rigidbody2D rb;

    public bool isGrabbed = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (!isGrabbed)
        {
            rb.rotation = 0f;
            rb.angularVelocity = 0f;
        }
    }
}