using UnityEngine;

public class BridgeSwitch : MonoBehaviour
{
    [SerializeField] private GameObject movableBridge;
    [SerializeField] private GameObject placedBridge;

    private bool hasSwitched = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasSwitched) return;

        if (other.gameObject == movableBridge)
        {
            SwitchBridge();
        }
    }

    void SwitchBridge()
    {
        hasSwitched = true;

        movableBridge.SetActive(false);
        placedBridge.SetActive(true);
    }
}