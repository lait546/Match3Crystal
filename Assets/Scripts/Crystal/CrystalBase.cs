using System.Collections;
using UnityEngine;

public abstract class CrystalBase : MonoBehaviour, ICrystal
{
    public abstract CrystalType Type { get; }
    public Transform Transform => transform;
    public Vector2Int GridPosition { get; set; }

    [Header("Visual Settings")]
    [SerializeField] protected Color normalColor = Color.white;
    [SerializeField] protected Color highlightedColor = new Color(1.2f, 1.2f, 1.2f);
    [SerializeField] protected Color selectedColor = Color.yellow;
    [SerializeField] protected float highlightIntensity = 1.2f;

    protected SpriteRenderer spriteRenderer;
    protected bool isHighlighted = false;
    protected bool isSelected = false;
    private bool isDestroyed = false;

    private Vector3 targetPosition;
    private Coroutine moveCoroutine;

    public virtual void DestroyCrystal()
    {
        if (isDestroyed) return;
        isDestroyed = true;

        StartCoroutine(DestroyAnimation());
    }

    private IEnumerator DestroyAnimation()
    {
        float duration = 0.2f;
        float elapsed = 0f;
        Vector3 startScale = transform.localScale;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
            yield return null;
        }

        gameObject.SetActive(false);
    }

    public bool IsDestroyed()
    {
        return isDestroyed || !gameObject.activeSelf;
    }

    public virtual void MoveToPosition(Vector3 position, float duration = 0)
    {
        if (isDestroyed || !gameObject.activeSelf) return;

        targetPosition = position;

        if (duration <= 0)
        {
            if (gameObject.activeSelf)
                transform.position = position;
        }
        else
        {
            if (moveCoroutine != null && gameObject.activeSelf)
                StopCoroutine(moveCoroutine);

            if (gameObject.activeSelf)
                moveCoroutine = StartCoroutine(MoveCoroutine(position, duration));
        }
    }

    private IEnumerator MoveCoroutine(Vector3 position, float duration)
    {
        if (isDestroyed || !gameObject.activeSelf) yield break;

        Vector3 startPosition = transform.position;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (isDestroyed || !gameObject.activeSelf) yield break;

            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.position = Vector3.Lerp(startPosition, position, t);
            yield return null;
        }

        if (gameObject.activeSelf)
            transform.position = position;

        moveCoroutine = null;
    }

    protected virtual void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
    }

    public virtual void Initialize(int x, int y)
    {
        GridPosition = new Vector2Int(x, y);
        targetPosition = new Vector3(x, y, 0);
        transform.position = targetPosition;
        ResetVisualState();
    }

    public virtual void SetHighlighted(bool isHighlighted)
    {
        this.isHighlighted = isHighlighted;
        UpdateVisualState();
    }

    public virtual void SetSelected(bool isSelected)
    {
        this.isSelected = isSelected;
        UpdateVisualState();
    }

    public virtual void ResetVisualState()
    {
        isHighlighted = false;
        isSelected = false;
        UpdateVisualState();
    }

    protected virtual void UpdateVisualState()
    {
        if (spriteRenderer == null) return;

        if (isSelected)
        {
            spriteRenderer.color = selectedColor;
            
            transform.localScale = Vector3.one * 1.1f;
        }
        else if (isHighlighted)
        {
            spriteRenderer.color = highlightedColor;
            transform.localScale = Vector3.one * 1.05f;
        }
        else
        {
            spriteRenderer.color = normalColor;
            transform.localScale = Vector3.one;
        }
    }

    protected virtual void OnMouseEnter()
    {
        if (!isSelected)
        {
            SetHighlighted(true);
        }
    }

    protected virtual void OnMouseExit()
    {
        if (!isSelected)
        {
            SetHighlighted(false);
        }
    }
}