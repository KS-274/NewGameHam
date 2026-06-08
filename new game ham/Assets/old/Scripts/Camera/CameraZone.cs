using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class CameraZone : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    [SerializeField] private string playerTag = "Player";

    public Camera TargetCamera => targetCamera;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnValidate()
    {
        Collider2D zoneCollider = GetComponent<Collider2D>();
        if (zoneCollider != null)
        {
            zoneCollider.isTrigger = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            CameraGridManager.SwitchTo(targetCamera);
        }
    }
}
