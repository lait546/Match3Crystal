using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour, IGameController
{
    [SerializeField] private Board board;
    [SerializeField] private float swapSpeed = 0.3f;
    [SerializeField] private ScoreSystem scoreSystem;

    private Vector2Int? firstSelected = null;
    private Vector2Int? secondSelected = null;
    private bool isSwapping = false;
    private bool isProcessing = false;

    public bool IsSwapping => isSwapping;

    private void Awake()
    {
        Application.targetFrameRate = 90;
    }

    private void Start()
    {
        if (board != null)
        {
            board.OnBoardChanged += OnBoardChanged;
        }
    }

    public bool CanSwap(Vector2Int pos1, Vector2Int pos2)
    {
        if (isProcessing) return false;

        int dx = Mathf.Abs(pos1.x - pos2.x);
        int dy = Mathf.Abs(pos1.y - pos2.y);

        return (dx == 1 && dy == 0) || (dx == 0 && dy == 1);
    }

    public void OnCrystalSelected(Vector2Int position)
    {
        if (isProcessing) return;

        if (!firstSelected.HasValue)
        {
            firstSelected = position;
            HighlightCrystal(position, true);
        }
        else
        {
            secondSelected = position;

            if (CanSwap(firstSelected.Value, secondSelected.Value))
            {
                StartCoroutine(SwapAndCheckMatches());
            }
            else
            {
                ResetSelection();
            }
        }
    }

    private System.Collections.IEnumerator SwapAndCheckMatches()
    {
        isProcessing = true;

        ResetSelection();

        board.SwapCrystals(firstSelected.Value, secondSelected.Value);
        yield return new WaitForSeconds(swapSpeed);

        if (board.CheckMatches())
        {
            yield return StartCoroutine(ProcessMatches());
        }
        else
        {
            board.SwapCrystals(firstSelected.Value, secondSelected.Value);
            yield return new WaitForSeconds(swapSpeed);
        }

        firstSelected = null;
        secondSelected = null;
        isProcessing = false;
    }

    private IEnumerator ProcessMatches()
    {
        bool hasMatches;
        bool isFirstMatchInChain = true;

        do
        {
            var matchFinder = new BasicMatchFinder();
            var matches = matchFinder.FindAllMatches(board);

            if (scoreSystem != null && matches.Count > 0)
            {
                foreach (var match in matches)
                {
                    scoreSystem.AddScoreForMatch(match, isFirstMatchInChain);
                }
            }

            board.RemoveMatches();
            yield return new WaitForSeconds(0.3f);

            board.FillEmptyCells();
            yield return new WaitForSeconds(0.5f);

            hasMatches = board.CheckMatches();

            isFirstMatchInChain = false;

        } while (hasMatches);

        ResetSelection();
        isProcessing = false;
    }

    private void OnBoardChanged()
    {
        
    }

    private void HighlightCrystal(Vector2Int position, bool highlight)
    {
        var crystal = board.GetCrystal(position.x, position.y);
        if (crystal != null)
        {
            var crystalWithHighlight = crystal as CrystalBase;
            if (crystalWithHighlight != null)
            {
                crystalWithHighlight.SetSelected(highlight);
            }
            else
            {
                var renderer = crystal.Transform.GetComponent<SpriteRenderer>();
                if (renderer != null)
                {
                    renderer.color = highlight ?
                        new Color(1.2f, 1.2f, 1.2f) :
                        Color.white;
                }
            }
        }
    }

    private void ResetSelection()
    {
        if (firstSelected.HasValue)
            HighlightCrystal(firstSelected.Value, false);
        if (secondSelected.HasValue)
            HighlightCrystal(secondSelected.Value, false);
    }

    public void ResetScene()
    {
        SceneManager.LoadScene("SampleScene");
    }
}