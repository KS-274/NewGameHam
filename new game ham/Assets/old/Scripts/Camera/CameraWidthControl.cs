using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(Camera))]
public class CameraWidthControl : MonoBehaviour
{
    [SerializeField] private float verticalSize = 5f;
    [SerializeField] private float widthMultiplier = 1.4f;
    [SerializeField] private bool useLetterbox = true;

    private Camera cameraComponent;

    private void OnEnable()
    {
        ApplySize();
    }

    private void OnValidate()
    {
        verticalSize = Mathf.Max(0.01f, verticalSize);
        widthMultiplier = Mathf.Max(0.01f, widthMultiplier);
        ApplySize();
    }

    private void Update()
    {
        ApplySize();
    }

    private void ApplySize()
    {
        if (cameraComponent == null)
        {
            cameraComponent = GetComponent<Camera>();
        }

        cameraComponent.orthographic = true;
        cameraComponent.orthographicSize = verticalSize;
        cameraComponent.ResetAspect();

        if (useLetterbox)
        {
            float viewportHeight = 1f / widthMultiplier;
            cameraComponent.rect = new Rect(0f, (1f - viewportHeight) * 0.5f, 1f, viewportHeight);
        }
        else
        {
            cameraComponent.rect = new Rect(0f, 0f, 1f, 1f);
        }
    }
}
