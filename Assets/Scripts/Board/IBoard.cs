using UnityEngine;

public interface IBoard
{
    int Width { get; }
    int Height { get; }
    ICrystal GetCrystal(int x, int y);
    void SwapCrystals(Vector2Int pos1, Vector2Int pos2);
    bool CheckMatches();
    void RemoveMatches();
    void FillEmptyCells();
}