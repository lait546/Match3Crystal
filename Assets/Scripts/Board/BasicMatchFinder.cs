using System.Collections.Generic;
using UnityEngine;

public class BasicMatchFinder : IMatchFinder
{
    public List<Match> FindAllMatches(IBoard board)
    {
        var matches = new List<Match>();

        for (int y = 0; y < board.Height; y++)
        {
            for (int x = 0; x < board.Width - 2; x++)
            {
                var crystal1 = board.GetCrystal(x, y);
                var crystal2 = board.GetCrystal(x + 1, y);
                var crystal3 = board.GetCrystal(x + 2, y);

                if (crystal1 != null && crystal2 != null && crystal3 != null &&
                    crystal1.Type == crystal2.Type && crystal2.Type == crystal3.Type)
                {
                    var match = new Match(crystal1.Type);

                    int currentX = x;
                    while (currentX < board.Width)
                    {
                        var crystal = board.GetCrystal(currentX, y);
                        if (crystal != null && crystal.Type == crystal1.Type)
                        {
                            match.Positions.Add(new Vector2Int(currentX, y));
                            currentX++;
                        }
                        else
                        {
                            break;
                        }
                    }

                    matches.Add(match);
                    x = currentX - 1;
                }
            }
        }

        for (int x = 0; x < board.Width; x++)
        {
            for (int y = 0; y < board.Height - 2; y++)
            {
                var crystal1 = board.GetCrystal(x, y);
                var crystal2 = board.GetCrystal(x, y + 1);
                var crystal3 = board.GetCrystal(x, y + 2);

                if (crystal1 != null && crystal2 != null && crystal3 != null &&
                    crystal1.Type == crystal2.Type && crystal2.Type == crystal3.Type)
                {
                    var match = new Match(crystal1.Type);

                    int currentY = y;
                    while (currentY < board.Height)
                    {
                        var crystal = board.GetCrystal(x, currentY);
                        if (crystal != null && crystal.Type == crystal1.Type)
                        {
                            match.Positions.Add(new Vector2Int(x, currentY));
                            currentY++;
                        }
                        else
                        {
                            break;
                        }
                    }

                    matches.Add(match);
                    y = currentY - 1;
                }
            }
        }

        return matches;
    }
}