using System;
using UnityEngine;

public static class WinChecker
{
    public static bool CheckWin(Board.CellState[,] state, int size, int winLength, Board.CellState player)
    {
        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
            {
                if (state[x, y] != player) continue;
                if (CountLine(state, size, x, y, 1, 0, player) >= winLength) return true;
                if (CountLine(state, size, x, y, 0, 1, player) >= winLength) return true;
                if (CountLine(state, size, x, y, 1, 1, player) >= winLength) return true;
                if (CountLine(state, size, x, y, 1, -1, player) >= winLength) return true;
            }
        return false;
    }

    private static int CountLine(Board.CellState[,] state, int size, int sx, int sy, int dx, int dy, Board.CellState player)
    {
        int cnt = 0;
        int x = sx, y = sy;
        while (x >= 0 && y >= 0 && x < size && y < size && state[x, y] == player)
        {
            cnt++; x += dx; y += dy;
        }
        return cnt;
    }

    public static bool SimulateWin(Board.CellState[,] state, int size, int winLength, int x, int y, Board.CellState player)
    {
        if (state[x, y] != Board.CellState.Empty) return false;
        state[x, y] = player;
        bool res = CheckWin(state, size, winLength, player);
        state[x, y] = Board.CellState.Empty;
        return res;
    }
   
    public static bool CheckWin(int[,] intState, int size, int winLength, int playerId)
    {
        var tmp = new Board.CellState[size, size];
        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
                tmp[x, y] = (Board.CellState)intState[x, y];
        return CheckWin(tmp, size, winLength, (Board.CellState)playerId);
    }

    public static bool SimulateWin(int[,] intState, int size, int winLength, int x, int y, int playerId)
    {
        var tmp = new Board.CellState[size, size];
        for (int i = 0; i < size; i++)
            for (int j = 0; j < size; j++)
                tmp[i, j] = (Board.CellState)intState[i, j];
        return SimulateWin(tmp, size, winLength, x, y, (Board.CellState)playerId);
    }
}
