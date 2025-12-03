using System.Collections.Generic;
using UnityEngine;

public struct Match
{
    public List<Vector2Int> Positions;
    public CrystalType Type;

    public Match(CrystalType type)
    {
        Type = type;
        Positions = new List<Vector2Int>();
    }
}