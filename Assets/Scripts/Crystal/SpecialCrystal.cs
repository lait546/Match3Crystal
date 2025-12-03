using UnityEngine;

public abstract class SpecialCrystal : CrystalBase
{
    public abstract void ActivateSpecialEffect(Vector2Int position, Board board);
}
