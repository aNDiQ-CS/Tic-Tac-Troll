public static class WinChecker
{
    // state: [x,y]
    public static bool CheckWin(int[,] state, int size, int winLength, int playerId)
    {
        // horizontal, vertical, diagonal, anti-diagonal
        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                if (state[x, y] != playerId) continue;
                // Four directions
                if (CountLine(state, size, x, y, 1, 0, playerId) >= winLength) return true;
                if (CountLine(state, size, x, y, 0, 1, playerId) >= winLength) return true;
                if (CountLine(state, size, x, y, 1, 1, playerId) >= winLength) return true;
                if (CountLine(state, size, x, y, 1, -1, playerId) >= winLength) return true;
            }
        }
        return false;
    }

    static int CountLine(int[,] state, int size, int sx, int sy, int dx, int dy, int playerId)
    {
        int cnt = 0;
        int x = sx, y = sy;
        while (x >= 0 && y >= 0 && x < size && y < size && state[x, y] == playerId)
        {
            cnt++;
            x += dx; y += dy;
        }
        // Could expand backwards to count full segment, but we call from each cell so this suffices
        return cnt;
    }

    // Utility to check prospective move leads to win:
    public static bool SimulateWin(int[,] state, int size, int winLength, int x, int y, int playerId)
    {
        if (state[x, y] != 0) return false;
        state[x, y] = playerId;
        bool res = CheckWin(state, size, winLength, playerId);
        state[x, y] = 0;
        return res;
    }
}
