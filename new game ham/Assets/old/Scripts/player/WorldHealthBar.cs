using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class WorldHealthBar : MonoBehaviour
{
    [SerializeField] private PlayerHealth health;
    [SerializeField] private Canvas canvas;
    [SerializeField] private RectTransform barRoot;
    [SerializeField] private Image background;
    [SerializeField] private Image fill;
    [SerializeField] private Vector2 screenOffset = new Vector2(24f, -24f);
    [SerializeField] private Vector2 size = new Vector2(220f, 22f);
    [SerializeField] private Color backgroundColor = new Color(0.15f, 0.02f, 0.02f, 1f);
    [SerializeField] private Color fillColor = new Color(0.1f, 0.9f, 0.25f, 1f);

    private void Reset()
    {
        health = GetComponent<PlayerHealth>();
        EnsureBarObjects();
        UpdateVisuals();
    }

    private void OnEnable()
    {
        if (health == null)
        {
            health = GetComponent<PlayerHealth>();
        }

        EnsureBarObjects();
        Subscribe();
        UpdateVisuals();
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void OnValidate()
    {
        size.x = Mathf.Max(0.01f, size.x);
        size.y = Mathf.Max(0.01f, size.y);

        if (health == null)
        {
            health = GetComponent<PlayerHealth>();
        }

        UpdateVisuals();
    }

    private void Subscribe()
    {
        if (health != null)
        {
            health.HealthChanged -= OnHealthChanged;
            health.HealthChanged += OnHealthChanged;
        }
    }

    private void Unsubscribe()
    {
        if (health != null)
        {
            health.HealthChanged -= OnHealthChanged;
        }
    }

    private void OnHealthChanged(int currentHealth, int maxHealth)
    {
        UpdateVisuals();
    }

    private void EnsureBarObjects()
    {
        if (canvas == null)
        {
            Transform existingCanvas = transform.Find("Health Canvas");
            if (existingCanvas != null)
            {
                canvas = existingCanvas.GetComponent<Canvas>();
            }

            if (canvas == null)
            {
                GameObject canvasObject = CreateChild("Health Canvas", transform);
                canvas = canvasObject.AddComponent<Canvas>();
                canvasObject.AddComponent<CanvasScaler>();
                canvasObject.AddComponent<GraphicRaycaster>();
            }
        }

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        if (barRoot == null)
        {
            Transform existingRoot = canvas.transform.Find("Health Bar");
            barRoot = existingRoot != null
                ? existingRoot.GetComponent<RectTransform>()
                : CreateChild("Health Bar", canvas.transform).AddComponent<RectTransform>();
        }

        if (background == null)
        {
            Transform existingBackground = barRoot.Find("Background");
            background = existingBackground != null
                ? existingBackground.GetComponent<Image>()
                : CreateChild("Background", barRoot).AddComponent<Image>();
        }

        if (fill == null)
        {
            Transform existingFill = barRoot.Find("Fill");
            fill = existingFill != null
                ? existingFill.GetComponent<Image>()
                : CreateChild("Fill", barRoot).AddComponent<Image>();
        }
    }

    private GameObject CreateChild(string childName, Transform parent)
    {
        GameObject child = new GameObject(childName);
        child.transform.SetParent(parent, false);
        return child;
    }

    private void UpdateVisuals()
    {
        if (barRoot == null || background == null || fill == null)
        {
            return;
        }

        float percent = health != null ? health.HealthPercent : 1f;
        float fillWidth = size.x * percent;

        barRoot.anchorMin = new Vector2(0f, 1f);
        barRoot.anchorMax = new Vector2(0f, 1f);
        barRoot.pivot = new Vector2(0f, 1f);
        barRoot.anchoredPosition = screenOffset;
        barRoot.sizeDelta = size;
        barRoot.localRotation = Quaternion.identity;
        barRoot.localScale = Vector3.one;

        background.color = backgroundColor;
        background.rectTransform.anchorMin = Vector2.zero;
        background.rectTransform.anchorMax = Vector2.one;
        background.rectTransform.offsetMin = Vector2.zero;
        background.rectTransform.offsetMax = Vector2.zero;

        fill.color = fillColor;
        fill.rectTransform.anchorMin = new Vector2(0f, 0f);
        fill.rectTransform.anchorMax = new Vector2(0f, 1f);
        fill.rectTransform.pivot = new Vector2(0f, 0.5f);
        fill.rectTransform.anchoredPosition = Vector2.zero;
        fill.rectTransform.sizeDelta = new Vector2(Mathf.Max(0f, fillWidth), 0f);
    }
}
