using UnityEngine;

public class BombCrystal : SpecialCrystal
{
    public override CrystalType Type => CrystalType.Red;

    public override void ActivateSpecialEffect(Vector2Int position, Board board)
    {
        // ”ничтожаем кристаллы в радиусе 1 клетки
        for (int x = position.x - 1; x <= position.x + 1; x++)
        {
            for (int y = position.y - 1; y <= position.y + 1; y++)
            {
                var crystal = board.GetCrystal(x, y);
                if (crystal != null)
                {
                    //crystal.Destroy();
                }
            }
        }
    }
}