using UnityEngine;

public class CameraGridManager : MonoBehaviour
{
    private static Camera activeCamera;

    public static void SwitchTo(Camera nextCamera)
    {
        if (nextCamera == null || nextCamera == activeCamera)
        {
            return;
        }

        CameraZone[] zones = FindObjectsByType<CameraZone>(FindObjectsSortMode.None);
        foreach (CameraZone zone in zones)
        {
            Camera zoneCamera = zone.TargetCamera;
            if (zoneCamera != null)
            {
                zoneCamera.enabled = zoneCamera == nextCamera;
            }
        }

        activeCamera = nextCamera;
    }
}
