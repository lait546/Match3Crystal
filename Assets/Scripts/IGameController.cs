using UnityEngine;

public interface IGameController
{
    bool IsSwapping { get; }
    bool CanSwap(Vector2Int pos1, Vector2Int pos2);
    void OnCrystalSelected(Vector2Int position);
}