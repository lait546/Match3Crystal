using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;

public class Board : MonoBehaviour, IBoard
{
    [Header("Board Settings")]
    [SerializeField] private int width = 8;
    [SerializeField] private int height = 8;

    [Header("References")]
    [SerializeField] private CrystalFactory crystalFactory;

    [Header("Visual Settings")]
    [SerializeField] private float spawnHeight = 10f;
    [SerializeField] private float fallDuration = 0.5f;
    [SerializeField] private float spawnDelay = 0.05f;
    [SerializeField] private bool animateInitialSpawn = false;

    private ICrystal[,] grid;
    private bool isInitialized = false;

    public int Width => width;
    public int Height => height;
    public CrystalFactory CrystalFactory => crystalFactory;

    public event Action OnBoardChanged;
    public event Action OnFillComplete;

    private void Start()
    {
        Initialize();
    }

    public void Initialize()
    {
        if (isInitialized)
        {
            return;
        }

        grid = new ICrystal[width, height];

        if (animateInitialSpawn)
        {
            StartCoroutine(InitializeBoardRoutine());
        }
        else
        {
            InitializeBoardImmediately();
        }
    }

    private IEnumerator InitializeBoardRoutine()
    {
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                CreateAndAnimateCrystal(x, y);
                yield return new WaitForSeconds(spawnDelay);
            }
        }

        yield return StartCoroutine(FixInitialMatches());

        isInitialized = true;
        OnFillComplete?.Invoke();
    }

    private void InitializeBoardImmediately()
    {
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                CreateCrystalImmediately(x, y);
            }
        }

        FixInitialMatchesImmediately();

        isInitialized = true;
        OnFillComplete?.Invoke();
        Debug.Log("Board initialization complete!");
    }

    private void CreateAndAnimateCrystal(int x, int y)
    {
        CrystalType type = GetValidCrystalType(x, y);
        var crystal = CreateCrystalAt(x, y, type);

        if (crystal != null)
        {
            crystal.Transform.position = new Vector3(x, y + spawnHeight, 0);

            crystal.MoveToPosition(new Vector3(x, y, 0), fallDuration);
        }
    }

    private void CreateCrystalImmediately(int x, int y)
    {
        CrystalType type = GetValidCrystalType(x, y);
        var crystal = CreateCrystalAt(x, y, type);

        if (crystal != null)
        {
            crystal.Transform.position = new Vector3(x, y, 0);
        }
    }

    public CrystalType GetRandomCrystalType()
    {
        if (crystalFactory == null)
        {
            return CrystalType.Red;
        }

        return crystalFactory.GetRandomCrystalType();
    }

    public CrystalType GetRandomCrystalTypePublic()
    {
        return GetRandomCrystalType();
    }

    public ICrystal CreateCrystalAt(int x, int y, CrystalType type)
    {
        if (crystalFactory == null)
        {
            return null;
        }

        var crystal = crystalFactory.CreateCrystal(type, x, y);

        if (crystal == null)
        {
            return null;
        }

        grid[x, y] = crystal;
        return crystal;
    }

    public ICrystal SpawnCrystalAt(int x, int y, CrystalType type)
    {
        return CreateCrystalAt(x, y, type);
    }

    private CrystalType GetValidCrystalType(int x, int y)
    {
        CrystalType type;
        int attempts = 0;
        const int maxAttempts = 50;

        do
        {
            type = GetRandomCrystalType();
            attempts++;

            if (attempts >= maxAttempts)
            {
                break;
            }
        }
        while (CreatesImmediateMatch(x, y, type));

        return type;
    }

    private bool CreatesImmediateMatch(int x, int y, CrystalType type)
    {
        if (grid == null) return false;

        CrystalType?[,] tempGrid = new CrystalType?[width, height];

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                if (grid[i, j] != null)
                    tempGrid[i, j] = grid[i, j].Type;
            }
        }

        tempGrid[x, y] = type;

        for (int checkX = Mathf.Max(0, x - 2); checkX <= Mathf.Min(width - 3, x); checkX++)
        {
            if (tempGrid[checkX, y].HasValue &&
                tempGrid[checkX + 1, y].HasValue &&
                tempGrid[checkX + 2, y].HasValue)
            {
                if (tempGrid[checkX, y].Value == type &&
                    tempGrid[checkX + 1, y].Value == type &&
                    tempGrid[checkX + 2, y].Value == type)
                {
                    return true;
                }
            }
        }

        for (int checkY = Mathf.Max(0, y - 2); checkY <= Mathf.Min(height - 3, y); checkY++)
        {
            if (tempGrid[x, checkY].HasValue &&
                tempGrid[x, checkY + 1].HasValue &&
                tempGrid[x, checkY + 2].HasValue)
            {
                if (tempGrid[x, checkY].Value == type &&
                    tempGrid[x, checkY + 1].Value == type &&
                    tempGrid[x, checkY + 2].Value == type)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private IEnumerator FixInitialMatches()
    {
        bool hasMatches;
        int fixIterations = 0;
        const int maxIterations = 20;

        do
        {
            hasMatches = false;
            fixIterations++;

            var matchFinder = new BasicMatchFinder();
            var matches = matchFinder.FindAllMatches(this);

            if (matches.Count > 0)
            {
                hasMatches = true;

                foreach (var match in matches)
                {
                    if (match.Positions.Count >= 3)
                    {
                        int middleIndex = match.Positions.Count / 2;
                        var posToFix = match.Positions[middleIndex];

                        yield return StartCoroutine(FixCrystalAtPositionWithAnimation(posToFix.x, posToFix.y, match.Type));
                    }
                }
            }

            if (fixIterations >= maxIterations)
            {
                break;
            }

        } while (hasMatches);
    }

    private void FixInitialMatchesImmediately()
    {
        bool hasMatches;
        int fixIterations = 0;
        const int maxIterations = 20;

        do
        {
            hasMatches = false;
            fixIterations++;

            var matchFinder = new BasicMatchFinder();
            var matches = matchFinder.FindAllMatches(this);

            if (matches.Count > 0)
            {
                hasMatches = true;

                foreach (var match in matches)
                {
                    if (match.Positions.Count >= 3)
                    {
                        int middleIndex = match.Positions.Count / 2;
                        var posToFix = match.Positions[middleIndex];

                        FixCrystalAtPositionImmediately(posToFix.x, posToFix.y, match.Type);
                    }
                }
            }

            if (fixIterations >= maxIterations)
            {
                break;
            }

        } while (hasMatches);
    }

    private IEnumerator FixCrystalAtPositionWithAnimation(int x, int y, CrystalType forbiddenType)
    {
        if (grid[x, y] == null) yield break;
        CrystalType newType = FindAlternativeType(x, y, forbiddenType);

        if (newType == forbiddenType) yield break;

        yield return StartCoroutine(ReplaceCrystalWithAnimation(x, y, newType));
    }

    private void FixCrystalAtPositionImmediately(int x, int y, CrystalType forbiddenType)
    {
        if (grid[x, y] == null) return;

        CrystalType newType = FindAlternativeType(x, y, forbiddenType);
        if (newType == forbiddenType) return;

        ReplaceCrystalImmediately(x, y, newType);
    }

    private CrystalType FindAlternativeType(int x, int y, CrystalType forbiddenType)
    {
        for (int i = 0; i < 10; i++)
        {
            CrystalType newType = GetRandomCrystalType();
            if (newType != forbiddenType && !CreatesImmediateMatch(x, y, newType))
            {
                return newType;
            }
        }

        var allTypes = Enum.GetValues(typeof(CrystalType))
            .Cast<CrystalType>()
            .Where(t => t != CrystalType.Count && t != forbiddenType)
            .ToList();

        if (allTypes.Count > 0)
        {
            return allTypes[UnityEngine.Random.Range(0, allTypes.Count)];
        }

        return forbiddenType;
    }

    private IEnumerator ReplaceCrystalWithAnimation(int x, int y, CrystalType newType)
    {
        if (grid[x, y] == null) yield break;

        Vector3 originalScale = grid[x, y].Transform.localScale;
        float duration = 0.15f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            grid[x, y].Transform.localScale = Vector3.Lerp(originalScale, Vector3.zero, t);
            yield return null;
        }

        grid[x, y].DestroyCrystal();
        grid[x, y] = null;

        var newCrystal = CreateCrystalAt(x, y, newType);
        if (newCrystal != null)
        {
            newCrystal.Transform.localScale = Vector3.zero;
            newCrystal.Transform.position = new Vector3(x, y, 0);

            elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                newCrystal.Transform.localScale = Vector3.Lerp(Vector3.zero, originalScale, t);
                yield return null;
            }

            newCrystal.Transform.localScale = originalScale;
        }
    }

    private void ReplaceCrystalImmediately(int x, int y, CrystalType newType)
    {
        if (grid[x, y] == null) return;

        grid[x, y].DestroyCrystal();
        grid[x, y] = null;

        var newCrystal = CreateCrystalAt(x, y, newType);
        if (newCrystal != null)
        {
            newCrystal.Transform.position = new Vector3(x, y, 0);
        }
    }

    // Публичный метод для проверки совпадений
    public bool CheckIfCreatesMatch(int x, int y, CrystalType type)
    {
        return CreatesImmediateMatch(x, y, type);
    }

    public ICrystal GetCrystal(int x, int y)
    {
        return GetCrystalSafe(x, y);
    }

    private bool IsInBounds(int x, int y)
    {
        return x >= 0 && x < width && y >= 0 && y < height;
    }

    public void SwapCrystals(Vector2Int pos1, Vector2Int pos2)
    {
        if (!IsInBounds(pos1.x, pos1.y) || !IsInBounds(pos2.x, pos2.y))
            return;

        if (grid[pos1.x, pos1.y] == null || grid[pos2.x, pos2.y] == null)
            return;

        var temp = grid[pos1.x, pos1.y];
        grid[pos1.x, pos1.y] = grid[pos2.x, pos2.y];
        grid[pos2.x, pos2.y] = temp;

        grid[pos1.x, pos1.y].GridPosition = pos1;
        grid[pos2.x, pos2.y].GridPosition = pos2;

        grid[pos1.x, pos1.y].MoveToPosition(new Vector3(pos1.x, pos1.y, 0), 0.3f);
        grid[pos2.x, pos2.y].MoveToPosition(new Vector3(pos2.x, pos2.y, 0), 0.3f);

        OnBoardChanged?.Invoke();
    }

    public void MoveCrystalInGrid(int fromX, int fromY, int toX, int toY)
    {
        if (!IsInBounds(fromX, fromY) || !IsInBounds(toX, toY))
            return;

        if (grid[fromX, fromY] == null)
            return;

        grid[toX, toY] = grid[fromX, fromY];
        grid[fromX, fromY] = null;

        grid[toX, toY].GridPosition = new Vector2Int(toX, toY);
    }

    public void FillEmptyCells()
    {
        StartCoroutine(FillBoardRoutine());
    }

    private IEnumerator FillBoardRoutine()
    {
        bool needsRefill;

        do
        {
            needsRefill = false;

            yield return StartCoroutine(FallExistingCrystals());

            yield return StartCoroutine(SpawnNewCrystals());

            if (CheckMatches())
            {
                needsRefill = true;
                yield return new WaitForSeconds(0.5f);
            }

        } while (needsRefill);

        OnFillComplete?.Invoke();
    }

    private IEnumerator FallExistingCrystals()
    {
        bool crystalsFell;
        int iteration = 0;

        do
        {
            crystalsFell = false;
            iteration++;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (grid[x, y] == null)
                    {
                        for (int yAbove = y + 1; yAbove < height; yAbove++)
                        {
                            if (grid[x, yAbove] != null)
                            {
                                MoveCrystalInGrid(x, yAbove, x, y);

                                grid[x, y].MoveToPosition(new Vector3(x, y, 0), fallDuration);

                                crystalsFell = true;
                                break;
                            }
                        }
                    }
                }
            }

            if (crystalsFell)
            {
                yield return new WaitForSeconds(fallDuration);
            }

        } while (crystalsFell);
    }

    public bool CheckMatches()
    {
        var matchFinder = new BasicMatchFinder();
        return matchFinder.FindAllMatches(this).Count > 0;
    }

    public void RemoveMatches()
    {
        var matchFinder = new BasicMatchFinder();
        var matches = matchFinder.FindAllMatches(this);

        List<ICrystal> crystalsToDestroy = new List<ICrystal>();

        foreach (var match in matches)
        {
            foreach (var pos in match.Positions)
            {
                if (grid[pos.x, pos.y] != null)
                {
                    crystalsToDestroy.Add(grid[pos.x, pos.y]);
                    
                    grid[pos.x, pos.y] = null;
                }
            }
        }

        foreach (var crystal in crystalsToDestroy)
        {
            if (crystal != null)
            {
                crystal.DestroyCrystal();
            }
        }

        OnBoardChanged?.Invoke();
    }

    private IEnumerator SpawnNewCrystals()
    {
        List<ICrystal> newCrystals = new List<ICrystal>();

        for (int x = 0; x < width; x++)
        {
            int emptySpaces = 0;

            for (int y = 0; y < height; y++)
            {
                if (grid[x, y] == null)
                {
                    emptySpaces++;
                }
            }

            for (int i = 0; i < emptySpaces; i++)
            {
                int targetY = height - emptySpaces + i;
                CrystalType type = GetValidCrystalType(x, targetY);

                var crystal = CreateCrystalAt(x, targetY, type);
                if (crystal != null)
                {
                    float startY = targetY + spawnHeight + i * 0.5f;
                    crystal.Transform.position = new Vector3(x, startY, 0);

                    newCrystals.Add(crystal);
                }
            }
        }

        foreach (var crystal in newCrystals)
        {
            if (crystal == null) continue;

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

    public ICrystal GetCrystalSafe(int x, int y)
    {
        if (!IsInBounds(x, y)) return null;

        var crystal = grid[x, y];
        if (crystal != null)
        {
            var crystalBase = crystal as CrystalBase;
            if (crystalBase != null && crystalBase.IsDestroyed())
            {
                grid[x, y] = null;
                return null;
            }
        }

        return crystal;
    }
}