using UnityEngine;

[ExecuteAlways]
public class EnemyWorldHealthBar : MonoBehaviour
{
    [SerializeField] private EnemyHealth health;
    [SerializeField] private Transform barRoot;
    [SerializeField] private SpriteRenderer background;
    [SerializeField] private SpriteRenderer fill;
    [SerializeField] private Vector3 localOffset = new Vector3(0f, 0.75f, 0f);
    [SerializeField] private Vector2 size = new Vector2(1.1f, 0.12f);
    [SerializeField] private Color backgroundColor = new Color(0.18f, 0.02f, 0.02f, 1f);
    [SerializeField] private Color fillColor = new Color(0.9f, 0.15f, 0.1f, 1f);

    private static Sprite whiteSprite;

    private void Reset()
    {
        health = GetComponent<EnemyHealth>();
        EnsureBarObjects();
        UpdateVisuals();
    }

    private void OnEnable()
    {
        if (health == null)
        {
            health = GetComponent<EnemyHealth>();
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
            health = GetComponent<EnemyHealth>();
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
        if (barRoot == null)
        {
            Transform existingRoot = transform.Find("Enemy Health Bar");
            barRoot = existingRoot != null ? existingRoot : CreateChild("Enemy Health Bar", transform).transform;
        }

        if (background == null)
        {
            Transform existingBackground = barRoot.Find("Background");
            background = existingBackground != null
                ? existingBackground.GetComponent<SpriteRenderer>()
                : CreateChild("Background", barRoot).AddComponent<SpriteRenderer>();
        }

        if (fill == null)
        {
            Transform existingFill = barRoot.Find("Fill");
            fill = existingFill != null
                ? existingFill.GetComponent<SpriteRenderer>()
                : CreateChild("Fill", barRoot).AddComponent<SpriteRenderer>();
        }

        Sprite sprite = GetWhiteSprite();
        background.sprite = sprite;
        fill.sprite = sprite;
        background.sortingOrder = 20;
        fill.sortingOrder = 21;
    }

    private GameObject CreateChild(string childName, Transform parent)
    {
        GameObject child = new GameObject(childName);
        child.transform.SetParent(parent, false);
        return child;
    }

    private static Sprite GetWhiteSprite()
    {
        if (whiteSprite != null)
        {
            return whiteSprite;
        }

        Texture2D texture = Texture2D.whiteTexture;
        whiteSprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        whiteSprite.name = "Generated Enemy Health Bar Sprite";
        return whiteSprite;
    }

    private void UpdateVisuals()
    {
        if (barRoot == null || background == null || fill == null)
        {
            return;
        }

        float percent = health != null ? health.HealthPercent : 1f;
        float fillWidth = size.x * percent;

        barRoot.localPosition = localOffset;
        barRoot.localRotation = Quaternion.identity;
        barRoot.localScale = Vector3.one;

        background.color = backgroundColor;
        background.transform.localPosition = Vector3.zero;
        background.transform.localRotation = Quaternion.identity;
        background.transform.localScale = new Vector3(size.x, size.y, 1f);

        fill.color = fillColor;
        fill.transform.localPosition = new Vector3((-size.x + fillWidth) * 0.5f, 0f, -0.01f);
        fill.transform.localRotation = Quaternion.identity;
        fill.transform.localScale = new Vector3(Mathf.Max(0.001f, fillWidth), size.y, 1f);
    }
}
