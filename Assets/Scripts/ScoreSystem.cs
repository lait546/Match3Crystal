using TMPro;
using UnityEngine;

public class ScoreSystem : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;

    private int score = 0;

    public int Score => score;

    public void AddScoreForMatch(Match match, bool isPlayerInitiated)
    {
        int crystalsCount = match.Positions.Count;

        int baseScore = crystalsCount * 100;

        int bonusScore = 0;
        if (crystalsCount > 3)
        {
            bonusScore = (crystalsCount - 3) * 50;
        }

        float playerInitiatedMultiplier = isPlayerInitiated ? 1.0f : 0.5f;

        int matchScore = Mathf.RoundToInt((baseScore + bonusScore) * playerInitiatedMultiplier);

        score += matchScore;

        if (_text != null)
        {
            _text.text = "Score: " + score;
        }
    }

    public void ResetScore()
    {
        score = 0;
    }
}