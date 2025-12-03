using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoardFiller : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private float fallDuration = 0.3f;
    [SerializeField] private float spawnDelay = 0.05f;
    [SerializeField] private float generationHeight = 10f;

    public IEnumerator FillBoard(Board board)
    {
        if (board == null)
        {
            yield break;
        }

        yield return StartCoroutine(FallCrystals(board));

        yield return StartCoroutine(SpawnCrystals(board));
    }

    private IEnumerator FallCrystals(Board board)
    {
        bool crystalsMoved;

        do
        {
            crystalsMoved = false;

            for (int y = 0; y < board.Height; y++)
            {
                for (int x = 0; x < board.Width; x++)
                {
                    if (board.GetCrystal(x, y) == null)
                    {
                        for (int yAbove = y + 1; yAbove < board.Height; yAbove++)
                        {
                            var crystalAbove = board.GetCrystal(x, yAbove);
                            if (crystalAbove != null)
                            {
                                board.MoveCrystalInGrid(x, yAbove, x, y);

                                crystalAbove.MoveToPosition(
                                    new Vector3(x, y, 0),
                                    fallDuration
                                );

                                crystalsMoved = true;
                                break;
                            }
                        }
                    }
                }
            }

            if (crystalsMoved)
            {
                yield return new WaitForSeconds(fallDuration);
            }

        } while (crystalsMoved);
    }

    private IEnumerator SpawnCrystals(Board board)
    {
        List<ICrystal> newCrystals = new List<ICrystal>();

        for (int x = 0; x < board.Width; x++)
        {
            for (int y = 0; y < board.Height; y++)
            {
                if (board.GetCrystal(x, y) == null)
                {
                    CrystalType type = GetValidCrystalType(board, x, y);

                    var crystal = board.SpawnCrystalAt(x, y, type);

                    if (crystal != null)
                    {
                        crystal.Transform.position = new Vector3(
                            x,
                            y + generationHeight,
                            0
                        );

                        newCrystals.Add(crystal);
                    }
                }
            }
        }

        foreach (var crystal in newCrystals)
        {
            Vector3 targetPos = new Vector3(
                crystal.GridPosition.x,
                crystal.GridPosition.y,
                0
            );

            crystal.MoveToPosition(targetPos, fallDuration);
            yield return new WaitForSeconds(spawnDelay);
        }

        yield return new WaitForSeconds(fallDuration);
    }

    private CrystalType GetValidCrystalType(Board board, int x, int y)
    {
        CrystalType type;
        int attempts = 0;
        const int maxAttempts = 50;

        do
        {
            type = board.GetRandomCrystalTypePublic();
            attempts++;

            if (attempts >= maxAttempts)
            {
                break;
            }
        }
        while (board.CheckIfCreatesMatch(x, y, type));

        return type;
    }
}