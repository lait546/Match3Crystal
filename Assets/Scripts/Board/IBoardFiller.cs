using System.Collections;
using UnityEngine;

public interface IBoardFiller
{
    IEnumerator FillBoard(Board board);
}