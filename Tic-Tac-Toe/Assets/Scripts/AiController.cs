using UnityEngine;
using System.Collections.Generic;

public class AiController
{
    Board aiBoard;
    int aiId = 2;
    int size, winLen;

    public AiController(Board aiBoard)
    {
        this.aiBoard = aiBoard;
        this.size = aiBoard.size;
        this.winLen = aiBoard.winLength;
    }

    public void MakeMoves(int moves)
    {
        for (int i = 0; i < moves; i++)
        {
            if (TryMakeWinningMove()) return;
            var mv = SelectBestMove();
            if (mv.x >= 0)
            {
                aiBoard.PlaceMark(mv.x, mv.y, aiId);
                if (aiBoard.CheckWin(aiId)) return;
            }
            else
            {
                // no move possible
                return;
            }
        }
    }

    bool TryMakeWinningMove()
    {
        var state = aiBoard.GetStateCopy();
        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
                if (state[x, y] == 0)
                    if (WinChecker.SimulateWin(state, size, winLen, x, y, aiId))
                    {
                        aiBoard.PlaceMark(x, y, aiId);
                        return true;
                    }
        return false;
    }

    // Heuristic selection
    Vector2Int SelectBestMove()
    {
        var state = aiBoard.GetStateCopy();
        int bestScore = int.MinValue;
        List<Vector2Int> best = new List<Vector2Int>();

        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                if (state[x, y] != 0) continue;
                int score = EvaluateMove(state, x, y);
                if (score > bestScore)
                {
                    bestScore = score;
                    best.Clear();
                    best.Add(new Vector2Int(x, y));
                }
                else if (score == bestScore)
                {
                    best.Add(new Vector2Int(x, y));
                }
            }
        }

        if (best.Count == 0) return new Vector2Int(-1, -1);
        return best[Random.Range(0, best.Count)];
    }

    int EvaluateMove(int[,] state, int x, int y)
    {
        int score = 0;

        // center preference
        int cx = size / 2, cy = size / 2;
        if (x == cx && y == cy) score += 30;

        // prefer creating multiple in-row possibilities
        score += CountPotentialLines(state, x, y, aiId) * 10;

        // prefer positions that are in many lines
        return score;
    }

    int CountPotentialLines(int[,] state, int x, int y, int playerId)
    {
        int count = 0;
        int[,] tmp = (int[,])state.Clone();
        tmp[x, y] = playerId;

        // count how many lines (length >= 2 for building) contain player marks
        // we attempt to reward moves that create at least 2-in-a-row with potential to extend
        foreach (var dir in new (int dx, int dy)[] { (1, 0), (0, 1), (1, 1), (1, -1) })
        {
            int total = 1; // this cell
            // forward
            int fx = x + dir.dx, fy = y + dir.dy;
            while (fx >= 0 && fy >= 0 && fx < size && fy < size && tmp[fx, fy] == playerId)
            {
                total++; fx += dir.dx; fy += dir.dy;
            }
            // backward
            fx = x - dir.dx; fy = y - dir.dy;
            while (fx >= 0 && fy >= 0 && fx < size && fy < size && tmp[fx, fy] == playerId)
            {
                total++; fx -= dir.dx; fy -= dir.dy;
            }

            if (total >= 2) count++;
        }

        return count;
    }
}
