using UnityEngine;

public class TelekinesisDrag : MonoBehaviour
{
    [SerializeField] private LayerMask draggableLayer;
    [SerializeField] private float moveForce = 15f;

    private Rigidbody2D selectedObject;
    private Collider2D[] playerColliders;
    private Collider2D[] selectedObjectColliders;

    void Update()
    {
        // Right click pressed
        if (Input.GetMouseButtonDown(1))
        {
            TryGrabObject();
        }

        // Right click released
        if (Input.GetMouseButtonUp(1))
        {
            ReleaseObject();
        }
    }

    void FixedUpdate()
    {
        if (selectedObject != null)
        {
            Vector2 mousePosition =
                Camera.main.ScreenToWorldPoint(Input.mousePosition);

            Vector2 direction =
                mousePosition - selectedObject.position;

            selectedObject.linearVelocity = direction * moveForce;
        }
    }

    void TryGrabObject()
    {
        Vector2 mousePosition =
            Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Collider2D hit = Physics2D.OverlapPoint(
            mousePosition,
            draggableLayer
        );

        if (hit != null)
        {
            selectedObject = hit.GetComponent<Rigidbody2D>();

            if (selectedObject != null)
            {
                selectedObject.gravityScale = 0f;
                selectedObject.linearDamping = 10f;
                IgnoreHeldObjectCollisions(true);
            }
        }
    }

    void ReleaseObject()
    {
        if (selectedObject != null)
        {
            IgnoreHeldObjectCollisions(false);

            selectedObject.gravityScale = 1f;
            selectedObject.linearDamping = 0f;

            selectedObject = null;
            selectedObjectColliders = null;
        }
    }

    void IgnoreHeldObjectCollisions(bool shouldIgnore)
    {
        if (playerColliders == null || playerColliders.Length == 0)
        {
            playerColliders = GetComponents<Collider2D>();
        }

        if (selectedObjectColliders == null || selectedObjectColliders.Length == 0)
        {
            selectedObjectColliders = selectedObject.GetComponents<Collider2D>();
        }

        foreach (Collider2D playerCollider in playerColliders)
        {
            foreach (Collider2D objectCollider in selectedObjectColliders)
            {
                if (playerCollider != null && objectCollider != null)
                {
                    Physics2D.IgnoreCollision(playerCollider, objectCollider, shouldIgnore);
                }
            }
        }
    }
}
