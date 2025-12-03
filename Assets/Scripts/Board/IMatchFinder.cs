using System.Collections.Generic;

public interface IMatchFinder
{
    List<Match> FindAllMatches(IBoard board);
}