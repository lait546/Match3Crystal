using UnityEngine;

public interface ICrystal
{
    CrystalType Type { get; }
    Transform Transform { get; }
    Vector2Int GridPosition { get; set; }

    void DestroyCrystal();
    void MoveToPosition(Vector3 position, float duration = 0);

    void SetHighlighted(bool isHighlighted);
    void SetSelected(bool isSelected);
    void ResetVisualState();
}